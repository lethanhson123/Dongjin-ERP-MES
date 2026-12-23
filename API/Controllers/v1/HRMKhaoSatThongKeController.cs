namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMKhaoSatThongKeController : BaseController<HRMKhaoSatThongKe, IHRMKhaoSatThongKeService>
    {
        private readonly IHRMKhaoSatThongKeService _HRMKhaoSatThongKeService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMKhaoSatThongKeController(IHRMKhaoSatThongKeService HRMKhaoSatThongKeService, IWebHostEnvironment WebHostEnvironment) : base(HRMKhaoSatThongKeService, WebHostEnvironment)
        {
            _HRMKhaoSatThongKeService = HRMKhaoSatThongKeService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}