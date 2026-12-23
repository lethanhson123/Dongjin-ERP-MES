namespace Repository.Implement
{
    public class CategoryMaterialPADTypeRepository : BaseRepository<CategoryMaterialPADType>
    , ICategoryMaterialPADTypeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialPADTypeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }