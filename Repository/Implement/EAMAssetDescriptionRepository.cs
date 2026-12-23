namespace Repository.Implement
{
    public class EAMAssetDescriptionRepository : BaseRepository<EAMAssetDescription>, IEAMAssetDescriptionRepository
    {
        private readonly Context.Context.Context _context;
        public EAMAssetDescriptionRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
