namespace Repository.Implement
{
    public class BOMCuttingListConvertWireLengthChangeRepository : BaseRepository<BOMCuttingListConvertWireLengthChange>
    , IBOMCuttingListConvertWireLengthChangeRepository
    {
        private readonly Context.Context.Context _context;
        public BOMCuttingListConvertWireLengthChangeRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
