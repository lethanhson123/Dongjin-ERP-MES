namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMQuanHuyenController : BaseController<CategoryHRMQuanHuyen, ICategoryHRMQuanHuyenService>
    {
    private readonly ICategoryHRMQuanHuyenService _CategoryHRMQuanHuyenService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMQuanHuyenController(ICategoryHRMQuanHuyenService CategoryHRMQuanHuyenService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMQuanHuyenService, WebHostEnvironment)
    {
    _CategoryHRMQuanHuyenService = CategoryHRMQuanHuyenService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

