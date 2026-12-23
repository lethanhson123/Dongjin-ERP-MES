namespace Repository.Implement
{
    public class CategoryHRMGioiTinhRepository : BaseRepository<CategoryHRMGioiTinh>
    , ICategoryHRMGioiTinhRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMGioiTinhRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

