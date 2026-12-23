namespace Repository.Implement
{
    public class CategoryMaterialColorRepository : BaseRepository<CategoryMaterialColor>
    , ICategoryMaterialColorRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialColorRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
