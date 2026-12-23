using Microsoft.AspNetCore.Http;

namespace Service.Implement
{
    public class HRMThongKeKPIFileService : BaseService<HRMThongKeKPIFile, IHRMThongKeKPIFileRepository>
    , IHRMThongKeKPIFileService
    {
        private readonly IHRMThongKeKPIFileRepository _HRMThongKeKPIFileRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMThongKeKPIFileService(IHRMThongKeKPIFileRepository HRMThongKeKPIFileRepository
            , IWebHostEnvironment webHostEnvironment
            ) : base(HRMThongKeKPIFileRepository)
        {
            _HRMThongKeKPIFileRepository = HRMThongKeKPIFileRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
        public override void InitializationSave(HRMThongKeKPIFile model)
        {
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
        }
    }
}
