namespace Repository.Implement
{
    public class ZaloPhoneRepository : BaseRepository<ZaloPhone>
    , IZaloPhoneRepository
    {
        private readonly Context.Context.Context _context;
        public ZaloPhoneRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

