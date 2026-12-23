namespace RDRepository.Interface;

public interface IApprovalRequestRepository
{
    Task<int> UpdateDraftAttachmentTimestampAsync(int approvalRequestId, int creatorId, DateTime updatedAt,
        CancellationToken cancellationToken);
    Task<int> RecallApprovalAsync(RDModels.Entities.ApprovalRequest snapshot, DateTime recalledAt, CancellationToken cancellationToken);
    Task<int> SubmitDraftAsync(int approvalRequestId, int creatorId, DateTime submittedAt, CancellationToken cancellationToken);
    Task<RDModels.Entities.ApprovalRequest?> GetOwnedAnnualLeaveWorkerAsync(int approvalRequestId, int creatorId,
        CancellationToken cancellationToken);
    Task<List<string>> GetProjectCodesAsync(string prefix, CancellationToken cancellationToken);
    Task<int> CountCreatedOnDateAsync(DateTime date, CancellationToken cancellationToken);
    Task<List<RDModels.Entities.ApprovalRequest>> GetApprovedByEmployeeCodeAsync(string employeeCode);
    void Add(RDModels.Entities.ApprovalRequest request);
    Task<RDModels.Entities.ApprovalRequest?> GetEditableDraftAsync(int approvalRequestId, int creatorId,
        CancellationToken cancellationToken = default);
}
