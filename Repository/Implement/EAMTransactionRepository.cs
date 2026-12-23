namespace Repository.Implement
{
    public class EAMTransactionRepository : BaseRepository<EAMTransaction>, IEAMTransactionRepository
    {
        private readonly Context.Context.Context _context;
        public EAMTransactionRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
