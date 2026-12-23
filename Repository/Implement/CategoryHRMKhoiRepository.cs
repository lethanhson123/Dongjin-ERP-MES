namespace Repository.Implement
{
    public class CategoryHRMKhoiRepository : BaseRepository<CategoryHRMKhoi>
    , ICategoryHRMKhoiRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMKhoiRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

