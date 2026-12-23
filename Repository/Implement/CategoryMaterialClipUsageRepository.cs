namespace Repository.Implement
{
    public class CategoryMaterialClipUsageRepository : BaseRepository<CategoryMaterialClipUsage>
    , ICategoryMaterialClipUsageRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialClipUsageRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
