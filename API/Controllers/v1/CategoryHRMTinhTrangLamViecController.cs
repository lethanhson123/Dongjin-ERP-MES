namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMTinhTrangLamViecController : BaseController<CategoryHRMTinhTrangLamViec, ICategoryHRMTinhTrangLamViecService>
    {
    private readonly ICategoryHRMTinhTrangLamViecService _CategoryHRMTinhTrangLamViecService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMTinhTrangLamViecController(ICategoryHRMTinhTrangLamViecService CategoryHRMTinhTrangLamViecService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMTinhTrangLamViecService, WebHostEnvironment)
    {
    _CategoryHRMTinhTrangLamViecService = CategoryHRMTinhTrangLamViecService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

