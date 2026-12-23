namespace Repository.Implement
{
    public class CategoryMaterialHoleTypeRepository : BaseRepository<CategoryMaterialHoleType>
    , ICategoryMaterialHoleTypeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialHoleTypeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
