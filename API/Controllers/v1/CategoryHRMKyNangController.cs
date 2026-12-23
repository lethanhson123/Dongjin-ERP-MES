namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMKyNangController : BaseController<CategoryHRMKyNang, ICategoryHRMKyNangService>
    {
    private readonly ICategoryHRMKyNangService _CategoryHRMKyNangService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMKyNangController(ICategoryHRMKyNangService CategoryHRMKyNangService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMKyNangService, WebHostEnvironment)
    {
    _CategoryHRMKyNangService = CategoryHRMKyNangService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

