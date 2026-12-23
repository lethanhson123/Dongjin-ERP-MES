namespace Service.Implement
{
    public class HRMDanhGiaHieuSuatKetQuaService : BaseService<HRMDanhGiaHieuSuatKetQua, IHRMDanhGiaHieuSuatKetQuaRepository>
    , IHRMDanhGiaHieuSuatKetQuaService
    {
        private readonly IHRMDanhGiaHieuSuatKetQuaRepository _HRMDanhGiaHieuSuatKetQuaRepository;
        public HRMDanhGiaHieuSuatKetQuaService(IHRMDanhGiaHieuSuatKetQuaRepository HRMDanhGiaHieuSuatKetQuaRepository) : base(HRMDanhGiaHieuSuatKetQuaRepository)
        {
            _HRMDanhGiaHieuSuatKetQuaRepository = HRMDanhGiaHieuSuatKetQuaRepository;
        }
        public override void InitializationSave(HRMDanhGiaHieuSuatKetQua model)
        {
           
        }
       
    }
}