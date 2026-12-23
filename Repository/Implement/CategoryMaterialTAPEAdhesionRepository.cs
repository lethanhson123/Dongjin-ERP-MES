namespace Repository.Implement
{
    public class CategoryMaterialTAPEAdhesionRepository : BaseRepository<CategoryMaterialTAPEAdhesion>
    , ICategoryMaterialTAPEAdhesionRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTAPEAdhesionRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
