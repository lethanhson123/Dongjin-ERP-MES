namespace Repository.Implement
{
    public class CategoryQCErrorRepository : BaseRepository<CategoryQCError>
    , ICategoryQCErrorRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryQCErrorRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

