using System.Globalization;

namespace API.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/AnnualLeaveBalance")]
    public class AnnualLeaveBalanceController : BaseController
    {
        private readonly IAnnualLeaveBalanceService _annualLeaveBalanceService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AnnualLeaveBalanceController(
            IAnnualLeaveBalanceService annualLeaveBalanceService,
            IWebHostEnvironment webHostEnvironment)
        {
            _annualLeaveBalanceService = annualLeaveBalanceService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpPost("GetPagedListAsync")]
        public async Task<BaseResult<AnnualLeaveBalanceDto>> GetPagedListAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceFilter>(Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveBalanceDto> { StatusCode = 400, Message = "Bộ lọc số dư phép năm không hợp lệ." };
                }
                return await _annualLeaveBalanceService.GetPagedListAsync(filter);
            }
            catch (ArgumentException exception)
            {
                return new BaseResult<AnnualLeaveBalanceDto> { StatusCode = 400, Message = exception.Message };
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveBalanceDto> { StatusCode = 500, Message = exception.Message };
            }
        }

        [HttpPost("GetDepartmentOptionsAsync")]
        public async Task<ActionResult<List<AnnualLeaveDepartmentOptionDto>>> GetDepartmentOptionsAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceFilter>(Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc option bộ phận không hợp lệ." });
                }
                return Ok(await _annualLeaveBalanceService.GetDepartmentOptionsAsync(filter));
            }
            catch (Exception exception)
            {
                return StatusCode(500, new { Message = exception.Message });
            }
        }

        [HttpPost("GetEmployeeOptionsAsync")]
        public async Task<ActionResult<BaseResult<AnnualLeaveBalanceEmployeeOptionDto>>> GetEmployeeOptionsAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceEmployeeOptionsFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null || filter.CompanyID <= 0)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc nhân viên không hợp lệ." });
                }
                return Ok(await _annualLeaveBalanceService.GetEmployeeOptionsAsync(filter));
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Không thể tải danh sách nhân viên." });
            }
        }

        [HttpPost("SyncAsync")]
        public async Task<BaseResult<AnnualLeaveBalanceSyncResultDto>> SyncAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceSyncFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveBalanceSyncResultDto>
                    {
                        StatusCode = 400,
                        Message = "Bộ lọc đồng bộ số dư phép năm không hợp lệ."
                    };
                }

                var currentUserId = User.FindFirst("ID")?.Value;
                if (!long.TryParse(currentUserId, out var updatedByMembershipId) || updatedByMembershipId <= 0)
                {
                    return new BaseResult<AnnualLeaveBalanceSyncResultDto>
                    {
                        StatusCode = 401,
                        Message = "Token không có Membership ID hợp lệ."
                    };
                }

                return await _annualLeaveBalanceService.SyncBalanceAsync(filter, updatedByMembershipId);
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveBalanceSyncResultDto>
                {
                    StatusCode = 500,
                    Message = exception.Message
                };
            }
        }

        [HttpPost("SaveSingleAsync")]
        public async Task<BaseResult<AnnualLeaveBalanceDto>> SaveSingleAsync()
        {
            try
            {
                var request = JsonConvert.DeserializeObject<AnnualLeaveBalanceAdjustDto>(Request.Form["BaseParameter"].ToString());
                if (request == null)
                {
                    return new BaseResult<AnnualLeaveBalanceDto> { StatusCode = 400, Message = "Dữ liệu cập nhật số dư không hợp lệ." };
                }

                var currentUserId = User.FindFirst("ID")?.Value;
                if (!long.TryParse(currentUserId, out var updatedByMembershipId) || updatedByMembershipId <= 0)
                {
                    return new BaseResult<AnnualLeaveBalanceDto>
                    {
                        StatusCode = 401,
                        Message = "Token không có Membership ID hợp lệ."
                    };
                }

                return await _annualLeaveBalanceService.AdjustSingleAsync(
                    request,
                    updatedByMembershipId);
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveBalanceDto> { StatusCode = 500, Message = exception.Message };
            }
        }

        [HttpPost("DownloadTemplateAsync")]
        public async Task<IActionResult> DownloadTemplateAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceFilter>(Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return BadRequest(new { Message = "Bộ lọc tải file mẫu không hợp lệ." });
                }
                var file = await _annualLeaveBalanceService.DownloadTemplateAsync(filter);
                return File(file.Content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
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

        [HttpPost("ImportExcelAsync")]
        [RequestSizeLimit(20 * 1024 * 1024)]
        public async Task<AnnualLeaveBalanceImportResultDto> ImportExcelAsync()
        {
            var result = new AnnualLeaveBalanceImportResultDto();
            try
            {
                if (!Request.HasFormContentType)
                {
                    result.Errors.Add("Yêu cầu phải là multipart/form-data.");
                    return result;
                }

                var form = await Request.ReadFormAsync();
                var uploadedFile = form.Files.GetFile("file");
                if (uploadedFile == null || uploadedFile.Length == 0)
                {
                    result.Errors.Add("Vui lòng chọn file Excel có dữ liệu.");
                    return result;
                }
                if (!string.Equals(Path.GetExtension(uploadedFile.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    result.Errors.Add("Chỉ hỗ trợ file Excel .xlsx.");
                    return result;
                }
                if (!int.TryParse(form["year"], out var year))
                {
                    result.Errors.Add("Năm áp dụng không hợp lệ.");
                    return result;
                }
                if (!long.TryParse(form["companyId"], out var companyId) || companyId <= 0)
                {
                    result.Errors.Add("Công ty áp dụng không hợp lệ.");
                    return result;
                }
                if (!DateTime.TryParseExact(
                        form["openingDate"].ToString(),
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var openingDate))
                {
                    result.Errors.Add("Ngày chốt tồn không hợp lệ.");
                    return result;
                }

                var currentUserId = User.FindFirst("ID")?.Value;
                if (!long.TryParse(currentUserId, out var updatedByMembershipId) || updatedByMembershipId <= 0)
                {
                    result.Errors.Add("Token không có Membership ID hợp lệ.");
                    return result;
                }

                var webRootPath = string.IsNullOrWhiteSpace(_webHostEnvironment.WebRootPath)
                    ? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot")
                    : _webHostEnvironment.WebRootPath;
                var webRootUrl = UriHelper.BuildAbsolute(Request.Scheme, Request.Host, Request.PathBase);
                await using var uploadedStream = uploadedFile.OpenReadStream();
                var savedFilePath = await _annualLeaveBalanceService.SaveUploadedFileAsync(
                    uploadedStream,
                    uploadedFile.FileName,
                    webRootPath,
                    webRootUrl,
                    companyId,
                    updatedByMembershipId);

                await using var fileStream = System.IO.File.OpenRead(savedFilePath);
                return await _annualLeaveBalanceService.ImportExcelAsync(
                    fileStream,
                    companyId,
                    year,
                    openingDate,
                    form["reason"].ToString(),
                    updatedByMembershipId);
            }
            catch (Exception exception)
            {
                result.Errors.Add(exception.Message);
                return result;
            }
        }

        [HttpPost("ExportExcelAsync")]
        public async Task<IActionResult> ExportExcelAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveBalanceFilter>(Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return BadRequest(new { Message = "Bộ lọc xuất Excel không hợp lệ." });
                }
                var file = await _annualLeaveBalanceService.ExportExcelAsync(filter);
                return File(file.Content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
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
