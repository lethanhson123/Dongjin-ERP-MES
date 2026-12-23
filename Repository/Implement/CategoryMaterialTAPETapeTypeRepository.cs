namespace Repository.Implement
{
    public class CategoryMaterialTAPETapeTypeRepository : BaseRepository<CategoryMaterialTAPETapeType>
    , ICategoryMaterialTAPETapeTypeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTAPETapeTypeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
