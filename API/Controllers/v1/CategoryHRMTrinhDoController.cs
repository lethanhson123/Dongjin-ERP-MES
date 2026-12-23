namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMTrinhDoController : BaseController<CategoryHRMTrinhDo, ICategoryHRMTrinhDoService>
    {
    private readonly ICategoryHRMTrinhDoService _CategoryHRMTrinhDoService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMTrinhDoController(ICategoryHRMTrinhDoService CategoryHRMTrinhDoService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMTrinhDoService, WebHostEnvironment)
    {
    _CategoryHRMTrinhDoService = CategoryHRMTrinhDoService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

