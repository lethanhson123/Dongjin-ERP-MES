namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMHonNhanController : BaseController<CategoryHRMHonNhan, ICategoryHRMHonNhanService>
    {
    private readonly ICategoryHRMHonNhanService _CategoryHRMHonNhanService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMHonNhanController(ICategoryHRMHonNhanService CategoryHRMHonNhanService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMHonNhanService, WebHostEnvironment)
    {
    _CategoryHRMHonNhanService = CategoryHRMHonNhanService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

