namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryWIRESeriController : BaseController<CategoryWIRESeri, ICategoryWIRESeriService>
    {
    private readonly ICategoryWIRESeriService _CategoryWIRESeriService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryWIRESeriController(ICategoryWIRESeriService CategoryWIRESeriService, IWebHostEnvironment WebHostEnvironment) : base(CategoryWIRESeriService, WebHostEnvironment)
    {
    _CategoryWIRESeriService = CategoryWIRESeriService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

