namespace Repository.Implement
{
    public class CategoryHRMTaiLieuRepository : BaseRepository<CategoryHRMTaiLieu>
    , ICategoryHRMTaiLieuRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMTaiLieuRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

