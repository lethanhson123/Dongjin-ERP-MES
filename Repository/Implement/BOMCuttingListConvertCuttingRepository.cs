namespace Repository.Implement
{
    public class BOMCuttingListConvertCuttingRepository : BaseRepository<BOMCuttingListConvertCutting>
    , IBOMCuttingListConvertCuttingRepository
    {
        private readonly Context.Context.Context _context;
        public BOMCuttingListConvertCuttingRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
