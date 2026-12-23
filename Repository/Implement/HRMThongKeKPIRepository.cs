namespace Repository.Implement
{
    public class HRMThongKeKPIRepository : BaseRepository<HRMThongKeKPI>
    , IHRMThongKeKPIRepository
    {
        private readonly Context.Context.Context _context;
        public HRMThongKeKPIRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
