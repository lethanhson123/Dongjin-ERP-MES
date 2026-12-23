namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMStockMovementController : BaseController<EAMStockMovement, IEAMStockMovementService>
    {
        private readonly IEAMStockMovementService _EAMStockMovementService;
        private readonly ILogger<EAMStockMovementController> _logger;

        public EAMStockMovementController(
            IEAMStockMovementService EAMStockMovementService,
            IWebHostEnvironment WebHostEnvironment,
            ILogger<EAMStockMovementController> logger) : base(EAMStockMovementService, WebHostEnvironment)
        {
            _EAMStockMovementService = EAMStockMovementService;
            _logger = logger;
        }

        [HttpPost]
        [Route("GetAllToListAsync")]
        public override async Task<BaseResult<EAMStockMovement>> GetAllToListAsync()
        {
            // FIX (multi-tenant leak): the base implementation returned movements of all
            // companies. Restrict to the logged-in company, mirroring EAMAssetController.
            var result = new BaseResult<EAMStockMovement>();
            try
            {
                long? cid = GlobalHelper.CompanyID;
                try
                {
                    var bp = JsonConvert.DeserializeObject<BaseParameter<EAMStockMovement>>(Request?.Form?["BaseParameter"]);
                    if (bp?.CompanyID != null && bp.CompanyID > 0) cid = bp.CompanyID;
                }
                catch { /* body missing/opaque -> fall back to configured CompanyID */ }

                var query = _EAMStockMovementService.GetByCondition(o => o.Active == true);
                if (cid != null && cid > 0)
                {
                    var companyId = cid.Value;
                    query = query.Where(o => o.CompanyID == companyId);
                }
                result.List = query.OrderByDescending(o => o.MovementDate).ThenByDescending(o => o.ID).ToList();
                result.Count = result.List.Count;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByPageAndPageSizeToListAsync")]
        public override async Task<BaseResult<EAMStockMovement>> GetByPageAndPageSizeToListAsync()
        {
            var result = await base.GetByPageAndPageSizeToListAsync();
            try
            {
                if (result.List != null && result.List.Count > 0)
                {
                    var sparePartIds = result.List.Where(m => m.SparePartID.HasValue && m.SparePartID.Value > 0).Select(m => m.SparePartID.Value).Distinct().ToList();
                    if (sparePartIds.Count > 0)
                    {
                        var parts = await _EAMStockMovementService.GetSparePartsByIdsAsync(sparePartIds);
                        var codeMap = parts.ToDictionary(p => p.ID, p => p.Code);
                        foreach (var m in result.List)
                        {
                            if (m.SparePartID.HasValue && codeMap.ContainsKey(m.SparePartID.Value))
                                m.SparePartCode = codeMap[m.SparePartID.Value];
                        }
                    }
                }
            }
            catch { /* enrichment failure should not block list */ }
            return result;
        }

        [HttpPost]
        [Route("DeleteAsync")]
        public virtual async Task<BaseResult<EAMStockMovement>> DeleteAsync()
        {
            var result = new BaseResult<EAMStockMovement>();
            BaseParameter<EAMStockMovement>? bp = null;
            try
            {
                bp = JsonConvert.DeserializeObject<BaseParameter<EAMStockMovement>>(Request.Form["BaseParameter"]);
                if (bp?.ID == null || bp.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Invalid movement ID";
                    return result;
                }

                result = await _EAMStockMovementService.DeleteMovementWithStockReversalAsync(bp.ID);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "An internal error occurred while deleting the stock movement.";
                _logger.LogError(ex, "EAMStockMovement.DeleteAsync failed for ID={Id}", bp?.ID);
            }
            return result;
        }

        [HttpPost]
        [Route("CreateMovement")]
        public virtual async Task<BaseResult<EAMStockMovement>> CreateMovement()
        {
            var result = new BaseResult<EAMStockMovement>();
            try
            {
                var baseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMStockMovement>>(Request.Form["BaseParameter"]);
                if (baseParameter?.BaseModel == null)
                {
                    result.StatusCode = 400;
                    result.Message = "Invalid movement data.";
                    return result;
                }

                result = await _EAMStockMovementService.CreateMovementWithStockUpdateAsync(baseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = $"{ex.GetType().Name}: {ex.Message}" + (ex.InnerException != null ? $" | Inner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}" : "");
                _logger.LogError(ex, "EAMStockMovement.CreateMovement failed");
            }
            return result;
        }
    }
}
