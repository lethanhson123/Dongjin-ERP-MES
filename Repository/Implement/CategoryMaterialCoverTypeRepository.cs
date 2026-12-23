namespace Repository.Implement
{
    public class CategoryMaterialCoverTypeRepository : BaseRepository<CategoryMaterialCoverType>
    , ICategoryMaterialCoverTypeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialCoverTypeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
