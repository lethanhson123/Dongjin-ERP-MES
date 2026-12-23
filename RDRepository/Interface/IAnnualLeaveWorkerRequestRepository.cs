namespace RDRepository.Interface;

public interface IAnnualLeaveWorkerRequestRepository
{
    void Add(AnnualLeaveWorkerRequest request);
    Task<AnnualLeaveWorkerRequest?> GetByApprovalRequestIdAsync(int approvalRequestId,
        CancellationToken cancellationToken = default);
    // identity/nghiệp vụ đã được service kiểm tra; repository chỉ ghi phiếu trong 1 transaction.
    Task<AnnualLeaveWorkerCreateDraftResult> CreateDraftAsync(
        int creatorId, string? employeeCode, long companyId, long? createdByDepartmentId,
        string? createdByDepartmentName, int? radDepartmentId, string? creatorName,
        CancellationToken cancellationToken = default);

    // Trả null nếu phiếu không thuộc creator hoặc không còn hợp lệ.
    Task<AnnualLeaveWorkerDraftResult?> GetDraftAsync(
        int creatorId, int approvalRequestId, CancellationToken cancellationToken = default);

    Task<bool> DeleteDraftAsync(int creatorId, int approvalRequestId, CancellationToken cancellationToken = default);

    Task<List<AnnualLeaveWorkerRequestExportRow>> GetExportRowsAsync(
        int creatorId, int[] workerRequestIds, CancellationToken cancellationToken = default);

    Task<AnnualLeaveWorkerRequestListResult> GetListAsync(
        int creatorId,
        AnnualLeaveWorkerRequestListFilter filter,
        CancellationToken cancellationToken = default);
}
