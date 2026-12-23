namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMGioiTinhController : BaseController<CategoryHRMGioiTinh, ICategoryHRMGioiTinhService>
    {
    private readonly ICategoryHRMGioiTinhService _CategoryHRMGioiTinhService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMGioiTinhController(ICategoryHRMGioiTinhService CategoryHRMGioiTinhService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMGioiTinhService, WebHostEnvironment)
    {
    _CategoryHRMGioiTinhService = CategoryHRMGioiTinhService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

