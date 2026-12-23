namespace Repository.Implement
{
    public class CategoryMaterialTerminalShapeRepository : BaseRepository<CategoryMaterialTerminalShape>
    , ICategoryMaterialTerminalShapeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTerminalShapeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
