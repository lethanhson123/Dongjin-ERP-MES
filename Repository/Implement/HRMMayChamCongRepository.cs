namespace Repository.Implement
{
    public class HRMMayChamCongRepository : BaseRepository<HRMMayChamCong>
    , IHRMMayChamCongRepository
    {
        private readonly Context.Context.Context _context;
        public HRMMayChamCongRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
