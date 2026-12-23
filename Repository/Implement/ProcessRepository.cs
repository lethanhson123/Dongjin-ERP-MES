namespace Repository.Implement
{
    public class ProcessRepository : BaseRepository<Process>
    , IProcessRepository
    {
    private readonly Context.Context.Context _context;
    public ProcessRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

