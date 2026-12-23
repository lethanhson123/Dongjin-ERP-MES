namespace Repository.Implement
{
    public class InventoryFileRepository : BaseRepository<InventoryFile>
    , IInventoryFileRepository
    {
        private readonly Context.Context.Context _context;
        public InventoryFileRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

