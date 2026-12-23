namespace RDRepository.Implement;

public class ApprovalApproverRepository : IApprovalApproverRepository
{
    private readonly RDContext.Context.Context _context;

    public ApprovalApproverRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public async Task ResetRecalledStepsAsync(int approvalRequestId, CancellationToken cancellationToken)
    {
        await _context.ApprovalApprovers.Where(step => step.ApprovalRequestId == approvalRequestId)
            .ExecuteUpdateAsync(update => update.SetProperty(step => step.Status, "Pending")
                .SetProperty(step => step.ApprovedDate, (DateTime?)null)
                .SetProperty(step => step.Comments, (string?)null)
                .SetProperty(step => step.SignatureImage, (string?)null), cancellationToken);
    }

    public async Task SetSubmittedStepsAsync(int approvalRequestId, int firstStepId, DateTime submittedAt,
        CancellationToken cancellationToken)
    {
        await _context.ApprovalApprovers.Where(step => step.ApprovalRequestId == approvalRequestId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(step => step.Status, step => step.Id == firstStepId ? "Pending" : "Waiting")
                .SetProperty(step => step.AssignedDate, submittedAt), cancellationToken);
    }

    public async Task RemoveByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken = default)
    {
        var approvers = await _context.ApprovalApprovers.Where(approver => approver.ApprovalRequestId == approvalRequestId)
            .ToListAsync(cancellationToken);
        _context.ApprovalApprovers.RemoveRange(approvers);
    }

    public Task<List<RDModels.Entities.ApprovalApprover>> GetByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken)
    {
        return _context.ApprovalApprovers.AsNoTracking().Where(approver => approver.ApprovalRequestId == approvalRequestId)
            .OrderBy(approver => approver.Sequence).ThenBy(approver => approver.Id).ToListAsync(cancellationToken);
    }

    public void AddRange(List<RDModels.Entities.ApprovalApprover> approvers)
    {
        _context.ApprovalApprovers.AddRange(approvers);
    }
}
