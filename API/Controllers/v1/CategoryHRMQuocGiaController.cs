namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMQuocGiaController : BaseController<CategoryHRMQuocGia, ICategoryHRMQuocGiaService>
    {
    private readonly ICategoryHRMQuocGiaService _CategoryHRMQuocGiaService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMQuocGiaController(ICategoryHRMQuocGiaService CategoryHRMQuocGiaService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMQuocGiaService, WebHostEnvironment)
    {
    _CategoryHRMQuocGiaService = CategoryHRMQuocGiaService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

