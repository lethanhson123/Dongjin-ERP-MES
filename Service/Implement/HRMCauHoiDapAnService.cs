namespace Service.Implement
{
    public class HRMCauHoiDapAnService : BaseService<HRMCauHoiDapAn, IHRMCauHoiDapAnRepository>
    , IHRMCauHoiDapAnService
    {
        private readonly IHRMCauHoiDapAnRepository _HRMCauHoiDapAnRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMCauHoiDapAnService(IHRMCauHoiDapAnRepository HRMCauHoiDapAnRepository, IWebHostEnvironment webHostEnvironment) : base(HRMCauHoiDapAnRepository)
        {
            _HRMCauHoiDapAnRepository = HRMCauHoiDapAnRepository;
            _WebHostEnvironment = webHostEnvironment;
        }        
    }
}

