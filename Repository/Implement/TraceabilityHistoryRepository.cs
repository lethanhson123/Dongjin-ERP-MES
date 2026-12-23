namespace Repository.Implement
{
    public class TraceabilityHistoryRepository : BaseRepository<TraceabilityHistory>
    , ITraceabilityHistoryRepository
    {
    private readonly Context.Context.Context _context;
    public TraceabilityHistoryRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

