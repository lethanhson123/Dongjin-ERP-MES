namespace Repository.Implement
{
    public class CategoryHRMTrinhDoRepository : BaseRepository<CategoryHRMTrinhDo>
    , ICategoryHRMTrinhDoRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMTrinhDoRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

