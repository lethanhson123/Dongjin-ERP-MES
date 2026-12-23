namespace Repository.Implement
{
    public class CategoryMaterialTAPETapeLengthRepository : BaseRepository<CategoryMaterialTAPETapeLength>
    , ICategoryMaterialTAPETapeLengthRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTAPETapeLengthRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
