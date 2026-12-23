namespace Repository.Implement
{
    public class CategoryHRMChucDanhRepository : BaseRepository<CategoryHRMChucDanh>
    , ICategoryHRMChucDanhRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMChucDanhRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

