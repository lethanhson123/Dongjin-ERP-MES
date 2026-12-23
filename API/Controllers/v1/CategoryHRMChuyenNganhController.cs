namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMChuyenNganhController : BaseController<CategoryHRMChuyenNganh, ICategoryHRMChuyenNganhService>
    {
    private readonly ICategoryHRMChuyenNganhService _CategoryHRMChuyenNganhService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryHRMChuyenNganhController(ICategoryHRMChuyenNganhService CategoryHRMChuyenNganhService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMChuyenNganhService, WebHostEnvironment)
    {
    _CategoryHRMChuyenNganhService = CategoryHRMChuyenNganhService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

