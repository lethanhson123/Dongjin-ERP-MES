namespace Repository.Implement
{
    public class MachineRepository : BaseRepository<Machine>
    , IMachineRepository
    {
    private readonly Context.Context.Context _context;
    public MachineRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

