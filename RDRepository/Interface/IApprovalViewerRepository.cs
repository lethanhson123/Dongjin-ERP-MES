namespace RDRepository.Interface;

public interface IApprovalViewerRepository
{
    Task<List<ApprovalViewer>> GetByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken);
    Task RemoveByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken = default);
    void AddRange(List<ApprovalViewer> viewers);
}
