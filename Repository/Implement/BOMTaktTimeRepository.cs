namespace Repository.Implement
{
    public class BOMTaktTimeRepository : BaseRepository<BOMTaktTime>
    , IBOMTaktTimeRepository
    {
    private readonly Context.Context.Context _context;
    public BOMTaktTimeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

