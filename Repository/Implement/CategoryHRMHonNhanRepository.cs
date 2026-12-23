namespace Repository.Implement
{
    public class CategoryHRMHonNhanRepository : BaseRepository<CategoryHRMHonNhan>
    , ICategoryHRMHonNhanRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMHonNhanRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

