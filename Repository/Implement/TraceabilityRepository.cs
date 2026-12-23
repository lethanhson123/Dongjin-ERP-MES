namespace Repository.Implement
{
    public class TraceabilityRepository : BaseRepository<Traceability>
    , ITraceabilityRepository
    {
        private readonly Context.Context.Context _context;
        public TraceabilityRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

