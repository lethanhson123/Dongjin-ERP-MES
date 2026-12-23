namespace Repository.Implement
{
    public class CategoryWIRESQRepository : BaseRepository<CategoryWIRESQ>
    , ICategoryWIRESQRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryWIRESQRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

