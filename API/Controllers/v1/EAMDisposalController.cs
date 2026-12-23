namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMDisposalController : BaseController<EAMAsset, IEAMAssetService>
    {
        private readonly IEAMAssetService _EAMAssetService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public EAMDisposalController(IEAMAssetService EAMAssetService, IWebHostEnvironment WebHostEnvironment) : base(EAMAssetService, WebHostEnvironment)
        {
            _EAMAssetService = EAMAssetService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetAllToListAsync")]
        public override async Task<BaseResult<EAMAsset>> GetAllToListAsync()
        {
            // FIX (multi-tenant leak): the base implementation returned ALL assets
            // across companies (used by the Disposal screen). Restrict to the
            // logged-in company, mirroring EAMAssetController.GetAllToListAsync.
            var result = new BaseResult<EAMAsset>();
            try
            {
                long? cid = GlobalHelper.CompanyID;
                try
                {
                    var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request?.Form?["BaseParameter"]);
                    if (bp?.CompanyID != null && bp.CompanyID > 0) cid = bp.CompanyID;
                }
                catch { /* body missing/opaque -> fall back to configured CompanyID */ }

                var query = _EAMAssetService.GetByCondition(o => o.Active == true);
                if (cid != null && cid > 0)
                {
                    var companyId = cid.Value;
                    query = query.Where(o => o.CompanyID == companyId);
                }
                result.List = query
                    .OrderByDescending(o => o.CreateDate)
                    .ThenByDescending(o => o.ID)
                    .ToList();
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
        [Route("ProposeDisposal")]
        public virtual async Task<BaseResult<EAMAsset>> ProposeDisposal()
        {
            var result = new BaseResult<EAMAsset>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                if (BaseParameter?.ID == null || BaseParameter.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: an asset is required.";
                    return result;
                }
                var found = await _EAMAssetService.GetByIDAsync(BaseParameter);
                if (found?.BaseModel == null || found.BaseModel.ID <= 0)
                {
                    result.StatusCode = 404;
                    result.Message = "Asset was not found.";
                    return result;
                }
                // FIX (state machine): only an active (in_stock/in_use) asset can be proposed.
                var status = (found.BaseModel.Status ?? string.Empty).Trim().ToLowerInvariant();
                if (status == "disposed" || status == "proposed_disposal")
                {
                    result.StatusCode = 409;
                    result.Message = $"Asset is '{status}' and cannot be proposed for disposal.";
                    return result;
                }
                found.BaseModel.Status = "proposed_disposal";
                found.BaseModel.Description = BaseParameter.SearchString;
                await _EAMAssetService.UpdateAsync(new BaseParameter<EAMAsset> { BaseModel = found.BaseModel });
                result.BaseModel = found.BaseModel;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("ApproveDisposal")]
        public virtual async Task<BaseResult<EAMAsset>> ApproveDisposal()
        {
            var result = new BaseResult<EAMAsset>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                if (BaseParameter?.ID == null || BaseParameter.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: an asset is required.";
                    return result;
                }
                var found = await _EAMAssetService.GetByIDAsync(BaseParameter);
                if (found?.BaseModel == null || found.BaseModel.ID <= 0)
                {
                    result.StatusCode = 404;
                    result.Message = "Asset was not found.";
                    return result;
                }
                // FIX (state machine): only a PROPOSED asset can be approved.
                // Previously any asset could be set to 'disposed', bypassing the workflow.
                var status = (found.BaseModel.Status ?? string.Empty).Trim().ToLowerInvariant();
                if (status != "proposed_disposal")
                {
                    result.StatusCode = 409;
                    result.Message = $"Asset is '{status}' and has not been proposed for disposal.";
                    return result;
                }
                found.BaseModel.Status = "disposed";
                await _EAMAssetService.UpdateAsync(new BaseParameter<EAMAsset> { BaseModel = found.BaseModel });
                result.BaseModel = found.BaseModel;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("CancelDisposal")]
        public virtual async Task<BaseResult<EAMAsset>> CancelDisposal()
        {
            var result = new BaseResult<EAMAsset>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                if (BaseParameter?.ID == null || BaseParameter.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: an asset is required.";
                    return result;
                }
                var found = await _EAMAssetService.GetByIDAsync(BaseParameter);
                if (found?.BaseModel == null || found.BaseModel.ID <= 0)
                {
                    result.StatusCode = 404;
                    result.Message = "Asset was not found.";
                    return result;
                }
                // FIX (state machine): only a PROPOSED asset can be cancelled.
                var status = (found.BaseModel.Status ?? string.Empty).Trim().ToLowerInvariant();
                if (status != "proposed_disposal")
                {
                    result.StatusCode = 409;
                    result.Message = $"Asset is '{status}' and has no pending disposal proposal.";
                    return result;
                }
                found.BaseModel.Status = "in_stock";
                await _EAMAssetService.UpdateAsync(new BaseParameter<EAMAsset> { BaseModel = found.BaseModel });
                result.BaseModel = found.BaseModel;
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
