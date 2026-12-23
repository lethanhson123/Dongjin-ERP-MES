namespace Repository.Implement
{
    public class HRMThongKeKPIFileRepository : BaseRepository<HRMThongKeKPIFile>
    , IHRMThongKeKPIFileRepository
    {
        private readonly Context.Context.Context _context;
        public HRMThongKeKPIFileRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
