namespace Repository.Implement
{
    public class EAMRepairPartRepository : BaseRepository<EAMRepairPart>, IEAMRepairPartRepository
    {
        private readonly Context.Context.Context _context;
        public EAMRepairPartRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
