namespace Repository.Implement
{
    public class CategoryHRMPhongBanRepository : BaseRepository<CategoryHRMPhongBan>
    , ICategoryHRMPhongBanRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMPhongBanRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

