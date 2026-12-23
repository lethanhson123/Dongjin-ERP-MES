namespace Repository.Implement
{
    public class HRMSoDoToChucRepository : BaseRepository<HRMSoDoToChuc>
    , IHRMSoDoToChucRepository
    {
        private readonly Context.Context.Context _context;
        public HRMSoDoToChucRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
