namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMXaPhuongController : BaseController<CategoryHRMXaPhuong, ICategoryHRMXaPhuongService>
    {
    private readonly ICategoryHRMXaPhuongService _CategoryHRMXaPhuongService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMXaPhuongController(ICategoryHRMXaPhuongService CategoryHRMXaPhuongService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMXaPhuongService, WebHostEnvironment)
    {
    _CategoryHRMXaPhuongService = CategoryHRMXaPhuongService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

