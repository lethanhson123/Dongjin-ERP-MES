namespace Repository.Implement
{
    public class CategoryMaterialSEALTypeRepository : BaseRepository<CategoryMaterialSEALType>
    , ICategoryMaterialSEALTypeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialSEALTypeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }