namespace Repository.Implement
{
    public class CategoryMaterialSEALSQRepository : BaseRepository<CategoryMaterialSEALSQ>
    , ICategoryMaterialSEALSQRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialSEALSQRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }