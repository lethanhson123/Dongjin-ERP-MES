namespace Repository.Implement
{
    public class CategoryHRMChuyenNganhRepository : BaseRepository<CategoryHRMChuyenNganh>
    , ICategoryHRMChuyenNganhRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryHRMChuyenNganhRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

