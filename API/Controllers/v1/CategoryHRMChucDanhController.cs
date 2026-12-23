namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMChucDanhController : BaseController<CategoryHRMChucDanh, ICategoryHRMChucDanhService>
    {
    private readonly ICategoryHRMChucDanhService _CategoryHRMChucDanhService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMChucDanhController(ICategoryHRMChucDanhService CategoryHRMChucDanhService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMChucDanhService, WebHostEnvironment)
    {
    _CategoryHRMChucDanhService = CategoryHRMChucDanhService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

