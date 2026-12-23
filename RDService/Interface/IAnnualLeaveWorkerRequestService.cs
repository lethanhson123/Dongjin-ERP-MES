namespace RDService.Interface;

public interface IAnnualLeaveWorkerRequestService
{
    Task<AnnualLeaveWorkerSaveResult> RecallApprovalAsync(long membershipId, int approvalRequestId,
        CancellationToken cancellationToken = default);
    Task<AnnualLeaveWorkerSaveResult> SubmitDraftAsync(long membershipId, AnnualLeaveWorkerSaveModel model,
        CancellationToken cancellationToken = default, IReadOnlyList<Microsoft.AspNetCore.Http.IFormFile>? files = null);
    Task<AnnualLeaveWorkerCreateDraftResult> CopyDraftAsync(long membershipId, int approvalRequestId,
        CancellationToken cancellationToken = default);
    Task<AnnualLeaveWorkerSaveResult> SaveDraftAsync(long membershipId, AnnualLeaveWorkerSaveModel model,
        CancellationToken cancellationToken = default, IReadOnlyList<Microsoft.AspNetCore.Http.IFormFile>? files = null);
    Task<(AnnualLeaveWorkerIdentityResult Identity, Stream? Content, string? Name)> DownloadAttachmentAsync(
        long membershipId, int approvalRequestId, int attachmentId, CancellationToken cancellationToken = default);
    Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerExcelValidationResult? Data)> SaveUploadedExcelFileAsync(
        long membershipId, int approvalRequestId, long companyId, Microsoft.AspNetCore.Http.IFormFile file,
        CancellationToken cancellationToken = default);
    Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerExcelValidationResult? Data)> ValidateUploadExcelAsync(
        long membershipId, int approvalRequestId, long companyId, Microsoft.AspNetCore.Http.IFormFile file,
        CancellationToken cancellationToken = default);

    // Chỉ resolve identity từ claim ID; không nhận creatorId từ client.
    Task<AnnualLeaveWorkerCreateDraftResult> CreateDraftAsync(
        long membershipId, CancellationToken cancellationToken = default);

    Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerRequestExportFile? File)> ExportExcelAsync(
        long membershipId, AnnualLeaveWorkerRequestListFilter filter, CancellationToken cancellationToken = default);

    Task<AnnualLeaveWorkerWorkerLookupResult> GetWorkerLookupsAsync(
        long membershipId, long? companyId, string? search, CancellationToken cancellationToken = default);

    Task<(AnnualLeaveWorkerIdentityResult Identity, List<AnnualLeaveWorkerDepartmentTreeNode> Data)> GetDepartmentTreeAsync(
        long membershipId, string? language, CancellationToken cancellationToken = default);

    Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerPrintResult? Data)> GetPrintAsync(
        long membershipId, int approvalRequestId, CancellationToken cancellationToken = default);

    Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerDraftResult? Data)> GetDraftAsync(
        long membershipId, int approvalRequestId, CancellationToken cancellationToken = default);

    Task<AnnualLeaveWorkerIdentityResult> DeleteDraftAsync(
        long membershipId, int approvalRequestId, CancellationToken cancellationToken = default);

    Task<(AnnualLeaveWorkerIdentityResult Identity, AnnualLeaveWorkerRequestListResult? Data)> GetListAsync(
        long membershipId,
        AnnualLeaveWorkerRequestListFilter filter,
        CancellationToken cancellationToken = default);

    Task<AnnualLeaveWorkerIdentityResult> ResolveCurrentUserAsync(
        long membershipId,
        CancellationToken cancellationToken = default);
}
