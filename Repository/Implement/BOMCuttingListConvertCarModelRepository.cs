namespace Repository.Implement
{
    public class BOMCuttingListConvertCarModelRepository : BaseRepository<BOMCuttingListConvertCarModel>
    , IBOMCuttingListConvertCarModelRepository
    {
        private readonly Context.Context.Context _context;
        public BOMCuttingListConvertCarModelRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
