namespace Repository.Implement
{
    public class CategoryProcedureRepository : BaseRepository<CategoryProcedure>
    , ICategoryProcedureRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryProcedureRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

