namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMAssetBomController : BaseController<EAMAssetBom, IEAMAssetBomService>
    {
        private readonly IEAMAssetBomService _EAMAssetBomService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly Context.Context.Context _context;
        public EAMAssetBomController(IEAMAssetBomService EAMAssetBomService, IWebHostEnvironment WebHostEnvironment, Context.Context.Context context) : base(EAMAssetBomService, WebHostEnvironment)
        {
            _EAMAssetBomService = EAMAssetBomService;
            _WebHostEnvironment = WebHostEnvironment;
            _context = context;
        }

        // EC-4 FIX: Override SaveAsync to prevent duplicate BOM entries.
        // Previously, concurrent or double-click saves could create multiple
        // BOM records for the same (AssetID, SparePartID) pair.
        [HttpPost]
        [Route("SaveAsync")]
        public override async Task<BaseResult<EAMAssetBom>> SaveAsync()
        {
            var result = new BaseResult<EAMAssetBom>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAssetBom>>(Request.Form["BaseParameter"]);
                if (bp?.BaseModel == null)
                {
                    result.StatusCode = 400;
                    result.Message = "Invalid parameter";
                    return result;
                }

                // FIX (edge cases): validate BOM before save.
                // Previously a BOM could be created with a negative/zero quantity, or referencing
                // a non-existent asset/spare part, and the duplicate-upsert below would even
                // overwrite a valid quantity with a bad one.
                if (!bp.BaseModel.AssetID.HasValue || bp.BaseModel.AssetID.Value <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: an asset is required.";
                    return result;
                }
                if (!bp.BaseModel.SparePartID.HasValue || bp.BaseModel.SparePartID.Value <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: a spare part is required.";
                    return result;
                }
                if (!bp.BaseModel.Quantity.HasValue || bp.BaseModel.Quantity.Value <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: quantity must be greater than zero.";
                    return result;
                }
                if (_context.EAMAsset == null || !_context.EAMAsset.Any(a => a.ID == bp.BaseModel.AssetID.Value))
                {
                    result.StatusCode = 400;
                    result.Message = $"Validation failed: asset with ID {bp.BaseModel.AssetID.Value} does not exist.";
                    return result;
                }
                if (_context.EAMSparePart == null || !_context.EAMSparePart.Any(s => s.ID == bp.BaseModel.SparePartID.Value))
                {
                    result.StatusCode = 400;
                    result.Message = $"Validation failed: spare part with ID {bp.BaseModel.SparePartID.Value} does not exist.";
                    return result;
                }

                // Check for existing active BOM entry with same AssetID + SparePartID
                if (bp.BaseModel.AssetID.HasValue && bp.BaseModel.SparePartID.HasValue)
                {
                    var existing = _context.EAMAssetBom
                        .Where(b => b.Active == true
                            && b.AssetID == bp.BaseModel.AssetID.Value
                            && b.SparePartID == bp.BaseModel.SparePartID.Value)
                        .FirstOrDefault();

                    if (existing != null && existing.ID != bp.BaseModel.ID)
                    {
                        // Update existing record's quantity instead of creating duplicate
                        existing.Quantity = bp.BaseModel.Quantity;
                        existing.IsPrimary = bp.BaseModel.IsPrimary;
                        existing.UpdateDate = DateTime.Now;
                        _context.SaveChanges();

                        result.BaseModel = existing;
                        result.StatusCode = 200;
                        result.Message = "BOM.UPDATED_EXISTING";
                        return result;
                    }
                }

                // No duplicate found — proceed with normal save
                result = await _EAMAssetBomService.SaveAsync(bp);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetAssetSummaries")]
        public virtual BaseResult<object> GetAssetSummaries()
        {
            var result = new BaseResult<object>();
            try
            {
                var bomRows = _context.EAMAssetBom.Where(b => b.Active == true).ToList();
                var assetIds = bomRows.Where(b => b.AssetID.HasValue).Select(b => b.AssetID.Value).Distinct().ToList();
                var assets = new List<dynamic>();
                if (assetIds.Count > 0)
                {
                    assets = _context.EAMAsset.Where(a => assetIds.Contains(a.ID)).Select(a => new { a.ID, a.Code, a.Name }).ToList<dynamic>();
                }

                var summaries = assets.Select(a =>
                {
                    var parts = bomRows.Where(b => b.AssetID == a.ID && b.Active == true).ToList();
                    return (object)new
                    {
                        AssetID = a.ID,
                        AssetCode = a.Code ?? "",
                        AssetName = a.Name ?? "",
                        BomCount = parts.Count,
                        TotalParts = parts.Sum(p => p.Quantity ?? 0)
                    };
                }).ToList();

                result.List = summaries;
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetAllWithDetails")]
        public virtual async Task<BaseResult<EAMAssetBom>> GetAllWithDetails()
        {
            var result = new BaseResult<EAMAssetBom>();
            try
            {
                result = await _EAMAssetBomService.GetAllWithDetailsAsync();
                if (result.List == null) result.List = new List<EAMAssetBom>();
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByAssetIdToListAsync")]
        public virtual async Task<BaseResult<EAMAssetBom>> GetByAssetIdToListAsync()
        {
            var result = new BaseResult<EAMAssetBom>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAssetBom>>(Request.Form["BaseParameter"]);
                result = await _EAMAssetBomService.GetByAssetIDToListAsync(bp);
                if (result.List == null) result.List = new List<EAMAssetBom>();
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
