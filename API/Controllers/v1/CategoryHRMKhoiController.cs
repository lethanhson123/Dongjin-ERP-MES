namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMKhoiController : BaseController<CategoryHRMKhoi, ICategoryHRMKhoiService>
    {
    private readonly ICategoryHRMKhoiService _CategoryHRMKhoiService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMKhoiController(ICategoryHRMKhoiService CategoryHRMKhoiService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMKhoiService, WebHostEnvironment)
    {
    _CategoryHRMKhoiService = CategoryHRMKhoiService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

