namespace Repository.Implement
{
    public class LogisticsTemRepository : BaseRepository<LogisticsTem>
    , ILogisticsTemRepository
    {
    private readonly Context.Context.Context _context;
    public LogisticsTemRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

