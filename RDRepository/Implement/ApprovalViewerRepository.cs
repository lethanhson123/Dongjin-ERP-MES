namespace RDRepository.Implement;

public class ApprovalViewerRepository : IApprovalViewerRepository
{
    private readonly RDContext.Context.Context _context;

    public ApprovalViewerRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public async Task RemoveByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken = default)
    {
        var viewers = await _context.ApprovalViewer.Where(viewer => viewer.ApprovalRequestId == approvalRequestId)
            .ToListAsync(cancellationToken);
        _context.ApprovalViewer.RemoveRange(viewers);
    }

    public void AddRange(List<ApprovalViewer> viewers)
    {
        _context.ApprovalViewer.AddRange(viewers);
    }

    public Task<List<ApprovalViewer>> GetByRequestIdAsync(int approvalRequestId, CancellationToken cancellationToken)
    {
        return _context.ApprovalViewer.AsNoTracking().Where(viewer => viewer.ApprovalRequestId == approvalRequestId)
            .OrderBy(viewer => viewer.Id).ToListAsync(cancellationToken);
    }
}
