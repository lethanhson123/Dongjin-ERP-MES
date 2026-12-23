namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMDanhGiaHieuSuatController : BaseController<HRMDanhGiaHieuSuat, IHRMDanhGiaHieuSuatService>
    {
        private readonly IHRMDanhGiaHieuSuatService _HRMDanhGiaHieuSuatService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMDanhGiaHieuSuatController(IHRMDanhGiaHieuSuatService HRMDanhGiaHieuSuatService, IWebHostEnvironment WebHostEnvironment) : base(HRMDanhGiaHieuSuatService, WebHostEnvironment)
        {
            _HRMDanhGiaHieuSuatService = HRMDanhGiaHieuSuatService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
