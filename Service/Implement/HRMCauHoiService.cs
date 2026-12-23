namespace Service.Implement
{
    public class HRMCauHoiService : BaseService<HRMCauHoi, IHRMCauHoiRepository>
    , IHRMCauHoiService
    {
        private readonly IHRMCauHoiRepository _HRMCauHoiRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMCauHoiService(IHRMCauHoiRepository HRMCauHoiRepository, IWebHostEnvironment webHostEnvironment) : base(HRMCauHoiRepository)
        {
            _HRMCauHoiRepository = HRMCauHoiRepository;
            _WebHostEnvironment = webHostEnvironment;
        }        
    }
}

