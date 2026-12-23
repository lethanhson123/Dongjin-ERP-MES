namespace Repository.Implement
{
    public class TraceabilityDetailRepository : BaseRepository<TraceabilityDetail>
    , ITraceabilityDetailRepository
    {
    private readonly Context.Context.Context _context;
    public TraceabilityDetailRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

