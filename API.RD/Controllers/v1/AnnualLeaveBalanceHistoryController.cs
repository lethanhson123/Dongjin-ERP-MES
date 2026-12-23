namespace API.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/AnnualLeaveBalanceHistory")]
    public class AnnualLeaveBalanceHistoryController : BaseController
    {
        private readonly IAnnualLeaveBalanceHistoryService _historyService;

        public AnnualLeaveBalanceHistoryController(IAnnualLeaveBalanceHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpPost("GetPagedListAsync")]
        public async Task<BaseResult<AnnualLeaveBalanceHistoryDto>> GetPagedListAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceHistoryFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveBalanceHistoryDto>
                    {
                        StatusCode = 400,
                        Message = "Bộ lọc lịch sử số dư không hợp lệ."
                    };
                }

                return await _historyService.GetPagedListAsync(filter);
            }
            catch (ArgumentException exception)
            {
                return new BaseResult<AnnualLeaveBalanceHistoryDto> { StatusCode = 400, Message = exception.Message };
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveBalanceHistoryDto>
                {
                    StatusCode = 500,
                    Message = exception.Message
                };
            }
        }

        [HttpPost("GetDepartmentOptionsAsync")]
        public async Task<ActionResult<List<AnnualLeaveDepartmentOptionDto>>> GetDepartmentOptionsAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceHistoryFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc option bộ phận không hợp lệ." });
                }
                return Ok(await _historyService.GetDepartmentOptionsAsync(filter));
            }
            catch (Exception exception)
            {
                return StatusCode(500, new { Message = exception.Message });
            }
        }

        [HttpPost("GetEmployeeOptionsAsync")]
        public async Task<ActionResult<BaseResult<AnnualLeaveBalanceHistoryEmployeeOptionDto>>> GetEmployeeOptionsAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceHistoryEmployeeOptionsFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null || filter.CompanyID <= 0)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc nhân viên không hợp lệ." });
                }
                return Ok(await _historyService.GetEmployeeOptionsAsync(filter));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { Message = exception.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Không thể tải danh sách nhân viên có lịch sử." });
            }
        }

        [HttpPost("ExportExcelAsync")]
        public async Task<IActionResult> ExportExcelAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceHistoryFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return BadRequest(new { Message = "Bộ lọc xuất lịch sử không hợp lệ." });
                }

                var file = await _historyService.ExportExcelAsync(filter);
                return File(file.Content,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    file.FileName);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { Message = exception.Message });
            }
            catch (Exception exception)
            {
                return StatusCode(500, new { Message = exception.Message });
            }
        }
    }
}
