using Microsoft.AspNetCore.Http;

namespace Service.Implement
{
    public class HRMQuanLyCongViecFileService : BaseService<HRMQuanLyCongViecFile, IHRMQuanLyCongViecFileRepository>
    , IHRMQuanLyCongViecFileService
    {
        private readonly IHRMQuanLyCongViecFileRepository _HRMQuanLyCongViecFileRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMQuanLyCongViecFileService(IHRMQuanLyCongViecFileRepository HRMQuanLyCongViecFileRepository
            , IWebHostEnvironment webHostEnvironment
            ) : base(HRMQuanLyCongViecFileRepository)
        {
            _HRMQuanLyCongViecFileRepository = HRMQuanLyCongViecFileRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
        public override void InitializationSave(HRMQuanLyCongViecFile model)
        {
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
        }        
    }
}
