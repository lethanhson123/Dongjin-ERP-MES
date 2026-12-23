namespace Repository.Implement
{
    public class CategoryHRMKyNangRepository : BaseRepository<CategoryHRMKyNang>
    , ICategoryHRMKyNangRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMKyNangRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

