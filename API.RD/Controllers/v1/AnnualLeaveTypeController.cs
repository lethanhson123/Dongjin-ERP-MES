using RADService.Interfaces;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class AnnualLeaveTypeController : BaseController
    {
        private readonly IAnnualLeaveTypeService _AnnualLeaveTypeService;
        private readonly IMembershipLookupService _MembershipLookupService;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public AnnualLeaveTypeController(
            IAnnualLeaveTypeService AnnualLeaveTypeService,
            IMembershipLookupService MembershipLookupService,
            IWebHostEnvironment WebHostEnvironment)
        {
            _AnnualLeaveTypeService = AnnualLeaveTypeService;
            _MembershipLookupService = MembershipLookupService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetByLeaveTypeAsync")]
        public virtual async Task<BaseResult<AnnualLeaveTypeItem>> GetByLeaveTypeAsync()
        {
            var result = new BaseResult<AnnualLeaveTypeItem>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveTypeItem>>(
                    Request.Form["BaseParameter"]);

                result = await _AnnualLeaveTypeService.GetByLeaveTypeAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        [HttpPost]
        [Route("GetAllAndEmptyToListAsync")]
        public virtual async Task<BaseResult<AnnualLeaveTypeItem>> GetAllAndEmptyToListAsync()
        {
            return await _AnnualLeaveTypeService.GetAllAndEmptyToListAsync();
        }

        [HttpPost]
        [Route("SaveAsync")]
        public virtual async Task<BaseResult<AnnualLeaveTypeItem>> SaveAsync()
        {
            var result = new BaseResult<AnnualLeaveTypeItem>();

            try
            {
                var baseParameterJson = Request.Form["BaseParameter"].ToString();
                var baseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveTypeItem>>(baseParameterJson);

                if (baseParameter?.BaseModel == null)
                {
                    result.StatusCode = 400;
                    result.Message = "Thiếu dữ liệu loại phép cần lưu.";
                    return result;
                }

                var currentUserId = User?.FindFirst("ID")?.Value;
                if (!long.TryParse(currentUserId, out var membershipId) || membershipId <= 0)
                {
                    result.StatusCode = 401;
                    result.Message = "Token không có Membership ID hợp lệ.";
                    return result;
                }

                var membership = await _MembershipLookupService.GetByMembershipIdAsync(membershipId);
                var employeeCode = membership?.EmployeeCode;
                if (string.IsNullOrWhiteSpace(employeeCode))
                {
                    result.StatusCode = 401;
                    result.Message = "Không tìm thấy mã nhân viên ERP của người dùng hiện tại.";
                    return result;
                }

                baseParameter.UserName = currentUserId;
                result = await _AnnualLeaveTypeService.SaveAsync(
                    baseParameter,
                    employeeCode,
                    HttpContext.RequestAborted);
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
