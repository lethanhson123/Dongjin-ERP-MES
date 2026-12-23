namespace Repository.Implement
{
    public class CategoryWIREShapeRepository : BaseRepository<CategoryWIREShape>
    , ICategoryWIREShapeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryWIREShapeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

