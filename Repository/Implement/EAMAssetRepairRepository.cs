namespace Repository.Implement
{
    public class EAMAssetRepairRepository : BaseRepository<EAMAssetRepair>, IEAMAssetRepairRepository
    {
        private readonly Context.Context.Context _context;
        public EAMAssetRepairRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
