namespace Repository.Implement
{
    public class CategoryHRMDanTocRepository : BaseRepository<CategoryHRMDanToc>
    , ICategoryHRMDanTocRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMDanTocRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

