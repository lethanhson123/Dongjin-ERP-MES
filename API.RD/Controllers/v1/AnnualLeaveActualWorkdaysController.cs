namespace API.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/AnnualLeaveActualWorkdays")]
    public class AnnualLeaveActualWorkdaysController : BaseController
    {
        private readonly IAnnualLeaveActualWorkdaysService _actualWorkdaysService;

        public AnnualLeaveActualWorkdaysController(IAnnualLeaveActualWorkdaysService actualWorkdaysService)
        {
            _actualWorkdaysService = actualWorkdaysService;
        }

        [HttpPost("GetEmployeesAsync")]
        public async Task<BaseResult<AnnualLeaveActualWorkdaysEmployeeDto>> GetEmployeesAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveActualWorkdaysEmployeeFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveActualWorkdaysEmployeeDto>
                    {
                        StatusCode = 400,
                        Message = "Bộ lọc danh sách nhân viên không hợp lệ."
                    };
                }

                return await _actualWorkdaysService.GetEmployeesAsync(filter, HttpContext.RequestAborted);
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveActualWorkdaysEmployeeDto>
                {
                    StatusCode = 500,
                    Message = exception.Message
                };
            }
        }

        [HttpPost("GetCalendarAsync")]
        public async Task<BaseResult<AnnualLeaveActualWorkdayDto>> GetCalendarAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveActualWorkdaysCalendarFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveActualWorkdayDto>
                    {
                        StatusCode = 400,
                        Message = "Thông tin nhân viên hoặc tháng xem lịch không hợp lệ."
                    };
                }

                return await _actualWorkdaysService.GetCalendarAsync(filter, HttpContext.RequestAborted);
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveActualWorkdayDto>
                {
                    StatusCode = 500,
                    Message = exception.Message
                };
            }
        }
    }
}
