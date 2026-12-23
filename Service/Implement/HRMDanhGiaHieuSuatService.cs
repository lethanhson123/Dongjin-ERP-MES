namespace Service.Implement
{
    public class HRMDanhGiaHieuSuatService : BaseService<HRMDanhGiaHieuSuat, IHRMDanhGiaHieuSuatRepository>
    , IHRMDanhGiaHieuSuatService
    {
        private readonly IHRMDanhGiaHieuSuatRepository _HRMDanhGiaHieuSuatRepository;
        public HRMDanhGiaHieuSuatService(IHRMDanhGiaHieuSuatRepository HRMDanhGiaHieuSuatRepository) : base(HRMDanhGiaHieuSuatRepository)
        {
            _HRMDanhGiaHieuSuatRepository = HRMDanhGiaHieuSuatRepository;
        }
        public override void InitializationSave(HRMDanhGiaHieuSuat model)
        {
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
        }
    }
}
