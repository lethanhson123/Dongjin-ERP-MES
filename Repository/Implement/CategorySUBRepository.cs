namespace Repository.Implement
{
    public class CategorySUBRepository : BaseRepository<CategorySUB>
    , ICategorySUBRepository
    {
    private readonly Context.Context.Context _context;
    public CategorySUBRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

