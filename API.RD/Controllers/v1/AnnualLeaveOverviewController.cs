namespace API.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/AnnualLeaveOverview")]
    public class AnnualLeaveOverviewController : BaseController
    {
        private readonly IAnnualLeaveOverviewService _annualLeaveOverviewService;

        public AnnualLeaveOverviewController(IAnnualLeaveOverviewService annualLeaveOverviewService)
        {
            _annualLeaveOverviewService = annualLeaveOverviewService;
        }

        [HttpPost("GetPagedListAsync")]
        public async Task<BaseResult<AnnualLeaveOverviewDto>> GetPagedListAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveOverviewFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveOverviewDto>
                    {
                        StatusCode = 400,
                        Message = "Thông tin bộ lọc tổng quan phép năm không hợp lệ."
                    };
                }

                return await _annualLeaveOverviewService.GetPagedListAsync(filter);
            }
            catch (ArgumentException exception)
            {
                return new BaseResult<AnnualLeaveOverviewDto>
                {
                    StatusCode = 400,
                    Message = exception.Message
                };
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveOverviewDto>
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
                var filter = JsonConvert.DeserializeObject<AnnualLeaveOverviewFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc option bộ phận không hợp lệ." });
                }

                return Ok(await _annualLeaveOverviewService.GetDepartmentOptionsAsync(filter));
            }
            catch (Exception exception)
            {
                return StatusCode(500, new { Message = exception.Message });
            }
        }

        [HttpPost("GetEmployeeOptionsAsync")]
        public async Task<BaseResult<AnnualLeaveOverviewEmployeeOptionDto>> GetEmployeeOptionsAsync()
        {
            try
            {
                if (!Request.HasFormContentType)
                {
                    return new BaseResult<AnnualLeaveOverviewEmployeeOptionDto>
                    {
                        StatusCode = 400,
                        Message = "Thông tin bộ lọc option nhân viên không hợp lệ."
                    };
                }

                var serializedFilter = Request.Form["BaseParameter"].ToString();
                if (string.IsNullOrWhiteSpace(serializedFilter))
                {
                    return new BaseResult<AnnualLeaveOverviewEmployeeOptionDto>
                    {
                        StatusCode = 400,
                        Message = "Thông tin bộ lọc option nhân viên không hợp lệ."
                    };
                }

                var filter = JsonConvert.DeserializeObject<AnnualLeaveOverviewEmployeeOptionsFilter>(
                    serializedFilter);
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveOverviewEmployeeOptionDto>
                    {
                        StatusCode = 400,
                        Message = "Thông tin bộ lọc option nhân viên không hợp lệ."
                    };
                }

                return await _annualLeaveOverviewService.GetEmployeeOptionsAsync(filter);
            }
            catch (JsonException exception)
            {
                return new BaseResult<AnnualLeaveOverviewEmployeeOptionDto>
                {
                    StatusCode = 400,
                    Message = exception.Message
                };
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveOverviewEmployeeOptionDto>
                {
                    StatusCode = 500,
                    Message = exception.Message
                };
            }
        }

        [HttpPost("ExportExcelAsync")]
        public async Task<IActionResult> ExportExcelAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveOverviewFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc xuất Excel không hợp lệ." });
                }

                var file = await _annualLeaveOverviewService.ExportExcelAsync(filter);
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
