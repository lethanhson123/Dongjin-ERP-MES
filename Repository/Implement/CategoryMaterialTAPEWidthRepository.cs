namespace Repository.Implement
{
    public class CategoryMaterialTAPEWidthRepository : BaseRepository<CategoryMaterialTAPEWidth>
    , ICategoryMaterialTAPEWidthRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTAPEWidthRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
