namespace Repository.Implement
{
    public class EAMAssetBomRepository : BaseRepository<EAMAssetBom>, IEAMAssetBomRepository
    {
        private readonly Context.Context.Context _context;
        public EAMAssetBomRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
