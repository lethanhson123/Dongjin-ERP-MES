namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMTaiLieuController : BaseController<CategoryHRMTaiLieu, ICategoryHRMTaiLieuService>
    {
    private readonly ICategoryHRMTaiLieuService _CategoryHRMTaiLieuService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMTaiLieuController(ICategoryHRMTaiLieuService CategoryHRMTaiLieuService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMTaiLieuService, WebHostEnvironment)
    {
    _CategoryHRMTaiLieuService = CategoryHRMTaiLieuService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

