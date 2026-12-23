namespace API.Controllers.v1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class AnnualLeaveWorkerController : BaseController
{
    private readonly IAnnualLeaveWorkerRequestService _AnnualLeaveWorkerRequestService;
    private readonly ILogger<AnnualLeaveWorkerController> _logger;
    private readonly IWebHostEnvironment _WebHostEnvironment;

    public AnnualLeaveWorkerController(
        IAnnualLeaveWorkerRequestService annualLeaveWorkerRequestService,
        ILogger<AnnualLeaveWorkerController> logger,
        IWebHostEnvironment webHostEnvironment)
    {
        _AnnualLeaveWorkerRequestService = annualLeaveWorkerRequestService;
        _logger = logger;
        _WebHostEnvironment = webHostEnvironment;
    }

    [HttpPost]
    [Route("DownloadTemplateAsync")]
    public async Task<IActionResult> DownloadTemplateAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });

        try
        {
            const string fileName = "AnnualLeaveWorker_Template.xlsx";
            var webRootPath = _WebHostEnvironment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
                webRootPath = Path.Combine(_WebHostEnvironment.ContentRootPath, "wwwroot");
            var templatePath = Path.Combine(webRootPath, "templates", fileName);
            var content = await System.IO.File.ReadAllBytesAsync(templatePath, HttpContext.RequestAborted);
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            _logger.LogWarning(exception, "Thiếu file mẫu nghỉ phép công nhân trong bộ triển khai API.RD.");
            return NotFound(new { StatusCode = 404, ErrorCode = "AnnualLeaveWorkerTemplateNotFound", Message = "Không tìm thấy file mẫu nghỉ phép công nhân. Vui lòng liên hệ quản trị để kiểm tra bộ triển khai API.RD." });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải file mẫu nghỉ phép công nhân.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerTemplateDownloadFailed", Message = "Không thể tải file mẫu nghỉ phép công nhân." });
        }
    }

    [HttpPost]
    [Route("ValidateUploadExcelAsync")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public Task<IActionResult> ValidateUploadExcelAsync() => HandleExcelUploadAsync(saveAudit: false);

    [HttpPost]
    [Route("SaveUploadedExcelFileAsync")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public Task<IActionResult> SaveUploadedExcelFileAsync() => HandleExcelUploadAsync(saveAudit: true);

    private async Task<IActionResult> HandleExcelUploadAsync(bool saveAudit)
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Gửi file và thông tin phiếu bằng FormData." });
        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            if (!int.TryParse(form["ApprovalRequestId"], out var approvalRequestId) || approvalRequestId <= 0
                || !long.TryParse(form["CompanyId"], out var companyId) || companyId <= 0)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidImportRequest", Message = "Mã phiếu hoặc công ty không hợp lệ." });
            var file = form.Files.GetFile("file");
            if (file == null || form.Files.Count != 1)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidExcelFile", Message = "Chọn đúng một file Excel trong trường file." });
            var result = saveAudit
                ? await _AnnualLeaveWorkerRequestService.SaveUploadedExcelFileAsync(
                    membershipId, approvalRequestId, companyId, file, HttpContext.RequestAborted)
                : await _AnnualLeaveWorkerRequestService.ValidateUploadExcelAsync(
                    membershipId, approvalRequestId, companyId, file, HttpContext.RequestAborted);
            if (!result.Identity.Success) return StatusCode(result.Identity.StatusCode, result.Identity);
            return Ok(result.Data);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested) { throw; }
        catch (InvalidDataException)
        {
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidUploadContent", Message = "Nội dung upload không hợp lệ." });
        }
        catch (Exception exception)
        {
            if (!saveAudit)
            {
                _logger.LogError(exception, "Lỗi kiểm tra Excel nghỉ phép công nhân.");
                return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerExcelValidationFailed", Message = "Không thể kiểm tra file Excel nghỉ phép công nhân." });
            }
            _logger.LogError(exception, "Lỗi lưu Excel import nghỉ phép công nhân và audit.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerExcelApplyFailed", Message = "Không thể xác nhận lưu file Excel và audit. Chưa áp dụng danh sách công nhân; vui lòng kiểm tra trước khi thử lại." });
        }
    }

    private string ResolveWebRootPath() => string.IsNullOrWhiteSpace(_WebHostEnvironment.WebRootPath)
        ? Path.Combine(_WebHostEnvironment.ContentRootPath, "wwwroot")
        : _WebHostEnvironment.WebRootPath;

    [HttpPost]
    [Route("CreateDraftAsync")]
    public async Task<ActionResult<AnnualLeaveWorkerCreateDraftResult>> CreateDraftAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });

        try
        {
            var result = await _AnnualLeaveWorkerRequestService.CreateDraftAsync(membershipId, HttpContext.RequestAborted);
            if (!result.Success)
                return StatusCode(result.StatusCode, result);
            return Ok(result);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tạo nháp nghỉ phép công nhân của người đăng nhập.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerCreateDraftFailed", Message = "Không thể tạo nháp nghỉ phép công nhân." });
        }
    }

    [HttpPost]
    [Route("CopyDraftAsync")]
    public async Task<IActionResult> CopyDraftAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Gửi mã phiếu nguồn bằng FormData trong trường ApprovalRequestId." });

        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            if (!int.TryParse(form["ApprovalRequestId"].ToString(), out var approvalRequestId) || approvalRequestId <= 0)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidApprovalRequestId", Message = "Mã phiếu nguồn không hợp lệ." });

            var result = await _AnnualLeaveWorkerRequestService.CopyDraftAsync(membershipId, approvalRequestId, HttpContext.RequestAborted);
            if (result.Success)
                return Ok(new { result.StatusCode, result.ApprovalRequestId, result.WorkerRequestId, result.RequestCode, Status = "Draft" });
            return StatusCode(result.StatusCode, result);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi sao chép phiếu nghỉ phép công nhân.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerCopyDraftFailed", Message = "Chưa xác nhận được kết quả sao chép. Vui lòng kiểm tra danh sách phiếu trước khi thử lại." });
        }
    }

    [HttpPost]
    [Route("SaveDraftAsync")]
    [RequestSizeLimit(26 * 1024 * 1024)]
    public Task<IActionResult> SaveDraftAsync() => SaveDraftFormAsync(submit: false);

    [HttpPost]
    [Route("SubmitDraftAsync")]
    [RequestSizeLimit(26 * 1024 * 1024)]
    public Task<IActionResult> SubmitDraftAsync() => SaveDraftFormAsync(submit: true);

    private async Task<IActionResult> SaveDraftFormAsync(bool submit)
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Gửi dữ liệu bằng FormData trong trường BaseParameter." });
        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            var files = form.Files.GetFiles("files");
            if (files.Count != form.Files.Count)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidAttachments", Message = "Gửi file đính kèm trong trường files." });
            var model = JsonConvert.DeserializeObject<AnnualLeaveWorkerSaveModel>(form["BaseParameter"].ToString());
            if (model == null)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidDraftData", Message = "Dữ liệu bản nháp không hợp lệ." });
            var result = submit
                ? await _AnnualLeaveWorkerRequestService.SubmitDraftAsync(membershipId, model, HttpContext.RequestAborted, files)
                : await _AnnualLeaveWorkerRequestService.SaveDraftAsync(membershipId, model, HttpContext.RequestAborted, files);
            return StatusCode(result.StatusCode, result);
        }
        catch (Newtonsoft.Json.JsonException)
        {
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidDraftJson", Message = "BaseParameter không phải JSON bản nháp hợp lệ." });
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            if (submit)
            {
                _logger.LogError(exception, "Lỗi xử lý gửi duyệt phiếu nghỉ phép công nhân.");
                return StatusCode(500, new { StatusCode = 500, ErrorCode = "DraftSubmitFailed", Message = "Chưa xác nhận được kết quả gửi duyệt. Vui lòng tải lại phiếu." });
            }
            _logger.LogError(exception, "Lỗi chuẩn bị lưu nháp nghỉ phép công nhân.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "DraftSaveFailed", Message = "Không thể xử lý lưu nháp. Vui lòng tải lại phiếu trước khi thử lại." });
        }
    }

    [HttpPost]
    [Route("RecallApprovalAsync")]
    public async Task<IActionResult> RecallApprovalAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Gửi mã phiếu bằng FormData trong trường ApprovalRequestId." });

        var approvalRequestId = 0;
        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            if (!int.TryParse(form["ApprovalRequestId"].ToString(), out approvalRequestId) || approvalRequestId <= 0)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidApprovalRequestId", Message = "Mã phiếu không hợp lệ." });

            var result = await _AnnualLeaveWorkerRequestService.RecallApprovalAsync(
                membershipId, approvalRequestId, HttpContext.RequestAborted);
            return StatusCode(result.StatusCode, result);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi thu hồi phiếu nghỉ phép công nhân {ApprovalRequestId}.", approvalRequestId);
            return StatusCode(500, new AnnualLeaveWorkerSaveResult
            {
                StatusCode = 500,
                ApprovalRequestId = approvalRequestId,
                ErrorCode = "RecallOutcomeUncertain",
                OutcomeUncertain = true,
                Message = "Chưa xác nhận được kết quả thu hồi. Vui lòng tải lại phiếu."
            });
        }
    }

    [HttpPost]
    [Route("GetDraftAsync")]
    public async Task<ActionResult<AnnualLeaveWorkerDraftResult>> GetDraftAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Thông tin phiếu phải gửi bằng FormData trong trường ApprovalRequestId." });

        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            if (!int.TryParse(form["ApprovalRequestId"].ToString(), out var approvalRequestId) || approvalRequestId <= 0)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidApprovalRequestId", Message = "Mã phiếu không hợp lệ." });

            var result = await _AnnualLeaveWorkerRequestService.GetDraftAsync(
                membershipId, approvalRequestId, HttpContext.RequestAborted);
            if (!result.Identity.Success)
            {
                return StatusCode(result.Identity.StatusCode, new
                {
                    result.Identity.StatusCode,
                    result.Identity.ErrorCode,
                    result.Identity.Message
                });
            }
            var draft = result.Data ?? throw new InvalidOperationException("GetDraft không trả dữ liệu khi identity hợp lệ.");
            return Ok(draft);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải nháp nghỉ phép công nhân của người đăng nhập.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerGetDraftFailed", Message = "Không thể tải nháp nghỉ phép công nhân." });
        }
    }

    [HttpPost]
    [Route("DownloadAttachmentAsync")]
    public async Task<IActionResult> DownloadAttachmentAsync([FromForm] int approvalRequestId, [FromForm] int attachmentId)
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized();

        var result = await _AnnualLeaveWorkerRequestService.DownloadAttachmentAsync(
            membershipId, approvalRequestId, attachmentId, HttpContext.RequestAborted);
        if (result.Content == null) return StatusCode(result.Identity.StatusCode,
            new { result.Identity.ErrorCode, result.Identity.Message });
        return File(result.Content, "application/octet-stream", result.Name);
    }

    [HttpPost]
    [Route("GetPrintAsync")]
    public async Task<ActionResult<AnnualLeaveWorkerPrintResult>> GetPrintAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Thông tin phiếu phải gửi bằng FormData trong trường ApprovalRequestId." });

        try
        {
            var cancellationToken = HttpContext.RequestAborted;
            var form = await Request.ReadFormAsync(cancellationToken);
            if (!int.TryParse(form["ApprovalRequestId"].ToString(), out var approvalRequestId) || approvalRequestId <= 0)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidApprovalRequestId", Message = "Mã phiếu không hợp lệ." });

            var result = await _AnnualLeaveWorkerRequestService.GetPrintAsync(membershipId, approvalRequestId, cancellationToken);
            if (!result.Identity.Success)
                return StatusCode(result.Identity.StatusCode, new
                {
                    result.Identity.StatusCode,
                    result.Identity.ErrorCode,
                    result.Identity.Message
                });

            return Ok(result.Data ?? throw new InvalidOperationException("GetPrint không trả dữ liệu khi phiếu hợp lệ."));
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải dữ liệu in phiếu nghỉ phép công nhân.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerGetPrintFailed", Message = "Không thể tải dữ liệu in phiếu nghỉ phép công nhân." });
        }
    }

    [HttpPost]
    [Route("GetWorkerLookupsAsync")]
    public async Task<ActionResult<AnnualLeaveWorkerWorkerLookupResult>> GetWorkerLookupsAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Thông tin tra cứu phải gửi bằng FormData." });

        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            long? companyId = null;
            var companyValue = form["CompanyId"].ToString();
            if (!string.IsNullOrWhiteSpace(companyValue))
            {
                if (!long.TryParse(companyValue, out var parsedCompanyId) || parsedCompanyId <= 0)
                    return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidCompanyId", Message = "Mã công ty không hợp lệ." });
                companyId = parsedCompanyId;
            }
            var search = form["Search"].ToString();

            var result = await _AnnualLeaveWorkerRequestService.GetWorkerLookupsAsync(
                membershipId, companyId, string.IsNullOrWhiteSpace(search) ? null : search, HttpContext.RequestAborted);
            if (result.StatusCode != 200) return StatusCode(result.StatusCode, result);
            return Ok(result);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải danh mục form nghỉ phép công nhân của người đăng nhập.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerLookupFailed", Message = "Không thể tải danh mục công ty/công nhân." });
        }
    }

    [HttpPost]
    [Route("ExportExcelAsync")]
    public async Task<IActionResult> ExportExcelAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Bộ lọc phải gửi bằng FormData trong trường BaseParameter." });
        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            var serializedFilter = form["BaseParameter"].ToString();
            if (string.IsNullOrWhiteSpace(serializedFilter))
                return BadRequest(new { StatusCode = 400, ErrorCode = "MissingFilter", Message = "Thiếu bộ lọc BaseParameter." });
            var filter = JsonConvert.DeserializeObject<AnnualLeaveWorkerRequestListFilter>(serializedFilter);
            if (filter == null)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFilter", Message = "Thông tin bộ lọc không hợp lệ." });
            var result = await _AnnualLeaveWorkerRequestService.ExportExcelAsync(membershipId, filter, HttpContext.RequestAborted);
            if (!result.Identity.Success)
                return StatusCode(result.Identity.StatusCode, new { result.Identity.StatusCode, result.Identity.ErrorCode, result.Identity.Message });
            var file = result.File ?? throw new InvalidOperationException("Export không trả file khi identity hợp lệ.");
            return File(file.Content, file.ContentType, file.FileName);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested) { throw; }
        catch (JsonException)
        {
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFilterJson", Message = "JSON bộ lọc không hợp lệ hoặc sai kiểu dữ liệu." });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFilterArgument", Message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi xuất Excel nghỉ phép công nhân của người đăng nhập.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerExportFailed", Message = "Không thể xuất Excel nghỉ phép công nhân." });
        }
    }

    [HttpPost]
    [Route("GetListAsync")]
    public async Task<ActionResult<AnnualLeaveWorkerRequestListResult>> GetListAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });

        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Bộ lọc phải gửi bằng FormData trong trường BaseParameter." });

        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            var serializedFilter = form["BaseParameter"].ToString();
            if (string.IsNullOrWhiteSpace(serializedFilter))
                return BadRequest(new { StatusCode = 400, ErrorCode = "MissingFilter", Message = "Thiếu bộ lọc BaseParameter." });

            var filter = JsonConvert.DeserializeObject<AnnualLeaveWorkerRequestListFilter>(serializedFilter);
            if (filter == null)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFilter", Message = "Thông tin bộ lọc không hợp lệ." });

            var result = await _AnnualLeaveWorkerRequestService.GetListAsync(
                membershipId, filter, HttpContext.RequestAborted);
            if (!result.Identity.Success)
            {
                return StatusCode(result.Identity.StatusCode, new
                {
                    result.Identity.StatusCode,
                    result.Identity.ErrorCode,
                    result.Identity.Message
                });
            }

            return Ok(result.Data);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (JsonException)
        {
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFilterJson", Message = "JSON bộ lọc không hợp lệ hoặc sai kiểu dữ liệu." });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFilterArgument", Message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi khi tải danh sách nghỉ phép công nhân của người đăng nhập.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerListFailed", Message = "Không thể tải danh sách nghỉ phép công nhân." });
        }
    }

    [HttpPost]
    [Route("GetDepartmentTreeAsync")]
    public async Task<IActionResult> GetDepartmentTreeAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        try
        {
            var language = Request.Headers["Accept-Language"].ToString();
            var result = await _AnnualLeaveWorkerRequestService.GetDepartmentTreeAsync(membershipId, language, HttpContext.RequestAborted);
            if (!result.Identity.Success) return StatusCode(result.Identity.StatusCode, result.Identity);
            return Ok(result.Data);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải cây bộ phận nghỉ phép công nhân.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "DepartmentTreeLoadFailed", Message = "Không thể tải cây bộ phận." });
        }
    }

    [HttpPost]
    [Route("DeleteDraftAsync")]
    public async Task<IActionResult> DeleteDraftAsync()
    {
        if (!long.TryParse(User.FindFirst("ID")?.Value, out var membershipId) || membershipId <= 0)
            return Unauthorized(new { StatusCode = 401, ErrorCode = "InvalidMembershipId", Message = "Token không có Membership ID hợp lệ." });
        if (!Request.HasFormContentType)
            return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidFormContentType", Message = "Mã phiếu phải gửi bằng FormData." });

        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            if (!int.TryParse(form["ApprovalRequestId"].ToString(), out var approvalRequestId) || approvalRequestId <= 0)
                return BadRequest(new { StatusCode = 400, ErrorCode = "InvalidApprovalRequestId", Message = "Mã phiếu không hợp lệ." });

            var result = await _AnnualLeaveWorkerRequestService.DeleteDraftAsync(
                membershipId, approvalRequestId, HttpContext.RequestAborted);
            if (!result.Success)
                return StatusCode(result.StatusCode, new { result.StatusCode, result.ErrorCode, result.Message });
            return Ok(new { result.StatusCode, Message = "Đã xóa bản nháp." });
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi xóa nháp nghỉ phép công nhân của người đăng nhập.");
            return StatusCode(500, new { StatusCode = 500, ErrorCode = "AnnualLeaveWorkerDeleteDraftFailed", Message = "Không thể xóa bản nháp nghỉ phép công nhân." });
        }
    }
}
