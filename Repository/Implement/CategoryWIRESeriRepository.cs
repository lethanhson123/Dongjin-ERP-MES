namespace Repository.Implement
{
    public class CategoryWIRESeriRepository : BaseRepository<CategoryWIRESeri>
    , ICategoryWIRESeriRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryWIRESeriRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

