namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMDanhGiaHieuSuatKetQuaController : BaseController<HRMDanhGiaHieuSuatKetQua, IHRMDanhGiaHieuSuatKetQuaService>
    {
        private readonly IHRMDanhGiaHieuSuatKetQuaService _HRMDanhGiaHieuSuatKetQuaService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMDanhGiaHieuSuatKetQuaController(IHRMDanhGiaHieuSuatKetQuaService HRMDanhGiaHieuSuatKetQuaService, IWebHostEnvironment WebHostEnvironment) : base(HRMDanhGiaHieuSuatKetQuaService, WebHostEnvironment)
        {
            _HRMDanhGiaHieuSuatKetQuaService = HRMDanhGiaHieuSuatKetQuaService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
