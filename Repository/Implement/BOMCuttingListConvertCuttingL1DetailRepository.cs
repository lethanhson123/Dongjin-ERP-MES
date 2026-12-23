namespace Repository.Implement
{
    public class BOMCuttingListConvertCuttingL1DetailRepository : BaseRepository<BOMCuttingListConvertCuttingL1Detail>
    , IBOMCuttingListConvertCuttingL1DetailRepository
    {
        private readonly Context.Context.Context _context;
        public BOMCuttingListConvertCuttingL1DetailRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
