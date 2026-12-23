namespace Repository.Implement
{
    public class CategoryHRMTinhThanhRepository : BaseRepository<CategoryHRMTinhThanh>
    , ICategoryHRMTinhThanhRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMTinhThanhRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

