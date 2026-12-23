namespace RDRepository.Implement
{
    public class PartNoListRepository : BaseRepository<PartNoList>
    , IPartNoListRepository
    {
    private readonly RDContext.Context.Context _context;
    public PartNoListRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

