namespace Repository.Implement
{
    public class CategoryMaterialTerminalSQRepository : BaseRepository<CategoryMaterialTerminalSQ>
    , ICategoryMaterialTerminalSQRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTerminalSQRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
