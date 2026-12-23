namespace Repository.Implement
{
    public class BOMTaktTimeHistoryRepository : BaseRepository<BOMTaktTimeHistory>
    , IBOMTaktTimeHistoryRepository
    {
        private readonly Context.Context.Context _context;
        public BOMTaktTimeHistoryRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

