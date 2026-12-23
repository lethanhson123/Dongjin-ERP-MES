namespace Repository.Implement
{
    public class CategoryMachineRepository : BaseRepository<CategoryMachine>
    , ICategoryMachineRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMachineRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

