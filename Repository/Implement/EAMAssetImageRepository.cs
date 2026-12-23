namespace Repository.Implement
{
    public class EAMAssetImageRepository : BaseRepository<EAMAssetImage>, IEAMAssetImageRepository
    {
        private readonly Context.Context.Context _context;
        public EAMAssetImageRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}