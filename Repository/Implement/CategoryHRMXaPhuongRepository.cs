namespace Repository.Implement
{
    public class CategoryHRMXaPhuongRepository : BaseRepository<CategoryHRMXaPhuong>
    , ICategoryHRMXaPhuongRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMXaPhuongRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

