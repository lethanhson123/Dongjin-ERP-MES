namespace Repository.Implement
{
    public class BOMCuttingListConvertDirectionRepository : BaseRepository<BOMCuttingListConvertDirection>
    , IBOMCuttingListConvertDirectionRepository
    {
        private readonly Context.Context.Context _context;
        public BOMCuttingListConvertDirectionRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
