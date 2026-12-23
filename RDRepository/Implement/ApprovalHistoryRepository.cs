namespace RDRepository.Implement;

public class ApprovalHistoryRepository : IApprovalHistoryRepository
{
    private readonly RDContext.Context.Context _context;

    public ApprovalHistoryRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public void Add(RDModels.Entities.ApprovalHistory history)
    {
        _context.ApprovalHistories.Add(history);
    }
}
