namespace Repository.Implement
{
    public class CategoryHRMQuocGiaRepository : BaseRepository<CategoryHRMQuocGia>
    , ICategoryHRMQuocGiaRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMQuocGiaRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

