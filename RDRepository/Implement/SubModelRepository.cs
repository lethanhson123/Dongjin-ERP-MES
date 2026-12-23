namespace RDRepository.Implement
{
    public class SubModelRepository : BaseRepository<SubModel>
    , ISubModelRepository
    {
    private readonly RDContext.Context.Context _context;
    public SubModelRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

