namespace Repository.Implement
{
    public class MembershipFileRepository : BaseRepository<MembershipFile>
    , IMembershipFileRepository
    {
    private readonly Context.Context.Context _context;
    public MembershipFileRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

