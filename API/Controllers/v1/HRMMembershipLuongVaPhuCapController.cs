namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMMembershipLuongVaPhuCapController : BaseController<HRMMembershipLuongVaPhuCap, IHRMMembershipLuongVaPhuCapService>
    {
        private readonly IHRMMembershipLuongVaPhuCapService _service;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HRMMembershipLuongVaPhuCapController(
            IHRMMembershipLuongVaPhuCapService service,
            IWebHostEnvironment webHostEnvironment)
            : base(service, webHostEnvironment)
        {
            _service = service;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpPost]
        [Route("GetByMemberShipCodeAndDate")]
        public async Task<BaseResult<HRMMembershipLuongVaPhuCap>> GetByMemberShipCodeAndDate()
        {
            var result = new BaseResult<HRMMembershipLuongVaPhuCap>();
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMMembershipLuongVaPhuCap>>(Request.Form["BaseParameter"]);
                if (parameter == null) { result.StatusCode = 400; result.Message = "BaseParameter is required."; return result; }
                return await _service.GetByMemberShipCodeAndDate(parameter);
            }
            catch (Exception ex) { result.StatusCode = 500; result.Message = ex.Message; return result; }
        }

        [HttpPost]
        [Route("PreviewImport")]
        public async Task<SalaryImportPreviewResult> PreviewImport()
        {
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMMembershipLuongVaPhuCap>>(Request.Form["BaseParameter"]);
                return await _service.PreviewImportAsync(parameter);
            }
            catch (Exception ex) { return new SalaryImportPreviewResult { StatusCode = 500, Message = ex.Message }; }
        }

        [HttpPost]
        [Route("SaveAndUploadExcelFile")]
        public async Task<BaseResult<HRMMembershipLuongVaPhuCap>> SaveAndUploadExcelFile()
        {
            var result = new BaseResult<HRMMembershipLuongVaPhuCap>();
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMMembershipLuongVaPhuCap>>(Request.Form["BaseParameter"]);
                var importResult = await _service.SaveAndUploadExcelFileAsync(parameter);
                if (importResult.Note != null)
                {
                    try
                    {
                        using var document = System.Text.Json.JsonDocument.Parse(importResult.Note);
                        var summary = document.RootElement;
                        importResult.Count01 = summary.GetProperty("ValidRowCount").GetDecimal();
                        importResult.Count02 = summary.GetProperty("CreateCount").GetDecimal();
                        importResult.Count03 = summary.GetProperty("UpdateCount").GetDecimal();
                        importResult.Note = summary.GetProperty("Errors").GetRawText();
                    }
                    catch { }
                }
                return importResult;
            }
            catch (Exception ex) { result.StatusCode = 500; result.Message = ex.Message; return result; }
        }

        [HttpPost]
        [Route("GetCurrentMembershipAsync")]
        public async Task<IActionResult> GetCurrentMembershipAsync()
        {
            var membershipID = GetCurrentUserID();
            if (membershipID <= 0) return Unauthorized();
            var membership = await _service.GetCurrentMembershipAsync(membershipID);
            if (membership == null) return NotFound();
            return Ok(new { membership.UserName, membership.CompanyID, membership.CompanyName });
        }

        [HttpPost]
        [Route("GetMembershipByCodeAndCompanyAsync")]
        public async Task<IActionResult> GetMembershipByCodeAndCompanyAsync()
        {
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMMembershipLuongVaPhuCap>>(Request.Form["BaseParameter"]);
                if (parameter == null)
                    return BadRequest("BaseParameter is required.");

                parameter.MembershipID = GetCurrentUserID();
                var membership = await _service.GetCurrentMembershipAsync(parameter.MembershipID.Value);
                if (membership == null || membership.CompanyID != parameter.CompanyID ||
                    !string.Equals(membership.UserName, parameter.SearchString?.Trim(), StringComparison.OrdinalIgnoreCase))
                    return NotFound("Không tìm thấy phiếu lương hoặc bạn không có quyền truy cập.");

                var html = await _service.GetMembershipByCodeAndCompanyAsync(parameter, _webHostEnvironment.WebRootPath);
                if (html == null)
                    return NotFound("Không tìm thấy phiếu lương hoặc bạn không có quyền truy cập.");
                return Content(html, "text/html; charset=utf-8");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("GetSalarySlipEmployeesAsync")]
        public async Task<IActionResult> GetSalarySlipEmployeesAsync()
        {
            var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMMembershipLuongVaPhuCap>>(Request.Form["BaseParameter"]);
            if (parameter == null) return BadRequest("BaseParameter is required.");
            var userID = GetCurrentUserID();
            if (userID <= 0) return Unauthorized();
            var result = await _service.GetSalarySlipEmployeesAsync(parameter, userID);
            return result.StatusCode == 403 ? Forbid() : Ok(result);
        }

        [HttpPost]
        [Route("GetSalarySlipForEmployeeAsync")]
        public async Task<IActionResult> GetSalarySlipForEmployeeAsync()
        {
            var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMMembershipLuongVaPhuCap>>(Request.Form["BaseParameter"]);
            if (parameter == null) return BadRequest("BaseParameter is required.");
            var userID = GetCurrentUserID();
            if (userID <= 0) return Unauthorized();
            var html = await _service.GetSalarySlipForEmployeeAsync(parameter, userID, _webHostEnvironment.WebRootPath);
            return html == null ? NotFound("Không tìm thấy phiếu lương.") : Content(html, "text/html; charset=utf-8");
        }

        private long GetCurrentUserID()
        {
            var idValue = User.FindFirst("ID")?.Value
                ?? User.FindFirst("UserID")?.Value
                ?? User.FindFirst("MembershipID")?.Value
                ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return long.TryParse(idValue, out var id) ? id : 0;
        }
    }
}
