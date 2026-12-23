namespace Repository.Implement
{
    public class BOMCuttingListConvertL1Repository : BaseRepository<BOMCuttingListConvertL1>
    , IBOMCuttingListConvertL1Repository
    {
        private readonly Context.Context.Context _context;
        public BOMCuttingListConvertL1Repository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
