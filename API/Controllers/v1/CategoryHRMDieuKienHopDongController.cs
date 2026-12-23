namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMDieuKienHopDongController : BaseController<CategoryHRMDieuKienHopDong, ICategoryHRMDieuKienHopDongService>
    {
        public CategoryHRMDieuKienHopDongController(ICategoryHRMDieuKienHopDongService service, IWebHostEnvironment webHostEnvironment)
            : base(service, webHostEnvironment)
        {
        }
    }
}
