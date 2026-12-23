using System.Globalization;

namespace API.Controllers.v1
{
    [ApiController]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public sealed class HRMBangCongController : ControllerBase
    {
        private readonly IHRMBangCongService _service;

        public HRMBangCongController(IHRMBangCongService service)
        {
            _service = service;
        }

        [HttpGet("GetPagedAsync")]
        public Task<ActionResult<HRMBangCongReportPage>> GetPagedAsync(
            [FromQuery] HRMBangCongReportFilter filter)
        {
            return LoadReportAsync(filter);
        }

        [HttpPost("GetPagedAsync")]
        public Task<ActionResult<HRMBangCongReportPage>> GetFilteredPageAsync(
            [FromBody] HRMBangCongReportFilter filter)
        {
            return LoadReportAsync(filter);
        }

        [HttpPost("ExportExcelAsync")]
        public async Task<IActionResult> ExportExcelAsync(
            [FromBody] HRMBangCongReportFilter filter, [FromQuery] bool showDetails = false)
        {
            var validationError = ValidateReportFilter(filter, validatePaging: false);
            if (validationError != null)
                return BadRequest(validationError);

            if (!TryGetMembershipID(out var membershipID))
                return Forbid();

            var content = await _service.ExportExcelAsync(filter, membershipID, showDetails);
            if (content == null)
                return Forbid();

            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BangCong_{filter.Period}_{timestamp}.xlsx");
        }

        [HttpGet("GetDetailAsync")]
        public async Task<ActionResult<HRMBangCongDetail>> GetDetailAsync(
            [FromQuery] long? membershipID, [FromQuery] string? period, [FromQuery] string? language)
        {
            if (membershipID <= 0 || period is not { Length: 7 }
                || !DateOnly.TryParseExact(period + "-01", "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                return BadRequest("Nhân viên hoặc tháng không hợp lệ.");

            if (!TryGetMembershipID(out var currentMembershipID))
                return Forbid();

            var result = await _service.GetDetailAsync(
                membershipID ?? currentMembershipID, currentMembershipID, period, language);
            if (result == null)
                return Forbid();

            return Ok(result);
        }

        [HttpGet("GetEmployeeOptionsAsync")]
        public async Task<ActionResult<HRMBangCongEmployeeOptionsPage>> GetEmployeeOptionsAsync(
            long companyID, string? searchString, [FromQuery] long[] departmentIds,
            int page = 1)
        {
            if (companyID <= 0 || page < 1)
                return BadRequest("Công ty hoặc trang không hợp lệ.");

            if (departmentIds.Any(id => id <= 0))
                return BadRequest("Danh sách bộ phận không hợp lệ.");

            if (!TryGetMembershipID(out var membershipID))
                return Forbid();

            var result = await _service.GetEmployeeOptionsAsync(
                companyID, searchString, page, departmentIds, membershipID);
            if (result == null)
                return Forbid();

            return Ok(result);
        }

        [HttpGet("GetDepartmentOptionsAsync")]
        public async Task<ActionResult<List<HRMBangCongDepartmentOption>>> GetDepartmentOptionsAsync(
            long companyID, string? language)
        {
            if (companyID <= 0)
                return BadRequest("Công ty không hợp lệ.");

            if (!TryGetMembershipID(out var membershipID))
                return Forbid();

            var result = await _service.GetDepartmentOptionsAsync(companyID, language, membershipID);
            if (result == null)
                return Forbid();

            return Ok(result);
        }

        private async Task<ActionResult<HRMBangCongReportPage>> LoadReportAsync(
            HRMBangCongReportFilter filter)
        {
            var validationError = ValidateReportFilter(filter, validatePaging: true);
            if (validationError != null)
                return BadRequest(validationError);

            if (!TryGetMembershipID(out var membershipID))
                return Forbid();

            var result = await _service.GetPagedAsync(filter, membershipID);
            if (result == null)
                return Forbid();

            return Ok(result);
        }

        private static string? ValidateReportFilter(HRMBangCongReportFilter filter, bool validatePaging)
        {
            if (filter.CompanyID <= 0 || filter.Period?.Length != 7
                || !DateOnly.TryParseExact(filter.Period + "-01", "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                return "Vui lòng chọn công ty và tháng hợp lệ.";
            }

            if (validatePaging && (filter.Page < 1 || filter.PageSize is not (10 or 20 or 50 or 100)))
                return "Trang hoặc số nhân viên mỗi trang không hợp lệ.";

            if (filter.EmployeeCodes == null || filter.EmployeeCodes.Length > HRMBangCongReportFilter.MaximumEmployeeCodes
                || filter.EmployeeCodes.Any(string.IsNullOrWhiteSpace))
                return "Danh sách mã nhân viên không hợp lệ hoặc vượt quá 500 mã.";

            if (filter.DepartmentIds == null || filter.DepartmentIds.Any(id => id <= 0))
                return "Danh sách bộ phận không hợp lệ.";

            return null;
        }

        private bool TryGetMembershipID(out long membershipID)
        {
            return long.TryParse(User.FindFirst("ID")?.Value, out membershipID) && membershipID > 0;
        }
    }
}
