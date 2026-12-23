namespace Repository.Implement
{
    public class CategoryMaterialWaterproofRepository : BaseRepository<CategoryMaterialWaterproof>
    , ICategoryMaterialWaterproofRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialWaterproofRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
