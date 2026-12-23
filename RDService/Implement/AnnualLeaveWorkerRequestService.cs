using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace RDService.Implement;

public class AnnualLeaveWorkerRequestService : IAnnualLeaveWorkerRequestService
{
    private readonly global::Context.Context.Context _ErpContext;
    private readonly RDContext.Context.Context _RadContext;
    private readonly IAnnualLeaveWorkerRequestRepository _AnnualLeaveWorkerRequestRepository;
    private readonly ICompanyRepository _CompanyRepository;
    private readonly IMembershipRepository _MembershipRepository;
    private readonly IContactDepartmentRepository _ContactDepartmentRepository;
    private readonly IContactPersonRepository _ContactPersonRepository;
    private readonly ILookupItemRepository _LookupItemRepository;
    private readonly IApprovalRequestRepository _ApprovalRequestRepository;
    private readonly IApprovalApproverRepository _ApprovalApproverRepository;
    private readonly IApprovalViewerRepository _ApprovalViewerRepository;
    private readonly IApprovalHistoryRepository _ApprovalHistoryRepository;
    private readonly IApprovalFileUploadRepository _ApprovalFileUploadRepository;
    private readonly IAnnualLeaveWorkerDetailRepository _AnnualLeaveWorkerDetailRepository;
    private readonly IAnnualLeaveWorkerEmailService _AnnualLeaveWorkerEmailService;
    private readonly IConfiguration _configuration;
    private const int MaximumAttachments = 10;
    private const long MaximumAttachmentSize = 10 * 1024 * 1024;
    private const long MaximumAttachmentUploadSize = 25 * 1024 * 1024;
    private static readonly HashSet<string> AttachmentExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".png", ".ppt", ".pptx" };
    private const long MaximumExcelFileSize = 5 * 1024 * 1024;
    private const int MaximumImportRows = 2000;
    private const int ImportColumnCount = 8;
    private const int MaximumDraftTitleLength = 200;
    private const int MaximumDraftLeaveTypeLength = 10;
    private const int MaximumWorkerSnapshotLength = 200;
    private readonly Microsoft.Extensions.Logging.ILogger<AnnualLeaveWorkerRequestService> _logger;

    public AnnualLeaveWorkerRequestService(
        global::Context.Context.Context erpContext,
        RDContext.Context.Context radContext,
        IAnnualLeaveWorkerRequestRepository annualLeaveWorkerRequestRepository,
        ICompanyRepository companyRepository,
        IMembershipRepository membershipRepository,
        IContactDepartmentRepository contactDepartmentRepository,
        IContactPersonRepository contactPersonRepository,
        ILookupItemRepository lookupItemRepository,
        Microsoft.Extensions.Logging.ILogger<AnnualLeaveWorkerRequestService> logger,
        IApprovalRequestRepository approvalRequestRepository,
        IApprovalApproverRepository approvalApproverRepository,
        IApprovalViewerRepository approvalViewerRepository,
        IApprovalHistoryRepository approvalHistoryRepository,
        IApprovalFileUploadRepository approvalFileUploadRepository,
        IAnnualLeaveWorkerDetailRepository annualLeaveWorkerDetailRepository,
        IAnnualLeaveWorkerEmailService annualLeaveWorkerEmailService,
        IConfiguration configuration)
    {
        _ErpContext = erpContext;
        _RadContext = radContext;
        _configuration = configuration;
        _AnnualLeaveWorkerRequestRepository = annualLeaveWorkerRequestRepository;
        _CompanyRepository = companyRepository;
        _MembershipRepository = membershipRepository;
        _ContactDepartmentRepository = contactDepartmentRepository;
        _ContactPersonRepository = contactPersonRepository;
        _LookupItemRepository = lookupItemRepository;
        _logger = logger;
        _ApprovalRequestRepository = approvalRequestRepository;
        _ApprovalApproverRepository = approvalApproverRepository;
        _ApprovalViewerRepository = approvalViewerRepository;
        _ApprovalHistoryRepository = approvalHistoryRepository;
        _ApprovalFileUploadRepository = approvalFileUploadRepository;
        _AnnualLeaveWorkerDetailRepository = annualLeaveWorkerDetailRepository;
        _AnnualLeaveWorkerEmailService = annualLeaveWorkerEmailService;
    }

    public async Task<AnnualLeaveWorkerSaveResult> RecallApprovalAsync(long membershipId, int approvalRequestId,
        CancellationToken cancellationToken = default)
    {
        var result = new AnnualLeaveWorkerSaveResult { ApprovalRequestId = approvalRequestId };
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success)
        {
            result.StatusCode = identity.StatusCode;
            result.ErrorCode = identity.ErrorCode;
            result.Message = identity.Message;
            return result;
        }

        if (approvalRequestId <= 0)
        {
            result.StatusCode = 400;
            result.ErrorCode = "InvalidApprovalRequestId";
            result.Message = "Mã phiếu không hợp lệ.";
            return result;
        }

        var approval = await _ApprovalRequestRepository.GetOwnedAnnualLeaveWorkerAsync(
            approvalRequestId, identity.ContactPersonId, cancellationToken);
        var workerRequest = approval == null ? null : await _AnnualLeaveWorkerRequestRepository
            .GetByApprovalRequestIdAsync(approvalRequestId, cancellationToken);
        if (approval == null || workerRequest == null)
        {
            result.StatusCode = 404;
            result.ErrorCode = "RecallRequestNotFound";
            result.Message = "Không tìm thấy phiếu thuộc bạn.";
            return result;
        }

        result.WorkerRequestId = workerRequest.Id;
        result.RequestCode = approval.RequestCode;
        if (approval.Status is not ("Pending" or "InProgress" or "RelatedPending"))
        {
            result.StatusCode = 409;
            result.Status = approval.Status;
            result.ErrorCode = "RecallNotAllowed";
            result.Message = "Phiếu không ở trạng thái cho phép thu hồi.";
            return result;
        }

        using var transaction = await _RadContext.Database.BeginTransactionAsync(cancellationToken);
        if (await _ApprovalRequestRepository.RecallApprovalAsync(approval, DateTime.Now, cancellationToken) != 1)
        {
            result.StatusCode = 409;
            result.ErrorCode = "RecallConflict";
            result.Message = "Phiếu đã thay đổi. Vui lòng tải lại trước khi thử thu hồi.";
            return result;
        }

        await _ApprovalApproverRepository.ResetRecalledStepsAsync(approvalRequestId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        result.StatusCode = 200;
        result.Status = "Draft";
        result.Message = "Đã thu hồi phiếu về bản nháp.";
        return result;
    }

    public Task<AnnualLeaveWorkerSaveResult> SaveDraftAsync(long membershipId, AnnualLeaveWorkerSaveModel model,
        CancellationToken cancellationToken = default, IReadOnlyList<IFormFile>? files = null) =>
        SaveDraftCoreAsync(membershipId, model, submitForApproval: false, files ?? Array.Empty<IFormFile>(), cancellationToken);

    public Task<AnnualLeaveWorkerSaveResult> SubmitDraftAsync(long membershipId, AnnualLeaveWorkerSaveModel model,
        CancellationToken cancellationToken = default, IReadOnlyList<IFormFile>? files = null) =>
        SaveDraftCoreAsync(membershipId, model, submitForApproval: true, files ?? Array.Empty<IFormFile>(), cancellationToken);

    private async Task<AnnualLeaveWorkerSaveResult> SaveDraftCoreAsync(long membershipId, AnnualLeaveWorkerSaveModel model,
        bool submitForApproval, IReadOnlyList<IFormFile> files,
        CancellationToken cancellationToken = default)
    {
        var result = new AnnualLeaveWorkerSaveResult { ApprovalRequestId = model?.ApprovalRequestId ?? 0 };
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success)
        {
            result.StatusCode = identity.StatusCode;
            result.ErrorCode = identity.ErrorCode;
            result.Message = identity.Message;
            return result;
        }
        result.StatusCode = 400;
        result.ErrorCode = "InvalidDraftData";
        if (model == null || model.ApprovalRequestId <= 0 || model.CompanyId <= 0
            || string.IsNullOrWhiteSpace(model.Title) || model.Title.Trim().Length > MaximumDraftTitleLength)
        {
            result.Message = "Mã phiếu, công ty hoặc tiêu đề không hợp lệ (tiêu đề tối đa 200 ký tự).";
            return result;
        }
        var draft = await _AnnualLeaveWorkerRequestRepository.GetDraftAsync(identity.ContactPersonId, model.ApprovalRequestId, cancellationToken);
        if (draft == null || !draft.CanEdit)
        {
            result.Status = draft?.Status;
            result.StatusCode = submitForApproval && draft == null ? 404 : 409;
            result.ErrorCode = result.StatusCode == 404 ? "DraftNotFound" : "DraftNotEditable";
            result.Message = "Không tìm thấy bản nháp thuộc bạn hoặc phiếu không còn được sửa.";
            return result;
        }
        result.WorkerRequestId = draft.WorkerRequestId;
        result.RequestCode = draft.RequestCode;
        result.Status = "Draft";
        var removals = model.AttachmentsToRemove?.Distinct().ToArray() ?? Array.Empty<int>();
        if (files.Count > MaximumAttachments || files.Any(file => file.Length <= 0 || file.Length > MaximumAttachmentSize)
            || files.Sum(file => file.Length) > MaximumAttachmentUploadSize
            || files.Any(file => !IsAllowedAttachmentName(GetAttachmentName(file.FileName)))
            || removals.Any(id => id <= 0))
        {
            result.ErrorCode = "InvalidAttachments";
            result.Message = "File đính kèm không hợp lệ. Kiểm tra loại file, số lượng và dung lượng.";
            return result;
        }
        var companies = await _CompanyRepository.GetActiveCompaniesAsync(16);
        if (!companies.Any(company => company.ID == model.CompanyId))
        {
            result.Message = "Công ty không hợp lệ.";
            return result;
        }
        model.Details ??= new();
        model.Approvers ??= new();
        model.Viewers ??= new();
        if (model.Details.Any(detail => detail == null) || model.Approvers.Any(person => person == null)
            || model.Viewers.Any(person => person == null))
        {
            result.Message = "Danh sách có phần tử không hợp lệ.";
            return result;
        }
        if (model.Approvers.Any(person => person.UserId <= 0 || person.Order <= 0
                || (person.Role != "Approver" && person.Role != "Related"))
            || model.Viewers.Any(person => person.UserId <= 0)
            || model.Approvers.Select(person => person.UserId).Distinct().Count() != model.Approvers.Count
            || model.Viewers.Select(person => person.UserId).Distinct().Count() != model.Viewers.Count)
        {
            result.Message = "Người tham gia/vai trò/thứ tự không hợp lệ hoặc trùng người trong cùng danh sách.";
            return result;
        }
        var participantIds = model.Approvers.Select(person => person.UserId).Concat(model.Viewers.Select(person => person.UserId)).Distinct().ToList();
        var activePeople = await _RadContext.ContactPerson.AsNoTracking()
            .Where(person => participantIds.Contains((int)person.Id) && person.IsActive)
            .Select(person => person.Id).ToListAsync(cancellationToken);
        if (activePeople.Count != participantIds.Count)
        {
            result.Message = "Một hoặc nhiều người tham gia không tồn tại hoặc đã ngừng hoạt động.";
            return result;
        }
        var assignments = await (from detail in _RadContext.ContactDetail.AsNoTracking()
                                 join department in _RadContext.ContactDepartment.AsNoTracking().Where(department => department.IsActive)
                                     on detail.ContactDepartmentId equals (int)department.Id
                                 where participantIds.Contains(detail.ContactPersonId)
                                 orderby detail.ContactDepartmentId
                                 select new { detail.ContactPersonId, detail.ContactDepartmentId }).ToListAsync(cancellationToken);
        foreach (var approver in model.Approvers)
        {
            if (!approver.DepartmentId.HasValue)
                approver.DepartmentId = assignments.FirstOrDefault(item => item.ContactPersonId == approver.UserId)?.ContactDepartmentId;
        }
        if (model.Approvers.Any(person => person.DepartmentId.HasValue && !assignments.Any(item =>
                item.ContactPersonId == person.UserId && item.ContactDepartmentId == person.DepartmentId))
            || model.Viewers.Any(person => person.DepartmentId.HasValue && !assignments.Any(item =>
                item.ContactPersonId == person.UserId && item.ContactDepartmentId == person.DepartmentId)))
        {
            result.Message = "Phòng ban người tham gia không còn hợp lệ; vui lòng chọn lại.";
            return result;
        }
        var selectedDetails = model.Details.Select((detail, index) => new { Detail = detail, Index = index })
            .Where(item => item.Detail.MembershipId is > 0)
            .OrderBy(item => item.Detail.SortOrder > 0 ? item.Detail.SortOrder : item.Index + 1).ToList();
        if (submitForApproval && (selectedDetails.Count == 0 || !model.Approvers.Any(person => person.Role == "Approver")
            || selectedDetails.Any(item => string.IsNullOrWhiteSpace(item.Detail.LeaveType)
                || string.IsNullOrWhiteSpace(item.Detail.LeaveReason))))
        {
            result.ErrorCode = "InvalidSubmitData";
            result.Message = "Cần ít nhất một công nhân và một người duyệt; mỗi dòng công nhân phải có loại phép và lý do.";
            return result;
        }
        var workerIds = selectedDetails.Select(item => item.Detail.MembershipId!.Value).Distinct().ToList();
        var workers = await _ErpContext.Membership.AsNoTracking()
            .Where(worker => workerIds.Contains(worker.ID) && worker.Active == true && worker.CompanyID == model.CompanyId
                && (worker.IsOffice == false || worker.IsOffice == null) && worker.UserName != null && worker.UserName != "")
            .Select(worker => new { worker.ID, worker.UserName, worker.Name, worker.CategoryHRMPhongBanID, worker.CategoryHRMPhongBanName })
            .ToListAsync(cancellationToken);
        if (workers.Count != workerIds.Count || workers.Any(worker => string.IsNullOrWhiteSpace(worker.UserName)))
        {
            result.Message = "Một hoặc nhiều công nhân không còn hoạt động, không có mã hoặc không thuộc công ty đã chọn.";
            return result;
        }
        var workersById = workers.ToDictionary(worker => worker.ID);
        var leaveCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (selectedDetails.Any(item => !string.IsNullOrWhiteSpace(item.Detail.LeaveType)))
        {
            var groupId = await _LookupItemRepository.GetLeaveTypeGroupIdAsync(cancellationToken);
            if (!groupId.HasValue)
            {
                result.Message = "Chưa cấu hình danh mục loại phép.";
                return result;
            }
            var types = await _LookupItemRepository.GetActiveLeaveTypesAsync(groupId.Value, cancellationToken);
            leaveCodes = types.Where(type => !string.IsNullOrWhiteSpace(type.Code)).Select(type => type.Code!.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
        var details = new List<AnnualLeaveWorkerDetail>();
        var periods = new List<(long WorkerId, DateTime Start, DateTime End)>();
        foreach (var item in selectedDetails)
        {
            var detail = item.Detail;
            var row = new AnnualLeaveWorkerExcelRow
            {
                FromDate = detail.FromDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
                ToDate = detail.ToDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
                FromTime = detail.FromTime?.Trim() ?? "", ToTime = detail.ToTime?.Trim() ?? ""
            };
            if (!TryReadImportPeriod(row, out var start, out var end)
                || detail.LeaveType?.Trim().Length > MaximumDraftLeaveTypeLength
                || (!string.IsNullOrWhiteSpace(detail.LeaveType) && !leaveCodes.Contains(detail.LeaveType.Trim())))
            {
                result.Message = $"Ngày/giờ hoặc loại phép không hợp lệ ở dòng {item.Index + 1}.";
                return result;
            }
            var worker = workersById[detail.MembershipId!.Value];
            var employeeCode = worker.UserName!.Trim();
            var employeeName = string.IsNullOrWhiteSpace(worker.Name) ? employeeCode : worker.Name.Trim();
            var departmentName = worker.CategoryHRMPhongBanName?.Trim();
            var minutes = (decimal)(end - start).TotalMinutes;
            var remainingMinutes = minutes % 1440;
            var additionalDays = remainingMinutes == 0 ? 0m : remainingMinutes <= 240 ? 0.5m : 1m;
            var leaveDays = decimal.Floor(minutes / 1440) + additionalDays;
            // Snapshot varchar(200), LeaveDays decimal(5,2); không cắt ngầm dữ liệu nhân sự.
            if (employeeCode.Length > MaximumWorkerSnapshotLength || employeeName.Length > MaximumWorkerSnapshotLength
                || departmentName?.Length > MaximumWorkerSnapshotLength || leaveDays > 999.99m)
            {
                result.Message = $"Thông tin nhân sự hoặc số ngày nghỉ vượt giới hạn lưu trữ ở dòng {item.Index + 1}.";
                return result;
            }
            details.Add(new AnnualLeaveWorkerDetail
            {
                MembershipId = worker.ID, EmployeeCode = employeeCode, EmployeeName = employeeName,
                DepartmentId = worker.CategoryHRMPhongBanID, DepartmentName = departmentName,
                FromDate = start.Date, FromTime = start.TimeOfDay, ToDate = end.Date, ToTime = end.TimeOfDay,
                LeaveDays = leaveDays,
                LeaveType = string.IsNullOrWhiteSpace(detail.LeaveType) ? null : leaveCodes.First(code => code.Equals(detail.LeaveType.Trim(), StringComparison.OrdinalIgnoreCase)),
                LeaveReason = string.IsNullOrWhiteSpace(detail.LeaveReason) ? null : detail.LeaveReason.Trim(), SortOrder = details.Count + 1
            });
            periods.Add((worker.ID, start, end));
        }
        foreach (var group in periods.GroupBy(period => period.WorkerId))
        {
            DateTime? latestEnd = null;
            foreach (var period in group.OrderBy(period => period.Start))
            {
                if (latestEnd.HasValue && period.Start < latestEnd.Value)
                {
                    result.Message = $"Khoảng nghỉ của công nhân MembershipId={group.Key} bị chồng lấn.";
                    return result;
                }
                latestEnd = period.End;
            }
        }
        var creatorName = await _RadContext.ContactPerson.AsNoTracking()
            .Where(person => person.Id == identity.ContactPersonId).Select(person => person.FullName).FirstOrDefaultAsync(cancellationToken);
        result.FailedStep = "Approval";
        try
        {
            result.ApprovalSaved = await SaveApprovalDraftAsync(
                identity.ContactPersonId, creatorName, model, cancellationToken);
            if (!result.ApprovalSaved)
            {
                result.Status = null;
                result.StatusCode = 409;
                result.ErrorCode = "DraftChanged";
                result.Message = "Phiếu không còn là nháp hợp lệ; chưa lưu bước Approval.";
                return result;
            }
            result.FailedStep = "BusinessData";
            result.BusinessDataSaved = await SaveBusinessDraftAsync(
                identity.ContactPersonId, identity.EmployeeCode, model.ApprovalRequestId, model.CompanyId, details, cancellationToken);
            if (!result.BusinessDataSaved)
            {
                result.Status = null;
                result.StatusCode = 409;
                result.ErrorCode = "DraftPartiallySaved";
                result.Message = "Đã lưu Approval, luồng duyệt và người xem; chưa lưu dữ liệu công nhân vì phiếu đã thay đổi. Vui lòng tải lại.";
                return result;
            }
            if (files.Count > 0 || removals.Length > 0)
            {
                result.FailedStep = "Attachments";
                var (attachmentError, reload) = await SaveAttachmentsAsync(identity.ContactPersonId, model.ApprovalRequestId,
                    files, removals, cancellationToken);
                if (attachmentError != null)
                {
                    result.StatusCode = 409;
                    if (reload) result.Status = null;
                    result.ErrorCode = "DraftAttachmentsNotSaved";
                    result.Message = $"Đã lưu dữ liệu nháp; chưa lưu thay đổi file đính kèm. {attachmentError}";
                    return result;
                }
            }
            if (submitForApproval)
            {
                result.FailedStep = "Submit";
                var submittedApprovers = await SubmitDraftForApprovalAsync(identity.ContactPersonId, creatorName, model, cancellationToken);
                if (submittedApprovers == null)
                {
                    result.Status = null;
                    result.StatusCode = 409;
                    result.ErrorCode = "DraftChanged";
                    result.Message = "Dữ liệu nháp đã lưu, nhưng lần gửi này không chuyển được trạng thái. Vui lòng tải lại phiếu.";
                    return result;
                }
                result.Status = "Pending";
                result.EmailWarning = await SendSubmitEmailsAsync(model, result.RequestCode, creatorName, submittedApprovers);
            }
            result.StatusCode = 200;
            result.ErrorCode = string.Empty;
            result.Message = submitForApproval ? "Đã gửi yêu cầu phê duyệt." : "Đã lưu bản nháp nghỉ phép công nhân.";
            result.FailedStep = null;
            return result;
        }
        catch (Exception exception)
        {
            Microsoft.Extensions.Logging.LoggerExtensions.LogError(_logger, exception,
                "Lỗi xử lý phiếu {ApprovalRequestId} tại bước {FailedStep}", model.ApprovalRequestId, result.FailedStep);
            result.StatusCode = 500;
            result.Status = null;
            result.ErrorCode = result.FailedStep == "Submit" ? "DraftSubmitOutcomeUncertain" : "DraftSaveOutcomeUncertain";
            result.OutcomeUncertain = true;
            result.Message = result.FailedStep == "Submit"
                ? "Đã lưu dữ liệu nháp, nhưng chưa xác nhận được kết quả gửi duyệt. Vui lòng tải lại phiếu."
                : result.FailedStep == "Attachments"
                ? "Đã lưu dữ liệu nháp, chưa xác nhận được kết quả lưu file đính kèm. Vui lòng tải lại phiếu."
                : result.ApprovalSaved
                ? "Đã lưu Approval, luồng duyệt và người xem; chưa xác nhận lưu dữ liệu công nhân. Vui lòng tải lại phiếu trước khi thử lại."
                : "Chưa xác nhận kết quả lưu Approval. Vui lòng tải lại phiếu trước khi thử lại.";
            return result;
        }
    }

    private async Task<string?> SendSubmitEmailsAsync(AnnualLeaveWorkerSaveModel model, string requestCode,
        string? creatorName, List<RDModels.Entities.ApprovalApprover> approvers)
    {
        const string warning = "Phiếu đã gửi duyệt. Có lỗi khi gửi một hoặc nhiều email thông báo.";
        try
        {
            // Phiếu đã commit; không bỏ thông báo chỉ vì trình duyệt ngắt kết nối.
            var approverIds = approvers.Select(step => step.ApproverId).Distinct().ToList();
            var people = (await _ContactPersonRepository.GetByIdsAsync(approverIds)).ToDictionary(person => (int)person.Id);
            var secretaries = await _ContactPersonRepository.GetSecretariesByBossIdsAsync(approverIds);
            var firstApproverId = approvers[0].ApproverId;
            var emailReceivers = new List<ContactPerson>();

            if (people.TryGetValue(firstApproverId, out var firstApprover) && !string.IsNullOrWhiteSpace(firstApprover.Email))
            {
                emailReceivers.AddRange(secretaries[firstApproverId]);
                emailReceivers.Add(firstApprover);
            }

            foreach (var step in approvers.Skip(1))
                emailReceivers.AddRange(secretaries[step.ApproverId]);

            foreach (var step in approvers.Where(step => step.ApproverRole == "Related" && step.ApproverId != firstApproverId))
                if (people.TryGetValue(step.ApproverId, out var related)) emailReceivers.Add(related);

            var triedEmailAddresses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var hasEmailError = false;
            foreach (var emailReceiver in emailReceivers)
            {
                var email = emailReceiver.Email?.Trim();
                if (string.IsNullOrEmpty(email) || !triedEmailAddresses.Add(email)) continue;

                try
                {
                    await _AnnualLeaveWorkerEmailService.SendApprovalRequestEmailAsync(email,
                        emailReceiver.FullName ?? "User", requestCode, model.Title.Trim(), creatorName ?? "System",
                        model.ApprovalRequestId, emailReceiver.PreferredLanguage ?? "vn");
                }
                catch (Exception exception)
                {
                    hasEmailError = true;
                    Microsoft.Extensions.Logging.LoggerExtensions.LogError(_logger, exception,
                        "Lỗi gửi email Submit phiếu {ApprovalRequestId} cho ContactPerson {ContactPersonId}.",
                        model.ApprovalRequestId, emailReceiver.Id);
                }
            }
            return hasEmailError ? warning : null;
        }
        catch (Exception exception)
        {
            Microsoft.Extensions.Logging.LoggerExtensions.LogError(_logger, exception,
                "Lỗi chuẩn bị email Submit phiếu {ApprovalRequestId}.", model.ApprovalRequestId);
            return warning;
        }
    }

    private async Task<List<RDModels.Entities.ApprovalApprover>?> SubmitDraftForApprovalAsync(int creatorId, string? creatorName,
        AnnualLeaveWorkerSaveModel model, CancellationToken cancellationToken)
    {
        // Không tự chạy lại bước chuyển trạng thái nếu mất phản hồi commit.
        using var transaction = await _RadContext.Database.BeginTransactionAsync(cancellationToken);
        var submittedAt = DateTime.Now;
        if (await _ApprovalRequestRepository.SubmitDraftAsync(model.ApprovalRequestId, creatorId, submittedAt, cancellationToken) != 1)
            return null;

        var approvers = await _ApprovalApproverRepository.GetByRequestIdAsync(model.ApprovalRequestId, cancellationToken);
        if (approvers.Count == 0 || !approvers.Any(person => person.ApproverRole == "Approver"))
            return null;

        await _ApprovalApproverRepository.SetSubmittedStepsAsync(model.ApprovalRequestId, approvers[0].Id,
            submittedAt, cancellationToken);
        var viewers = await _ApprovalViewerRepository.GetByRequestIdAsync(model.ApprovalRequestId, cancellationToken);
        var approverIds = approvers.Select(person => person.ApproverId).ToList();
        var excludedIds = viewers.Select(person => person.ViewerId).Concat(approverIds).ToHashSet();
        var secretaryIds = await _ContactPersonRepository.GetSecretaryIdsAsync(approverIds, cancellationToken);
        _ApprovalViewerRepository.AddRange(secretaryIds.Where(id => !excludedIds.Contains(id)).Select(id => new ApprovalViewer
        {
            ApprovalRequestId = model.ApprovalRequestId,
            ViewerId = id,
            Permission = "Secretary",
            AddedDate = submittedAt
        }).ToList());
        _ApprovalHistoryRepository.Add(new RDModels.Entities.ApprovalHistory
        {
            ApprovalRequestId = model.ApprovalRequestId,
            Action = "Submit",
            Description = $"Đã gửi yêu cầu phê duyệt: {model.Title.Trim()}",
            PerformedBy = creatorId,
            PerformedByName = creatorName,
            ActionDate = submittedAt
        });
        await _RadContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return approvers;
    }

    private async Task<bool> SaveApprovalDraftAsync(int creatorId, string? creatorName, AnnualLeaveWorkerSaveModel model,
        CancellationToken cancellationToken)
    {
        var strategy = _RadContext.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _RadContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var request = await _ApprovalRequestRepository.GetEditableDraftAsync(model.ApprovalRequestId, creatorId, cancellationToken);
                if (request == null) return false;
                request.Title = model.Title.Trim();
                request.UpdatedDate = DateTime.Now;
                await _ApprovalApproverRepository.RemoveByRequestIdAsync(request.Id, cancellationToken);
                await _ApprovalViewerRepository.RemoveByRequestIdAsync(request.Id, cancellationToken);
                // Xóa trước khi thêm lại để không va unique key theo phiếu/người tham gia.
                await _RadContext.SaveChangesAsync(cancellationToken);
                var now = DateTime.Now;
                var approvers = model.Approvers.OrderBy(approver => approver.Order)
                    .Select((approver, index) => new RDModels.Entities.ApprovalApprover
                    {
                        ApprovalRequestId = request.Id, ApproverId = approver.UserId,
                        ApproverDepartmentID = approver.DepartmentId, ApproverRole = approver.Role,
                        Sequence = index + 2, Status = "Pending", AssignedDate = now
                    }).ToList();
                _ApprovalApproverRepository.AddRange(approvers);
                _ApprovalViewerRepository.AddRange(model.Viewers.Select(viewer => new ApprovalViewer
                {
                    ApprovalRequestId = request.Id, ViewerId = viewer.UserId,
                    ViewerDepartmentID = viewer.DepartmentId, Permission = "View", IsNotified = false, AddedDate = now
                }).ToList());
                _ApprovalHistoryRepository.Add(new RDModels.Entities.ApprovalHistory
                {
                    ApprovalRequestId = request.Id, Action = "Update", Description = $"Cập nhật yêu cầu: {request.Title}",
                    PerformedBy = creatorId, PerformedByName = creatorName, ActionDate = now
                });
                await _RadContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            finally
            {
                // Không giữ entity của bước đã kết thúc hoặc bị retry trong cùng DbContext.
                foreach (var entry in _RadContext.ChangeTracker.Entries().Where(entry =>
                    entry.Entity is RDModels.Entities.ApprovalRequest || entry.Entity is RDModels.Entities.ApprovalApprover
                    || entry.Entity is ApprovalViewer || entry.Entity is RDModels.Entities.ApprovalHistory).ToList())
                    entry.State = EntityState.Detached;
            }
        });
    }

    private async Task<bool> SaveBusinessDraftAsync(int creatorId, string? employeeCode, int approvalRequestId, long companyId,
        List<AnnualLeaveWorkerDetail> details, CancellationToken cancellationToken)
    {
        var strategy = _RadContext.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _RadContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                if (await _ApprovalRequestRepository.GetEditableDraftAsync(approvalRequestId, creatorId, cancellationToken) == null)
                    return false;
                var request = await _AnnualLeaveWorkerRequestRepository.GetByApprovalRequestIdAsync(approvalRequestId, cancellationToken);
                if (request == null) return false;
                await _AnnualLeaveWorkerDetailRepository.RemoveByRequestIdAsync(request.Id, cancellationToken);
                await _RadContext.SaveChangesAsync(cancellationToken);
                request.CompanyId = companyId;
                request.UpdatedBy = creatorId;
                request.UpdatedEmployeeCode = employeeCode;
                request.UpdatedDate = DateTime.Now;
                foreach (var detail in details)
                {
                    detail.Id = 0;
                    detail.AnnualLeaveWorkerRequestId = request.Id;
                    detail.CreatedDate = DateTime.Now;
                }
                _AnnualLeaveWorkerDetailRepository.AddRange(details);
                await _RadContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            finally
            {
                foreach (var entry in _RadContext.ChangeTracker.Entries().Where(entry =>
                    entry.Entity is RDModels.Entities.ApprovalRequest || entry.Entity is AnnualLeaveWorkerRequest
                    || entry.Entity is AnnualLeaveWorkerDetail).ToList())
                    entry.State = EntityState.Detached;
            }
        });
    }

    private static string GetAttachmentName(string name) => Path.GetFileName(name.Replace('\\', '/'));

    private static bool IsAllowedAttachmentName(string name) => name.Length <= 500
        && !name.Any(char.IsControl) && AttachmentExtensions.Contains(Path.GetExtension(name));

    private string GetApprovalUploadsDirectory()
    {
        var root = _configuration["AppSettings:RadUploadRootPath"];
        var uploadRoot = !string.IsNullOrWhiteSpace(root) && Path.IsPathFullyQualified(root)
            ? Path.GetFullPath(root)
            : string.Empty;

        if (string.IsNullOrEmpty(uploadRoot) || !Directory.Exists(uploadRoot))
        {
            uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        }

        return Path.Combine(uploadRoot, "approvals");
    }

    private async Task<(string? Error, bool Reload)> SaveAttachmentsAsync(int creatorId, int requestId, IReadOnlyList<IFormFile> files,
        int[] removals, CancellationToken cancellationToken)
    {
        var added = new List<ApprovalAttachment>();
        var commitStarted = false;
        string? currentFile = null;
        try
        {
            using var transaction = await _RadContext.Database.BeginTransactionAsync(cancellationToken);
            if (await _ApprovalRequestRepository.UpdateDraftAttachmentTimestampAsync(requestId, creatorId,
                    DateTime.Now, cancellationToken) != 1)
                return ("Phiếu không còn là bản nháp hợp lệ.", true);

            var attachments = await _RadContext.ApprovalAttachments
                .Where(file => file.ApprovalRequestId == requestId && !file.IsDeleted).ToListAsync(cancellationToken);
            var removed = attachments.Where(file => removals.Contains(file.Id)).ToList();
            if (removed.Count != removals.Length)
                return ("File cần gỡ không còn tồn tại hoặc không thuộc phiếu.", true);
            if (files.Count > 0 && attachments.Count - removed.Count + files.Count > MaximumAttachments)
                return ("Phiếu chỉ được đính kèm tối đa 10 file.", true);

            if (files.Count > 0)
            {
                var directory = GetApprovalUploadsDirectory();
                Directory.CreateDirectory(directory);
                foreach (var file in files)
                {
                    currentFile = GetAttachmentName(file.FileName);
                    var extension = Path.GetExtension(currentFile).ToLowerInvariant();
                    var storedName = $"{Guid.NewGuid():N}{extension}";
                    var path = Path.Combine(directory, storedName);
                    if (path.Length > 500) throw new IOException("Đường dẫn lưu file vượt quá giới hạn.");
                    await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                    added.Add(new ApprovalAttachment
                    {
                        ApprovalRequestId = requestId, FileName = storedName, OriginalFileName = currentFile,
                        FileExtension = extension.TrimStart('.'), FileSize = file.Length, FilePath = path,
                        FileUrl = $"/uploads/approvals/{storedName}", UploadedBy = creatorId, UploadedDate = DateTime.Now
                    });
                    await file.CopyToAsync(stream, cancellationToken);
                }
            }

            currentFile = null;
            foreach (var file in removed) file.IsDeleted = true;
            _RadContext.ApprovalAttachments.AddRange(added);
            await _RadContext.SaveChangesAsync(cancellationToken);
            commitStarted = true;
            await transaction.CommitAsync(cancellationToken);
            return (null, false);
        }
        catch (Exception exception) when (!commitStarted && exception is not OperationCanceledException)
        {
            Microsoft.Extensions.Logging.LoggerExtensions.LogError(_logger, exception,
                "Không lưu được file đính kèm của phiếu {ApprovalRequestId}", requestId);
            return (currentFile == null ? "Không lưu được thay đổi trong kho file hoặc dữ liệu đính kèm."
                : $"Không lưu được file: {currentFile}.", false);
        }
        finally
        {
            // Nếu mất xác nhận commit, giữ file để tránh làm hỏng metadata có thể đã commit.
            if (!commitStarted)
            {
                foreach (var file in added)
                {
                    try { File.Delete(file.FilePath!); }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(_logger, exception,
                            "Không dọn được file upload chưa commit của phiếu {ApprovalRequestId}", requestId);
                    }
                }
            }
        }
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, Stream? Content, string? Name)> DownloadAttachmentAsync(
        long membershipId, int approvalRequestId, int attachmentId, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return (identity, null, null);
        var missing = IdentityError(404, "AttachmentNotFound", "Không tìm thấy file đính kèm.");
        if (approvalRequestId <= 0 || attachmentId <= 0
            || await _ApprovalRequestRepository.GetOwnedAnnualLeaveWorkerAsync(approvalRequestId,
                identity.ContactPersonId, cancellationToken) == null)
            return (missing, null, null);

        var file = await _RadContext.ApprovalAttachments.AsNoTracking().SingleOrDefaultAsync(attachment =>
            attachment.Id == attachmentId && attachment.ApprovalRequestId == approvalRequestId && !attachment.IsDeleted,
            cancellationToken);
        if (file == null || string.IsNullOrWhiteSpace(file.FileName) || file.FileName is "." or ".."
            || file.FileName != GetAttachmentName(file.FileName) || file.FileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return (missing, null, null);
        try
        {
            var path = Path.Combine(GetApprovalUploadsDirectory(), file.FileName);
            var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            return (identity, stream, GetAttachmentName(file.OriginalFileName ?? file.FileName));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return (missing, null, null);
        }
    }

    private async Task<bool?> SaveImportAuditAsync(ApprovalFileUpload upload, CancellationToken cancellationToken)
    {
        if (upload.RequestId is not int approvalRequestId || approvalRequestId <= 0)
            return false;

        var strategy = _RadContext.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync<bool?>(async () =>
        {
            var commitStarted = false;
            try
            {
                using var transaction = await _RadContext.Database.BeginTransactionAsync(cancellationToken);
                if (await _ApprovalRequestRepository.GetEditableDraftAsync(approvalRequestId, upload.UploadedBy, cancellationToken) == null
                    || await _AnnualLeaveWorkerRequestRepository.GetByApprovalRequestIdAsync(approvalRequestId, cancellationToken) == null)
                    return false;
                _ApprovalFileUploadRepository.Add(upload);
                await _RadContext.SaveChangesAsync(cancellationToken);
                commitStarted = true;
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception exception) when (commitStarted)
            {
                // Chưa xác nhận commit: giữ file và không để EF chạy lại bước ghi audit.
                Microsoft.Extensions.Logging.LoggerExtensions.LogError(_logger, exception,
                    "Chưa xác nhận commit audit Excel cho phiếu {ApprovalRequestId}: {StoredFileName}",
                    approvalRequestId, upload.StoredFileName);
                return null;
            }
            finally
            {
                foreach (var entry in _RadContext.ChangeTracker.Entries().Where(entry =>
                    entry.Entity is RDModels.Entities.ApprovalRequest || entry.Entity is AnnualLeaveWorkerRequest
                    || entry.Entity is ApprovalFileUpload).ToList())
                    entry.State = EntityState.Detached;
            }
        });
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerExcelValidationResult? Data)> SaveUploadedExcelFileAsync(
        long membershipId, int approvalRequestId, long companyId, Microsoft.AspNetCore.Http.IFormFile file,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateUploadExcelAsync(membershipId, approvalRequestId, companyId, file, cancellationToken);
        if (!validation.Identity.Success || validation.Data?.IsValid != true) return validation;
        var originalName = Path.GetFileName(file.FileName.Replace('\\', '/'));
        if (string.IsNullOrWhiteSpace(originalName) || originalName.Length > 500)
            return (IdentityError(400, "InvalidFileName", "Tên file không hợp lệ hoặc vượt quá 500 ký tự."), null);
        var storedName = $"{Guid.NewGuid():N}.xlsx";
        var directory = Path.GetFullPath(Path.Combine(GetApprovalUploadsDirectory(), "approval-file-upload"));
        var path = Path.Combine(directory, storedName);
        if (path.Length > 500)
            throw new InvalidOperationException("Đường dẫn lưu file Excel vượt quá giới hạn 500 ký tự.");
        Directory.CreateDirectory(directory);
        var created = false;
        bool? saved = false;
        try
        {
            await using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                created = true;
                await file.CopyToAsync(output, cancellationToken);
            }
            var upload = new ApprovalFileUpload
            {
                Module = "AnnualLeaveWorker", RequestId = approvalRequestId, CompanyId = companyId, TemplateId = 9,
                OriginalFileName = originalName, StoredFileName = storedName, FilePath = path,
                FileUrl = $"/uploads/approvals/approval-file-upload/{storedName}", FileSize = file.Length,
                UploadedBy = validation.Identity.ContactPersonId, UploadedByCode = validation.Identity.EmployeeCode,
                UploadedDate = DateTime.Now, Note = "HRM"
            };
            saved = await SaveImportAuditAsync(upload, cancellationToken);
            if (saved == null)
                return (IdentityError(500, "ExcelImportAuditOutcomeUncertain", "Chưa xác nhận được kết quả lưu audit Excel. File gốc được giữ lại; danh sách công nhân chưa được áp dụng. Vui lòng kiểm tra audit trước khi thử lại."), null);
            if (saved == false)
                return (IdentityError(409, "DraftChanged", "Phiếu không còn là nháp hợp lệ. Chưa áp dụng Excel; vui lòng tải lại phiếu."), null);
            return validation;
        }
        finally
        {
            if (created && saved == false)
            {
                try { System.IO.File.Delete(path); }
                catch (Exception exception)
                {
                    Microsoft.Extensions.Logging.LoggerExtensions.LogError(_logger, exception,
                        "Không dọn được file Excel sau khi lưu audit thất bại: {StoredFileName}", storedName);
                }
            }
        }
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerExcelValidationResult? Data)> ValidateUploadExcelAsync(
        long membershipId, int approvalRequestId, long companyId, Microsoft.AspNetCore.Http.IFormFile file,
        CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return (identity, null);
        if (approvalRequestId <= 0 || companyId <= 0)
            return (IdentityError(400, "InvalidImportRequest", "Mã phiếu hoặc công ty không hợp lệ."), null);
        var draft = await _AnnualLeaveWorkerRequestRepository.GetDraftAsync(identity.ContactPersonId, approvalRequestId, cancellationToken);
        var validModule = await _RadContext.ApprovalRequests.AsNoTracking()
            .AnyAsync(request => request.Id == approvalRequestId && request.RelatedModule == "AnnualLeaveWorker", cancellationToken);
        if (draft == null || !validModule)
            return (IdentityError(404, "DraftNotFound", "Không tìm thấy phiếu hoặc bạn không có quyền xem."), null);
        if (!draft.CanEdit)
            return (IdentityError(409, "DraftRequired", "Chỉ kiểm tra Excel cho phiếu đang ở trạng thái nháp."), null);
        var companies = await _CompanyRepository.GetActiveCompaniesAsync(16);
        if (!companies.Any(company => company.ID == companyId))
            return (IdentityError(400, "InvalidCompanyId", "Công ty không hợp lệ."), null);
        if (file == null || file.Length == 0 || file.Length > MaximumExcelFileSize
            || !string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
            return (IdentityError(400, "InvalidExcelFile", "Chọn file .xlsx có dữ liệu và dung lượng không quá 5 MB."), null);

        var result = new AnnualLeaveWorkerExcelValidationResult();
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream, cancellationToken);
        stream.Position = 0;
        try
        {
            using var package = new ExcelPackage(stream);
            if (package.Workbook.Worksheets.Count == 0)
                throw new ArgumentException("File Excel không có worksheet.");
            var worksheet = package.Workbook.Worksheets.First();
            if (worksheet.Dimension == null || worksheet.Dimension.End.Column < ImportColumnCount)
                throw new ArgumentException("File Excel phải có đủ 8 cột A–H theo thứ tự template.");
            for (var rowIndex = 2; rowIndex <= worksheet.Dimension.End.Row; rowIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!Enumerable.Range(1, ImportColumnCount).Any(column => !string.IsNullOrWhiteSpace(worksheet.Cells[rowIndex, column].Text)))
                    continue;
                result.TotalRows++;
                if (result.TotalRows > MaximumImportRows)
                {
                    result.Errors.Add("File Excel vượt quá giới hạn 2.000 dòng dữ liệu.");
                    return (identity, result);
                }
                var row = new AnnualLeaveWorkerExcelRow
                {
                    RowIndex = rowIndex,
                    EmployeeCode = worksheet.Cells[rowIndex, 1].Text.Trim(),
                    EmployeeName = worksheet.Cells[rowIndex, 2].Text.Trim(),
                    FromDate = ReadImportDate(worksheet.Cells[rowIndex, 3].Value, worksheet.Cells[rowIndex, 3].Text),
                    FromTime = ReadImportTime(worksheet.Cells[rowIndex, 4].Value, worksheet.Cells[rowIndex, 4].Text),
                    ToDate = ReadImportDate(worksheet.Cells[rowIndex, 5].Value, worksheet.Cells[rowIndex, 5].Text),
                    ToTime = ReadImportTime(worksheet.Cells[rowIndex, 6].Value, worksheet.Cells[rowIndex, 6].Text),
                    LeaveType = worksheet.Cells[rowIndex, 7].Text.Trim(),
                    LeaveReason = worksheet.Cells[rowIndex, 8].Text.Trim()
                };
                if (string.IsNullOrWhiteSpace(row.EmployeeCode)) row.Errors.Add("Thiếu mã công nhân.");
                if (!TryReadImportPeriod(row, out _, out _)) row.Errors.Add("Ngày/giờ không hợp lệ hoặc kết thúc không sau bắt đầu.");
                if (string.IsNullOrWhiteSpace(row.LeaveReason)) row.Errors.Add("Thiếu lý do nghỉ phép.");
                result.Rows.Add(row);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception) when (exception is ArgumentException or InvalidDataException or System.Xml.XmlException or InvalidOperationException)
        {
            return (IdentityError(400, "InvalidExcelContent", "Không đọc được Excel. Kiểm tra file .xlsx không mã hóa và đủ 8 cột A–H theo template."), null);
        }
        if (result.TotalRows == 0) result.Errors.Add("File Excel không có dòng dữ liệu nghỉ phép nào.");
        var groupId = await _LookupItemRepository.GetLeaveTypeGroupIdAsync(cancellationToken);
        if (!groupId.HasValue)
            return (IdentityError(500, "LeaveTypeLookupUnavailable", "Chưa cấu hình danh mục loại phép."), null);
        var leaveTypes = await _LookupItemRepository.GetActiveLeaveTypesAsync(groupId.Value, cancellationToken);
        var leaveTypeCodes = leaveTypes.Where(item => !string.IsNullOrWhiteSpace(item.Code))
            .GroupBy(item => item.Code!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Code!.Trim(), StringComparer.OrdinalIgnoreCase);
        var employeeCodes = result.Rows.Select(row => row.EmployeeCode).Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var employees = await _MembershipRepository.GetActiveWorkersByCodesAsync(companyId, employeeCodes, cancellationToken);
        var employeesByCode = employees.GroupBy(employee => employee.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);
        foreach (var row in result.Rows)
        {
            if (!leaveTypeCodes.TryGetValue(row.LeaveType, out var leaveType)) row.Errors.Add("Thiếu loại phép hoặc loại phép không hợp lệ.");
            else row.LeaveType = leaveType;
            if (string.IsNullOrWhiteSpace(row.EmployeeCode)) continue;
            if (!employeesByCode.TryGetValue(row.EmployeeCode, out var matches) || matches.Count != 1)
            {
                row.Errors.Add($"Mã công nhân '{row.EmployeeCode}' không xác định duy nhất, không còn hoạt động hoặc không thuộc công ty đã chọn.");
                continue;
            }
            var employee = matches[0];
            row.MembershipId = employee.ID;
            row.EmployeeCode = employee.UserName ?? row.EmployeeCode;
            row.EmployeeName = employee.Name ?? string.Empty;
            row.DepartmentId = employee.CategoryHRMPhongBanID;
            row.DepartmentName = employee.CategoryHRMPhongBanName ?? string.Empty;
        }
        foreach (var group in result.Rows.Where(row => row.MembershipId.HasValue).GroupBy(row => row.MembershipId))
        {
            var periods = new List<(AnnualLeaveWorkerExcelRow Row, DateTime Start, DateTime End)>();
            foreach (var row in group)
                if (TryReadImportPeriod(row, out var start, out var end)) periods.Add((row, start, end));
            periods = periods.OrderBy(period => period.Start).ToList();
            DateTime? latestEnd = null;
            foreach (var period in periods)
            {
                if (latestEnd.HasValue && period.Start < latestEnd.Value)
                    period.Row.Errors.Add("Khoảng nghỉ chồng lấn với dòng khác của cùng công nhân.");
                if (!latestEnd.HasValue || period.End > latestEnd.Value) latestEnd = period.End;
            }
        }
        result.IsValid = result.Errors.Count == 0 && result.Rows.All(row => row.Errors.Count == 0);
        return (identity, result);
    }

    private static bool TryReadImportPeriod(AnnualLeaveWorkerExcelRow row, out DateTime start, out DateTime end)
    {
        var validStart = DateTime.TryParseExact($"{row.FromDate} {row.FromTime}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out start);
        var validEnd = DateTime.TryParseExact($"{row.ToDate} {row.ToTime}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out end);
        return validStart && validEnd && end > start;
    }

    private static string ReadImportDate(object? value, string text)
    {
        if (value is DateTime date) return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (value is double serial)
        {
            if (!double.IsFinite(serial) || serial < 0) return string.Empty;
            try { return DateTime.FromOADate(serial).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            catch (ArgumentException) { return string.Empty; }
        }
        string[] formats = { "yyyy-M-d", "yyyy-MM-dd", "yyyy/M/d", "yyyy/MM/dd", "d/M/yyyy", "dd/MM/yyyy", "d.M.yyyy", "dd.MM.yyyy", "d-M-yyyy", "dd-MM-yyyy" };
        return DateTime.TryParseExact((value as string ?? text).Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty;
    }

    private static string ReadImportTime(object? value, string text)
    {
        if (value is DateTime date) value = date.TimeOfDay;
        if (value is double serial)
        {
            if (!double.IsFinite(serial) || serial < 0) return string.Empty;
            var minutes = serial % 1 * 1440;
            var rounded = Math.Round(minutes, MidpointRounding.AwayFromZero);
            if (Math.Abs(minutes - rounded) > 0.001 || rounded >= 1440) return string.Empty;
            value = TimeSpan.FromMinutes(rounded);
        }
        if (value is TimeSpan time)
            return time >= TimeSpan.Zero && time < TimeSpan.FromDays(1) && time.Ticks % TimeSpan.TicksPerMinute == 0
                ? time.ToString(@"hh\:mm", CultureInfo.InvariantCulture) : string.Empty;
        return DateTime.TryParseExact((value as string ?? text).Trim(), new[] { "H:mm", "HH:mm" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed.ToString("HH:mm", CultureInfo.InvariantCulture) : string.Empty;
    }

    public async Task<AnnualLeaveWorkerCreateDraftResult> CopyDraftAsync(long membershipId, int approvalRequestId,
        CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return CreateDraftError(identity.StatusCode, identity.ErrorCode, identity.Message);
        if (approvalRequestId <= 0)
            return CreateDraftError(400, "InvalidApprovalRequestId", "Mã phiếu không hợp lệ.");

        var strategy = _RadContext.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _RadContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var source = await _ApprovalRequestRepository.GetOwnedAnnualLeaveWorkerAsync(
                    approvalRequestId, identity.ContactPersonId, cancellationToken);
                if (source == null)
                    return CreateDraftError(404, "CopySourceNotFound", "Không tìm thấy phiếu hoặc bạn không có quyền sao chép.");
                var sourceRequest = await _AnnualLeaveWorkerRequestRepository.GetByApprovalRequestIdAsync(approvalRequestId, cancellationToken);
                if (sourceRequest == null)
                    return CreateDraftError(404, "CopySourceNotFound", "Không tìm thấy dữ liệu nghỉ phép của phiếu nguồn.");

                var sourceDetails = await _AnnualLeaveWorkerDetailRepository.GetByRequestIdAsync(sourceRequest.Id, cancellationToken);
                var sourceApprovers = await _ApprovalApproverRepository.GetByRequestIdAsync(source.Id, cancellationToken);
                var sourceViewers = await _ApprovalViewerRepository.GetByRequestIdAsync(source.Id, cancellationToken);
                var now = DateTime.Now;
                var dateCode = now.ToString("yyMMdd", CultureInfo.InvariantCulture);
                var requestSequence = await _ApprovalRequestRepository.CountCreatedOnDateAsync(now, cancellationToken) + 1;
                var projectPrefix = $"Project_{dateCode}_";
                var projectCodes = await _ApprovalRequestRepository.GetProjectCodesAsync(projectPrefix, cancellationToken);
                var projectSequence = projectCodes.Select(code => int.TryParse(code[projectPrefix.Length..], out var number) ? number : 0)
                    .DefaultIfEmpty(0).Max() + 1;
                var approval = new RDModels.Entities.ApprovalRequest
                {
                    RequestCode = "TMP_" + Guid.NewGuid().ToString("N"),
                    ProjectCode = $"{projectPrefix}{projectSequence:D3}",
                    Title = source.Title,
                    Content = source.Content,
                    DocumentTitle = "Nghỉ phép công nhân",
                    Department_Id = source.Department_Id,
                    StoragePeriod = 10,
                    TemplateId = 9,
                    RelatedModule = "AnnualLeaveWorker",
                    Status = "Draft",
                    Priority = "Normal",
                    CreatedBy = identity.ContactPersonId,
                    CreatedDate = now
                };
                _ApprovalRequestRepository.Add(approval);
                await _RadContext.SaveChangesAsync(cancellationToken);

                approval.RequestCode = $"{dateCode}_{requestSequence:D3}_{approval.Id}";
                var request = new AnnualLeaveWorkerRequest
                {
                    ApprovalRequestId = approval.Id,
                    CompanyId = sourceRequest.CompanyId,
                    CreatedByDepartmentId = sourceRequest.CreatedByDepartmentId,
                    CreatedByDepartmentName = sourceRequest.CreatedByDepartmentName,
                    CreatedBy = identity.ContactPersonId,
                    CreatedEmployeeCode = identity.EmployeeCode,
                    CreatedDate = now,
                    UpdatedBy = identity.ContactPersonId,
                    UpdatedEmployeeCode = identity.EmployeeCode,
                    UpdatedDate = now
                };
                _AnnualLeaveWorkerRequestRepository.Add(request);
                _AnnualLeaveWorkerDetailRepository.AddRange(sourceDetails.Select(detail => new AnnualLeaveWorkerDetail
                {
                    AnnualLeaveWorkerRequest = request,
                    MembershipId = detail.MembershipId,
                    EmployeeCode = detail.EmployeeCode,
                    EmployeeName = detail.EmployeeName,
                    DepartmentId = detail.DepartmentId,
                    DepartmentName = detail.DepartmentName,
                    FromDate = detail.FromDate,
                    FromTime = detail.FromTime,
                    ToDate = detail.ToDate,
                    ToTime = detail.ToTime,
                    LeaveDays = detail.LeaveDays,
                    LeaveType = detail.LeaveType,
                    LeaveReason = detail.LeaveReason,
                    SortOrder = detail.SortOrder,
                    CreatedDate = now
                }).ToList());

                _ApprovalApproverRepository.AddRange(sourceApprovers.GroupBy(approver => approver.ApproverId)
                    .Select(group => group.First()).Select((approver, index) => new RDModels.Entities.ApprovalApprover
                    {
                        ApprovalRequestId = approval.Id,
                        ApproverId = approver.ApproverId,
                        ApproverDepartmentID = approver.ApproverDepartmentID,
                        ApproverRole = approver.ApproverRole ?? "Approver",
                        Sequence = index + 2,
                        Status = "Pending",
                        AssignedDate = now
                    }).ToList());
                // RAD tạo lại Secretary khi gửi; chỉ sao chép người xem đã được chọn.
                _ApprovalViewerRepository.AddRange(sourceViewers.Where(viewer => viewer.Permission != "Secretary")
                    .GroupBy(viewer => viewer.ViewerId).Select(group => group.First()).Select(viewer => new ApprovalViewer
                    {
                        ApprovalRequestId = approval.Id,
                        ViewerId = viewer.ViewerId,
                        ViewerDepartmentID = viewer.ViewerDepartmentID,
                        Permission = "View",
                        AddedDate = now
                    }).ToList());
                await _RadContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new AnnualLeaveWorkerCreateDraftResult
                {
                    StatusCode = 200,
                    ApprovalRequestId = approval.Id,
                    WorkerRequestId = request.Id,
                    RequestCode = approval.RequestCode,
                    CompanyId = request.CompanyId,
                    CreatedByDepartmentId = request.CreatedByDepartmentId,
                    CreatedByDepartmentName = request.CreatedByDepartmentName,
                    EmployeeCode = identity.EmployeeCode
                };
            }
            finally
            {
                // Nếu transaction được chạy lại, không giữ các entity từ lần trước.
                _RadContext.ChangeTracker.Clear();
            }
        });
    }

    public async Task<AnnualLeaveWorkerCreateDraftResult> CreateDraftAsync(
        long membershipId, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success)
            return CreateDraftError(identity.StatusCode, identity.ErrorCode, identity.Message);

        // Cùng nguồn với RAD: ERP Membership.CategoryHRMPhongBanID → CategoryHRMPhongBan (Active).
        var creator = await _ErpContext.Membership
            .AsNoTracking()
            .Where(o => o.ID == membershipId && o.Active == true)
            .Select(o => new
            {
                o.CategoryHRMPhongBanID,
                o.CategoryHRMPhongBanName,
                o.CompanyID,
                o.Name
            })
            .SingleOrDefaultAsync(cancellationToken);
        if (creator == null)
            return CreateDraftError(401, "InactiveMembership", "Tài khoản không tồn tại hoặc không còn hoạt động.");

        long? departmentId = creator.CategoryHRMPhongBanID;
        string? departmentName = creator.CategoryHRMPhongBanName;
        long? companyId = creator.CompanyID;

        if (departmentId is > 0)
        {
            var department = await _ErpContext.CategoryHRMPhongBan
                .AsNoTracking()
                .Where(o => o.ID == departmentId.Value && o.Active == true)
                .Select(o => new { o.ID, o.Name, o.CompanyID })
                .FirstOrDefaultAsync(cancellationToken);
            if (department != null)
            {
                departmentId = department.ID;
                departmentName = department.Name;
                companyId = department.CompanyID;
            }
        }

        if (companyId is not (> 0))
            return CreateDraftError(403, "InvalidCreatorCompany", "Không xác định được công ty của người lập phiếu.");
        if (departmentId is not (> 0) || string.IsNullOrWhiteSpace(departmentName))
            return CreateDraftError(403, "InvalidCreatorDepartment", "Không xác định được bộ phận của người lập phiếu.");

        var radDepartmentId = await _RadContext.ContactDetail
            .AsNoTracking()
            .Where(detail => detail.ContactPersonId == identity.ContactPersonId)
            .Join(_RadContext.ContactDepartment.AsNoTracking().Where(department => department.IsActive),
                detail => detail.ContactDepartmentId,
                department => department.Id,
                (detail, department) => (int?)department.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var result = await _AnnualLeaveWorkerRequestRepository.CreateDraftAsync(
            identity.ContactPersonId, identity.EmployeeCode, companyId.Value,
            departmentId.Value, departmentName.Trim(), radDepartmentId, creator.Name, cancellationToken);
        result.CreatorName = creator.Name;
        return result;
    }

    public async Task<AnnualLeaveWorkerWorkerLookupResult> GetWorkerLookupsAsync(
        long membershipId, long? companyId, string? search, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success)
            return LookupError(identity.StatusCode, identity.ErrorCode, identity.Message);
        if (companyId.HasValue && companyId.Value <= 0)
            return LookupError(400, "InvalidCompanyId", "Mã công ty không hợp lệ.");

        // Lookup thuộc repository của chính bảng; service chỉ map sang DTO của HRM.
        // RAD AnnualLeaveWorker loads /Company/List?companyId=16.
        var companyEntities = await _CompanyRepository.GetActiveCompaniesAsync(16);
        var companies = companyEntities
            .Select(o => new AnnualLeaveWorkerCompanyOption
            {
                Id = o.ID,
                Code = o.Code ?? string.Empty,
                Name = o.Name ?? string.Empty
            })
            .ToList();

        var workers = new List<AnnualLeaveWorkerWorkerOption>();
        if (companyId is > 0)
        {
            var workerEntities = await _MembershipRepository.GetActiveWorkersAsync(
                companyId.Value, search, 200, cancellationToken);
            workers = workerEntities
                .Select(o => new AnnualLeaveWorkerWorkerOption
                {
                    Id = o.ID,
                    EmployeeCode = o.UserName ?? string.Empty,
                    Name = o.Name ?? string.Empty,
                    DepartmentId = o.CategoryHRMPhongBanID,
                    DepartmentName = o.CategoryHRMPhongBanName ?? string.Empty
                })
                .ToList();
        }

        return new AnnualLeaveWorkerWorkerLookupResult
        {
            StatusCode = 200,
            Companies = companies,
            Workers = workers
        };
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerPrintResult? Data)> GetPrintAsync(
        long membershipId, int approvalRequestId, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return (identity, null);
        if (approvalRequestId <= 0)
            return (IdentityError(400, "InvalidApprovalRequestId", "Mã phiếu không hợp lệ."), null);

        var approval = await _ApprovalRequestRepository.GetOwnedAnnualLeaveWorkerAsync(
            approvalRequestId, identity.ContactPersonId, cancellationToken);
        var request = approval == null ? null : await _AnnualLeaveWorkerRequestRepository.GetByApprovalRequestIdAsync(
            approvalRequestId, cancellationToken);
        if (approval == null || request == null)
            return (IdentityError(404, "PrintNotFound", "Không tìm thấy phiếu hoặc bạn không có quyền in."), null);

        var details = await _AnnualLeaveWorkerDetailRepository.GetByRequestIdAsync(request.Id, cancellationToken);
        var steps = await _ApprovalApproverRepository.GetByRequestIdAsync(approvalRequestId, cancellationToken);
        var personIds = steps.Select(step => step.ApproverId).Append(approval.CreatedBy).Distinct().ToList();
        var people = await _ContactPersonRepository.GetByIdsAsync(personIds, cancellationToken);
        var peopleById = people.ToDictionary(person => person.Id);
        var creator = peopleById.GetValueOrDefault(approval.CreatedBy);
        var departmentIds = steps.Where(step => step.ApproverDepartmentID.HasValue)
            .Select(step => (long)step.ApproverDepartmentID!.Value).Distinct().ToList();
        var departments = await _ContactDepartmentRepository.GetByCondition(department => departmentIds.Contains(department.Id))
            .ToDictionaryAsync(department => department.Id, cancellationToken);
        var company = await _CompanyRepository.GetByIDAsync(request.CompanyId);

        var result = new AnnualLeaveWorkerPrintResult
        {
            ApprovalRequestId = approval.Id,
            RequestCode = approval.RequestCode,
            Title = approval.Title,
            Status = approval.Status,
            CompanyId = request.CompanyId,
            CompanyName = company?.Name,
            StoragePeriod = approval.StoragePeriod,
            CreatedByName = creator?.FullName,
            CreatedByEmployeeCode = request.CreatedEmployeeCode ?? creator?.EmployeeCode,
            CreatedByDepartmentName = request.CreatedByDepartmentName,
            CreatedBySignature = creator?.SignaturePicture?.Replace('\\', '/'),
            CreatedDate = request.CreatedDate,
            Details = details.Select(detail => new AnnualLeaveWorkerPrintDetail(detail.EmployeeCode, detail.EmployeeName,
                detail.DepartmentName, detail.FromDate, detail.FromTime, detail.ToDate, detail.ToTime,
                detail.LeaveDays, detail.LeaveType, detail.LeaveReason)).ToList()
        };

        foreach (var step in steps)
        {
            var person = peopleById.GetValueOrDefault(step.ApproverId);
            var department = step.ApproverDepartmentID.HasValue
                ? departments.GetValueOrDefault(step.ApproverDepartmentID.Value) : null;
            var signature = step.Status == "Approved" && step.ApprovedDate.HasValue
                ? step.SignatureImage ?? person?.SignaturePicture : null;
            result.Approvers.Add(new AnnualLeaveWorkerPrintApprover
            {
                ApproverId = step.ApproverId,
                ApproverName = person?.FullName,
                EmployeeCode = person?.EmployeeCode,
                DepartmentName = department?.NameVn ?? department?.NameEn ?? department?.NameKr,
                Position = person?.PositionVn ?? person?.PositionEn ?? person?.PositionKr,
                Responsibilities = person?.ResponsibilitiesVN,
                ApproverRole = step.ApproverRole,
                Sequence = step.Sequence,
                Status = step.Status,
                ApprovedDate = step.ApprovedDate,
                SignatureImage = signature?.Replace('\\', '/')
            });
        }

        return (identity, result);
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerDraftResult? Data)> GetDraftAsync(
        long membershipId, int approvalRequestId, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return (identity, null);
        if (approvalRequestId <= 0)
            return (IdentityError(400, "InvalidApprovalRequestId", "Mã phiếu không hợp lệ."), null);

        var draft = await _AnnualLeaveWorkerRequestRepository.GetDraftAsync(
            identity.ContactPersonId, approvalRequestId, cancellationToken);
        if (draft == null)
            return (IdentityError(404, "DraftNotFound", "Không tìm thấy bản nháp hoặc bạn không có quyền xem."), null);

        draft.Attachments = await _RadContext.ApprovalAttachments.AsNoTracking()
            .Where(file => file.ApprovalRequestId == approvalRequestId && !file.IsDeleted)
            .OrderBy(file => file.Id).Select(file => new AnnualLeaveWorkerAttachmentInfo
            {
                Id = file.Id, Name = file.OriginalFileName ?? file.FileName, Size = file.FileSize
            }).ToListAsync(cancellationToken);

        var personIds = new HashSet<long> { identity.ContactPersonId };
        foreach (var approver in draft.Approvers) personIds.Add(approver.ApproverId);
        foreach (var viewer in draft.Viewers) personIds.Add(viewer.ViewerId);
        var people = await _RadContext.ContactPerson
            .AsNoTracking()
            .Where(p => personIds.Contains(p.Id))
            .Select(p => new { p.Id, p.FullName, p.EmployeeCode, p.Picture, p.PositionVn, p.PositionEn, p.PositionKr, p.IsActive })
            .ToListAsync(cancellationToken);
        var peopleById = people.ToDictionary(p => p.Id);
        var membershipPictures = await GetActiveMembershipPicturesByEmployeeCodeAsync(
            people.Select(person => person.EmployeeCode), cancellationToken);

        if (peopleById.TryGetValue(identity.ContactPersonId, out var creator))
        {
            draft.CreatedByName = creator.FullName ?? string.Empty;
            draft.CreatedByAvatarUrl = membershipPictures.GetValueOrDefault(creator.EmployeeCode ?? string.Empty) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(draft.CreatedByEmployeeCode))
                draft.CreatedByEmployeeCode = creator.EmployeeCode ?? string.Empty;
        }

        var companies = await _CompanyRepository.GetActiveCompaniesAsync(16);
        draft.CompanyName = companies.FirstOrDefault(company => company.ID == draft.CompanyId)?.Name ?? string.Empty;

        var workerIds = draft.Details.Select(detail => detail.MembershipId).Distinct().ToList();
        var workers = await _ErpContext.Membership.AsNoTracking()
            .Where(worker => workerIds.Contains(worker.ID))
            .Select(worker => new { worker.ID, worker.Active, worker.CompanyID, worker.IsOffice })
            .ToListAsync(cancellationToken);
        var workersById = workers.ToDictionary(worker => worker.ID);
        foreach (var detail in draft.Details)
        {
            detail.Exists = workersById.TryGetValue(detail.MembershipId, out var worker);
            if (worker == null) continue;
            detail.IsActive = worker.Active == true;
            detail.CurrentCompanyId = worker.CompanyID;
            detail.IsWorker = worker.IsOffice != true;
        }

        var departmentIds = draft.Approvers
            .Where(a => a.DepartmentId is > 0)
            .Select(a => a.DepartmentId!.Value)
            .Distinct()
            .ToList();
        var departmentNames = new Dictionary<long, string>();
        if (departmentIds.Count > 0)
        {
            var departments = await _RadContext.ContactDepartment
                .AsNoTracking()
                .Where(o => departmentIds.Contains(o.Id))
                .Select(o => new { o.Id, Name = o.NameVn ?? o.NameEn ?? o.NameKr })
                .ToListAsync(cancellationToken);
            departmentNames = departments.ToDictionary(o => o.Id, o => o.Name ?? string.Empty);
        }

        foreach (var approver in draft.Approvers)
        {
            approver.Exists = peopleById.TryGetValue(approver.ApproverId, out var person);
            if (person != null)
            {
                approver.IsActive = person.IsActive;
                approver.ApproverName = person.FullName ?? string.Empty;
                approver.ApproverPicture = membershipPictures.GetValueOrDefault(person.EmployeeCode ?? string.Empty) ?? string.Empty;
                approver.Position = person.PositionVn ?? person.PositionEn ?? person.PositionKr ?? string.Empty;
                if (string.IsNullOrWhiteSpace(approver.EmployeeCode))
                    approver.EmployeeCode = person.EmployeeCode ?? string.Empty;
            }
            if (approver.DepartmentId is > 0
                && departmentNames.TryGetValue(approver.DepartmentId.Value, out var departmentName))
            {
                approver.DepartmentName = departmentName;
            }
        }

        // RAD khôi phục viewer thành cá nhân, không dựng lại nhóm phòng ban từ danh sách đã lưu.
        var viewerDepartmentIds = draft.Viewers.Where(viewer => !viewer.DepartmentId.HasValue)
            .Select(viewer => viewer.ViewerId).Distinct().ToList();
        var viewerDepartments = await _RadContext.ContactDetail.AsNoTracking()
            .Where(detail => viewerDepartmentIds.Contains(detail.ContactPersonId))
            .OrderBy(detail => detail.ContactDepartmentId)
            .Select(detail => new { detail.ContactPersonId, detail.ContactDepartmentId })
            .ToListAsync(cancellationToken);
        var contactDepartmentIds = draft.Viewers.Where(viewer => viewer.DepartmentId.HasValue)
            .Select(viewer => viewer.DepartmentId!.Value)
            .Concat(viewerDepartments.Select(detail => detail.ContactDepartmentId)).Distinct().ToList();
        var contactDepartments = await _RadContext.ContactDepartment.AsNoTracking()
            .Where(department => contactDepartmentIds.Contains((int)department.Id))
            .Select(department => new { department.Id, department.NameVn, department.NameEn, department.NameKr })
            .ToListAsync(cancellationToken);
        var contactDepartmentsById = contactDepartments.ToDictionary(department => department.Id);
        foreach (var viewer in draft.Viewers)
        {
            viewer.Exists = peopleById.TryGetValue(viewer.ViewerId, out var person);
            if (person != null)
            {
                viewer.IsActive = person.IsActive;
                viewer.ViewerName = person.FullName ?? string.Empty;
                viewer.EmployeeCode = person.EmployeeCode ?? string.Empty;
                viewer.Picture = membershipPictures.GetValueOrDefault(person.EmployeeCode ?? string.Empty) ?? string.Empty;
            }
            var departmentId = viewer.DepartmentId
                ?? viewerDepartments.FirstOrDefault(detail => detail.ContactPersonId == viewer.ViewerId)?.ContactDepartmentId;
            if (departmentId.HasValue && contactDepartmentsById.TryGetValue(departmentId.Value, out var department))
                viewer.DepartmentName = department.NameVn ?? department.NameEn ?? department.NameKr ?? string.Empty;
        }

        return (identity, draft);
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, List<AnnualLeaveWorkerDepartmentTreeNode> Data)> GetDepartmentTreeAsync(
        long membershipId, string? language, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return (identity, new List<AnnualLeaveWorkerDepartmentTreeNode>());

        var departments = await _ContactDepartmentRepository.GetActiveTreeNodesAsync(cancellationToken);
        var userCounts = await _ContactPersonRepository.GetActiveUserCountsByDepartmentAsync(cancellationToken);
        var selectionPeople = await _ContactPersonRepository.GetActiveSelectionPeopleAsync(cancellationToken);
        var membershipPicturesByCode = await GetActiveMembershipPicturesByEmployeeCodeAsync(
            selectionPeople.Select(person => person.EmployeeCode), cancellationToken);
        var personDepartments = await (from detail in _RadContext.ContactDetail.AsNoTracking()
                                       join department in _RadContext.ContactDepartment.AsNoTracking().Where(item => item.IsActive)
                                           on detail.ContactDepartmentId equals (int)department.Id
                                       select new { detail.ContactPersonId, Department = department })
            .ToListAsync(cancellationToken);
        var departmentsByPerson = personDepartments
            .GroupBy(item => item.ContactPersonId)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Department).ToList());
        var nodes = departments.ToDictionary(department => department.Id, department => new AnnualLeaveWorkerDepartmentTreeNode
        {
            Id = department.Id,
            Name = (language ?? string.Empty).ToLowerInvariant() switch
            {
                "en" => department.NameEn,
                "kr" => department.NameKr,
                _ => department.NameVn
            } ?? department.NameVn ?? department.NameEn ?? department.NameKr ?? string.Empty,
            NameVn = department.NameVn ?? string.Empty,
            NameEn = department.NameEn ?? string.Empty,
            NameKr = department.NameKr ?? string.Empty,
            UserCount = userCounts.TryGetValue((int)department.Id, out var userCount) ? userCount : 0
        });
        foreach (var person in selectionPeople)
        {
            if (!departmentsByPerson.TryGetValue((int)person.Id, out var assignedDepartments)) continue;
            foreach (var assignedDepartment in assignedDepartments)
            {
                if (!nodes.TryGetValue(assignedDepartment.Id, out var node)) continue;
                node.People.Add(new AnnualLeaveWorkerDepartmentPerson
                {
                    Id = person.Id,
                    EmployeeCode = person.EmployeeCode ?? string.Empty,
                    FullName = person.FullName ?? string.Empty,
                    DepartmentName = (language ?? string.Empty).ToLowerInvariant() switch
                    {
                        "en" => assignedDepartment.NameEn,
                        "kr" => assignedDepartment.NameKr,
                        _ => assignedDepartment.NameVn
                    } ?? assignedDepartment.NameVn ?? assignedDepartment.NameEn ?? assignedDepartment.NameKr ?? string.Empty,
                    Position = (language ?? string.Empty).ToLowerInvariant() switch
                    {
                        "en" => person.PositionEn,
                        "kr" => person.PositionKr,
                        _ => person.PositionVn
                    } ?? person.PositionVn ?? person.PositionEn ?? person.PositionKr ?? string.Empty,
                    Picture = membershipPicturesByCode.GetValueOrDefault(person.EmployeeCode ?? string.Empty) ?? string.Empty
                });
            }
        }
        var roots = new List<AnnualLeaveWorkerDepartmentTreeNode>();
        foreach (var department in departments)
        {
            var node = nodes[department.Id];
            if (department.ParentId.HasValue && nodes.TryGetValue((long)department.ParentId.Value, out var parent))
                parent.Children.Add(node);
            else
                roots.Add(node);
        }
        AddUserCountsFromChildren(roots);
        return (identity, roots);
    }

    private async Task<Dictionary<string, string>> GetActiveMembershipPicturesByEmployeeCodeAsync(
        IEnumerable<string?> employeeCodes, CancellationToken cancellationToken)
    {
        var codes = employeeCodes
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (codes.Count == 0) return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var memberships = await _ErpContext.Membership
            .AsNoTracking()
            .Where(membership => membership.Active == true && membership.UserName != null
                && codes.Contains(membership.UserName.Trim()))
            .Select(membership => new { membership.UserName, membership.FileName, membership.ID })
            .ToListAsync(cancellationToken);

        return memberships
            .Where(membership => !string.IsNullOrWhiteSpace(membership.UserName))
            .GroupBy(membership => membership.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Where(membership => !string.IsNullOrWhiteSpace(membership.FileName))
                    .OrderByDescending(membership => membership.ID)
                    .Select(membership => membership.FileName!)
                    .FirstOrDefault() ?? string.Empty,
                StringComparer.OrdinalIgnoreCase);
    }

    private static int AddUserCountsFromChildren(IEnumerable<AnnualLeaveWorkerDepartmentTreeNode> nodes)
    {
        var total = 0;
        foreach (var node in nodes)
        {
            node.UserCount += AddUserCountsFromChildren(node.Children);
            total += node.UserCount;
        }
        return total;
    }

    public async Task<AnnualLeaveWorkerIdentityResult> DeleteDraftAsync(
        long membershipId, int approvalRequestId, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return identity;
        if (approvalRequestId <= 0)
            return IdentityError(400, "InvalidApprovalRequestId", "Mã phiếu không hợp lệ.");

        var deleted = await _AnnualLeaveWorkerRequestRepository.DeleteDraftAsync(
            identity.ContactPersonId, approvalRequestId, cancellationToken);
        return deleted
            ? identity
            : IdentityError(404, "DraftNotDeletable", "Phiếu không còn là bản nháp có thể xóa hoặc bạn không có quyền xóa. Vui lòng tải lại phiếu.");
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerRequestListResult? Data)> GetListAsync(
        long membershipId,
        AnnualLeaveWorkerRequestListFilter filter,
        CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success)
            return (identity, null);

        var data = await _AnnualLeaveWorkerRequestRepository.GetListAsync(
            identity.ContactPersonId, filter, cancellationToken);
        return (identity, data);
    }

    // membershipId phải lấy từ claim ID đã xác thực, không lấy từ body/query của client.
    public async Task<AnnualLeaveWorkerIdentityResult> ResolveCurrentUserAsync(
        long membershipId,
        CancellationToken cancellationToken = default)
    {
        if (membershipId <= 0)
            return IdentityError(401, "InvalidMembershipId", "Token không có Membership ID hợp lệ.");

        var membership = await _ErpContext.Membership
            .AsNoTracking()
            .Where(o => o.ID == membershipId && o.Active == true)
            .Select(o => new { o.UserName })
            .SingleOrDefaultAsync(cancellationToken);

        if (membership == null)
            return IdentityError(401, "InactiveMembership", "Tài khoản không tồn tại hoặc không còn hoạt động.");

        var employeeCode = membership.UserName?.Trim();
        if (string.IsNullOrWhiteSpace(employeeCode))
            return IdentityError(403, "MissingEmployeeCode", "Tài khoản chưa có mã nhân viên để đối chiếu RAD.");

        var normalizedCode = employeeCode.ToUpperInvariant();
        // Chỉ cần tối đa hai kết quả để phát hiện mapping không duy nhất.
        var people = await _RadContext.ContactPerson
            .AsNoTracking()
            .Where(o => o.IsActive && o.EmployeeCode != null
                && o.EmployeeCode.Trim().ToUpper() == normalizedCode)
            .Select(o => new { o.Id })
            .OrderBy(o => o.Id)
            .Take(2)
            .ToListAsync(cancellationToken);

        if (people.Count == 0)
            return IdentityError(403, "ContactPersonNotFound", "Không tìm thấy nhân sự RAD đang hoạt động tương ứng với tài khoản.");

        if (people.Count > 1)
            return IdentityError(409, "DuplicateEmployeeCode", "Mã nhân viên khớp nhiều nhân sự RAD đang hoạt động. Vui lòng liên hệ quản trị viên.");

        var contactPersonId = people[0].Id;
        if (contactPersonId <= 0 || contactPersonId > int.MaxValue)
            return IdentityError(403, "InvalidContactPersonId", "ID nhân sự RAD không hợp lệ cho luồng phê duyệt.");

        return new AnnualLeaveWorkerIdentityResult
        {
            StatusCode = 200,
            ContactPersonId = (int)contactPersonId,
            EmployeeCode = employeeCode
        };
    }

    public async Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerRequestExportFile? File)> ExportExcelAsync(
        long membershipId, AnnualLeaveWorkerRequestListFilter filter, CancellationToken cancellationToken = default)
    {
        var identity = await ResolveCurrentUserAsync(membershipId, cancellationToken);
        if (!identity.Success) return (identity, null);
        ArgumentNullException.ThrowIfNull(filter);
        var language = filter.Language?.Trim().ToLowerInvariant();
        if (language is not ("vi" or "en" or "kr"))
            throw new ArgumentException("Language chỉ chấp nhận vi, en hoặc kr.", nameof(filter));

        var headers = language switch
        {
            "en" => new[] { "Request code", "Title", "Creator", "Creator department", "Status", "Created date", "Employee code", "Employee name", "Department", "From date", "From time", "To date", "To time", "Leave days", "Leave type", "Leave reason" },
            "kr" => new[] { "신청번호", "제목", "작성자", "작성 부서", "상태", "작성일", "사번", "성명", "부서", "시작일", "시작 시간", "종료일", "종료 시간", "휴가 일수", "휴가 유형", "휴가 사유" },
            _ => new[] { "Mã phiếu", "Tiêu đề", "Người tạo", "Bộ phận người tạo", "Trạng thái", "Ngày tạo", "Mã nhân viên", "Tên nhân viên", "Bộ phận", "Từ ngày", "Từ giờ", "Đến ngày", "Đến giờ", "Số ngày nghỉ", "Loại phép", "Lý do nghỉ" }
        };
        var exportFilter = new AnnualLeaveWorkerRequestListFilter
        {
            Page = 1, PageSize = 100, FromDate = filter.FromDate, ToDate = filter.ToDate,
            DateFilterMode = filter.DateFilterMode, Search = filter.Search,
            SortBy = filter.SortBy, SortDirection = filter.SortDirection
        };
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("AnnualLeaveWorker");
        for (var column = 0; column < headers.Length; column++) sheet.Cells[1, column + 1].Value = headers[column];
        var header = sheet.Cells[1, 1, 1, headers.Length];
        header.Style.Font.Bold = true;
        header.Style.Font.Color.SetColor(Color.White);
        header.Style.Fill.PatternType = ExcelFillStyle.Solid;
        header.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(41, 128, 185));
        header.Style.WrapText = true;
        var excelRow = 2;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var page = await _AnnualLeaveWorkerRequestRepository.GetListAsync(identity.ContactPersonId, exportFilter, cancellationToken);
            if (page.Items.Count == 0) break;
            var details = await _AnnualLeaveWorkerRequestRepository.GetExportRowsAsync(
                identity.ContactPersonId, page.Items.Select(o => o.WorkerRequestId).ToArray(), cancellationToken);
            var byRequest = details.ToLookup(o => o.WorkerRequestId);
            foreach (var request in page.Items)
            foreach (var detail in byRequest[request.WorkerRequestId])
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (excelRow > 1048576) throw new ArgumentException("Dữ liệu vượt giới hạn dòng Excel. Vui lòng thu hẹp bộ lọc.");
                object?[] values = { request.RequestCode, detail.Title, request.CreatedByName, request.CreatedByDepartment,
                    request.Status, request.CreatedDate.ToString("dd/MM/yyyy HH:mm"), detail.EmployeeCode, detail.EmployeeName,
                    detail.DepartmentName, detail.FromDate?.ToString("dd/MM/yyyy"), detail.FromTime?.ToString(@"hh\:mm"),
                    detail.ToDate?.ToString("dd/MM/yyyy"), detail.ToTime?.ToString(@"hh\:mm"), detail.LeaveDays, detail.LeaveType, detail.LeaveReason };
                for (var column = 0; column < values.Length; column++) sheet.Cells[excelRow, column + 1].Value = values[column];
                sheet.Cells[excelRow, 14].Style.Numberformat.Format = "0.##";
                excelRow++;
            }
            if ((long)exportFilter.Page * exportFilter.PageSize >= page.TotalCount) break;
            exportFilter.Page++;
        }
        sheet.Cells[sheet.Dimension.Address].AutoFitColumns();
        return (identity, new AnnualLeaveWorkerRequestExportFile
        {
            Content = package.GetAsByteArray(), FileName = $"AnnualLeaveWorker_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        });
    }

    private static AnnualLeaveWorkerIdentityResult IdentityError(int statusCode, string errorCode, string message)
    {
        return new AnnualLeaveWorkerIdentityResult
        {
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Message = message
        };
    }

    private static AnnualLeaveWorkerWorkerLookupResult LookupError(int statusCode, string errorCode, string message)
    {
        return new AnnualLeaveWorkerWorkerLookupResult
        {
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Message = message
        };
    }

    private static AnnualLeaveWorkerCreateDraftResult CreateDraftError(int statusCode, string errorCode, string message)
    {
        return new AnnualLeaveWorkerCreateDraftResult
        {
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Message = message
        };
    }
}
