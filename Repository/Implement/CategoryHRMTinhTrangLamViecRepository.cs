namespace Repository.Implement
{
    public class CategoryHRMTinhTrangLamViecRepository : BaseRepository<CategoryHRMTinhTrangLamViec>
    , ICategoryHRMTinhTrangLamViecRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMTinhTrangLamViecRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

