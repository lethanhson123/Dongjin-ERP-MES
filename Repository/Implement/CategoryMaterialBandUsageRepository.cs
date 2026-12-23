namespace Repository.Implement
{
    public class CategoryMaterialBandUsageRepository : BaseRepository<CategoryMaterialBandUsage>
    , ICategoryMaterialBandUsageRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialBandUsageRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
