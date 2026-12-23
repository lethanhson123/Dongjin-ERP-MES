namespace RDRepository.Interface;

public interface IApprovalApproverRepository
{
    Task ResetRecalledStepsAsync(int approvalRequestId, CancellationToken cancellationToken);
    Task SetSubmittedStepsAsync(int approvalRequestId, int firstStepId, DateTime submittedAt, CancellationToken cancellationToken);
    Task<List<RDModels.Entities.ApprovalApprover>> GetByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken);
    Task RemoveByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken = default);
    void AddRange(List<RDModels.Entities.ApprovalApprover> approvers);
}
