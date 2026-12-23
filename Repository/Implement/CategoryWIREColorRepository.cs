namespace Repository.Implement
{
    public class CategoryWIREColorRepository : BaseRepository<CategoryWIREColor>
    , ICategoryWIREColorRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryWIREColorRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

