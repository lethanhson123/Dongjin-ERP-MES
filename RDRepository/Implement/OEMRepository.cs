namespace RDRepository.Implement
{
    public class OEMRepository : BaseRepository<OEM>
    , IOEMRepository
    {
    private readonly RDContext.Context.Context _context;
    public OEMRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

