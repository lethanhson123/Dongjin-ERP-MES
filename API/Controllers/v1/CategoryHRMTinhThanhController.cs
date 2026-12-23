namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMTinhThanhController : BaseController<CategoryHRMTinhThanh, ICategoryHRMTinhThanhService>
    {
    private readonly ICategoryHRMTinhThanhService _CategoryHRMTinhThanhService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMTinhThanhController(ICategoryHRMTinhThanhService CategoryHRMTinhThanhService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMTinhThanhService, WebHostEnvironment)
    {
    _CategoryHRMTinhThanhService = CategoryHRMTinhThanhService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

