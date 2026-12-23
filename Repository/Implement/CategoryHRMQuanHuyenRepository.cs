namespace Repository.Implement
{
    public class CategoryHRMQuanHuyenRepository : BaseRepository<CategoryHRMQuanHuyen>
    , ICategoryHRMQuanHuyenRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMQuanHuyenRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

