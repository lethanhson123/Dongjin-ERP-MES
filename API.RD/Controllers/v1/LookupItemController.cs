using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RDService.Interface;
using RDService.Model;

namespace API.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/LookupItem")]
    public class LookupItemController : BaseController
    {
        private readonly ILookupItemService _lookupItemService;

        public LookupItemController(ILookupItemService lookupItemService)
        {
            _lookupItemService = lookupItemService;
        }

        [HttpPost("GetAllAndEmptyToListAsync")]
        public async Task<BaseResult<AnnualLeaveTypeItem>> GetAllAndEmptyToListAsync()
        {
            return await _lookupItemService.GetAllAndEmptyToListAsync(HttpContext.RequestAborted);
        }

        [HttpPost("GetActiveLeaveTypesAsync")]
        public async Task<BaseResult<AnnualLeaveTypeItem>> GetActiveLeaveTypesAsync([FromForm] string language = "en")
        {
            return await _lookupItemService.GetActiveLeaveTypesAsync(language, HttpContext.RequestAborted);
        }

        [HttpPost("SaveAsync")]
        public async Task<BaseResult<AnnualLeaveTypeItem>> SaveAsync()
        {
            var result = new BaseResult<AnnualLeaveTypeItem>();
            try
            {
                var baseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveTypeItem>>(
                    Request.Form["BaseParameter"].ToString());
                if (baseParameter?.BaseModel == null)
                {
                    result.StatusCode = 400;
                    result.Message = "Thiếu dữ liệu loại phép cần lưu.";
                    return result;
                }

                var currentUserId = User.FindFirst("ID")?.Value;
                if (!long.TryParse(currentUserId, out var updatedByMembershipId) || updatedByMembershipId <= 0)
                {
                    result.StatusCode = 401;
                    result.Message = "Token không có Membership ID hợp lệ.";
                    return result;
                }

                baseParameter.UserName = currentUserId;
                return await _lookupItemService.SaveAnnualLeaveTypeAsync(
                    baseParameter,
                    updatedByMembershipId,
                    HttpContext.RequestAborted);
            }
            catch (Exception exception)
            {
                result.StatusCode = 500;
                result.Message = exception.Message;
                return result;
            }
        }

    }
}
