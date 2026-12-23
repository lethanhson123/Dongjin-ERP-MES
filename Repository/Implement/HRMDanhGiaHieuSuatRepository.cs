namespace Repository.Implement
{
    public class HRMDanhGiaHieuSuatRepository : BaseRepository<HRMDanhGiaHieuSuat>
    , IHRMDanhGiaHieuSuatRepository
    {
        private readonly Context.Context.Context _context;
        public HRMDanhGiaHieuSuatRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
