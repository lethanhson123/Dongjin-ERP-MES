namespace Repository.Implement
{
    public class CategoryHRMSuatAnRepository : BaseRepository<CategoryHRMSuatAn>
    , ICategoryHRMSuatAnRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMSuatAnRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

