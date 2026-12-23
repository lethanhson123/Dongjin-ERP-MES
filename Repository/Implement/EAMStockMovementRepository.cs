namespace Repository.Implement
{
    public class EAMStockMovementRepository : BaseRepository<EAMStockMovement>, IEAMStockMovementRepository
    {
        private readonly Context.Context.Context _context;
        public EAMStockMovementRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
