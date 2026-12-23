namespace Repository.Implement
{
    public class HRMNhaAnFileRepository : BaseRepository<HRMNhaAnFile>
    , IHRMNhaAnFileRepository
    {
    private readonly Context.Context.Context _context;
    public HRMNhaAnFileRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

