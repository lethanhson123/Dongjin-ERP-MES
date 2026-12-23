namespace Repository.Implement
{
    public class CategoryMaterialHousingLockTypeRepository : BaseRepository<CategoryMaterialHousingLockType>
    , ICategoryMaterialHousingLockTypeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialHousingLockTypeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }