using Microsoft.AspNetCore.Http;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMThongKeKPIFileController : BaseController<HRMThongKeKPIFile, IHRMThongKeKPIFileService>
    {
        private readonly IHRMThongKeKPIFileService _HRMThongKeKPIFileService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMThongKeKPIFileController(IHRMThongKeKPIFileService HRMThongKeKPIFileService, IWebHostEnvironment WebHostEnvironment) : base(HRMThongKeKPIFileService, WebHostEnvironment)
        {
            _HRMThongKeKPIFileService = HRMThongKeKPIFileService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
