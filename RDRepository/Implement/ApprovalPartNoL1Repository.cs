namespace RDRepository.Implement
{
    public class ApprovalPartNoL1Repository : BaseRepository<ApprovalPartNoL1>
    , IApprovalPartNoL1Repository
    {
    private readonly RDContext.Context.Context _context;
    public ApprovalPartNoL1Repository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

