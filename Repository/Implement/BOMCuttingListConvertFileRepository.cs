namespace Repository.Implement
{
    public class BOMCuttingListConvertFileRepository : BaseRepository<BOMCuttingListConvertFile>
    , IBOMCuttingListConvertFileRepository
    {
        private readonly Context.Context.Context _context;
        public BOMCuttingListConvertFileRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
