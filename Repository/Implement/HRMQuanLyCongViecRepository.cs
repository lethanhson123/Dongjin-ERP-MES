namespace Repository.Implement
{
    public class HRMQuanLyCongViecRepository : BaseRepository<HRMQuanLyCongViec>
    , IHRMQuanLyCongViecRepository
    {
        private readonly Context.Context.Context _context;
        public HRMQuanLyCongViecRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
