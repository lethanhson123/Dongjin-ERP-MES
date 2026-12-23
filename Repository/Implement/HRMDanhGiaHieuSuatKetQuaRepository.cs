namespace Repository.Implement
{
    public class HRMDanhGiaHieuSuatKetQuaRepository : BaseRepository<HRMDanhGiaHieuSuatKetQua>
    , IHRMDanhGiaHieuSuatKetQuaRepository
    {
        private readonly Context.Context.Context _context;
        public HRMDanhGiaHieuSuatKetQuaRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
