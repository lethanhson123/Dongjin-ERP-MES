namespace Repository.Implement
{
    public class CategoryProcessRepository : BaseRepository<CategoryProcess>
    , ICategoryProcessRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryProcessRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

