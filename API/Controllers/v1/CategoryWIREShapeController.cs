namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryWIREShapeController : BaseController<CategoryWIREShape, ICategoryWIREShapeService>
    {
    private readonly ICategoryWIREShapeService _CategoryWIREShapeService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryWIREShapeController(ICategoryWIREShapeService CategoryWIREShapeService, IWebHostEnvironment WebHostEnvironment) : base(CategoryWIREShapeService, WebHostEnvironment)
    {
    _CategoryWIREShapeService = CategoryWIREShapeService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

