namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMCauHoiController : BaseController<HRMCauHoi, IHRMCauHoiService>
    {
        private readonly IHRMCauHoiService _HRMCauHoiService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMCauHoiController(IHRMCauHoiService HRMCauHoiService, IWebHostEnvironment WebHostEnvironment) : base(HRMCauHoiService, WebHostEnvironment)
        {
            _HRMCauHoiService = HRMCauHoiService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}