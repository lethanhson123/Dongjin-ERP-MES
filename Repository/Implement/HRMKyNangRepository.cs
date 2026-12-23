namespace Repository.Implement
{
    public class HRMKyNangRepository : BaseRepository<HRMKyNang>
    , IHRMKyNangRepository
    {
        private readonly Context.Context.Context _context;
        public HRMKyNangRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

