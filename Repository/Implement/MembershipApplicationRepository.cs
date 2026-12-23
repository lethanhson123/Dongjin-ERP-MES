namespace Repository.Implement
{
    public class MembershipApplicationRepository : BaseRepository<MembershipApplication>
    , IMembershipApplicationRepository
    {
    private readonly Context.Context.Context _context;
    public MembershipApplicationRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

