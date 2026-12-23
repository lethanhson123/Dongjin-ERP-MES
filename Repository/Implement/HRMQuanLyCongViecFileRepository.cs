namespace Repository.Implement
{
    public class HRMQuanLyCongViecFileRepository : BaseRepository<HRMQuanLyCongViecFile>
    , IHRMQuanLyCongViecFileRepository
    {
        private readonly Context.Context.Context _context;
        public HRMQuanLyCongViecFileRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
