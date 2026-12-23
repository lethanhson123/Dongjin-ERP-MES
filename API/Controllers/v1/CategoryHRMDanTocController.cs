namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMDanTocController : BaseController<CategoryHRMDanToc, ICategoryHRMDanTocService>
    {
    private readonly ICategoryHRMDanTocService _CategoryHRMDanTocService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMDanTocController(ICategoryHRMDanTocService CategoryHRMDanTocService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMDanTocService, WebHostEnvironment)
    {
    _CategoryHRMDanTocService = CategoryHRMDanTocService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

