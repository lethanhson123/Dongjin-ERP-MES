using Microsoft.AspNetCore.Http;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMQuanLyCongViecFileController : BaseController<HRMQuanLyCongViecFile, IHRMQuanLyCongViecFileService>
    {
        private readonly IHRMQuanLyCongViecFileService _HRMQuanLyCongViecFileService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMQuanLyCongViecFileController(IHRMQuanLyCongViecFileService HRMQuanLyCongViecFileService, IWebHostEnvironment WebHostEnvironment) : base(HRMQuanLyCongViecFileService, WebHostEnvironment)
        {
            _HRMQuanLyCongViecFileService = HRMQuanLyCongViecFileService;
            _WebHostEnvironment = WebHostEnvironment;
        }        
    }
}
