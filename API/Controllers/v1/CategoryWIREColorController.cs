namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryWIREColorController : BaseController<CategoryWIREColor, ICategoryWIREColorService>
    {
    private readonly ICategoryWIREColorService _CategoryWIREColorService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryWIREColorController(ICategoryWIREColorService CategoryWIREColorService, IWebHostEnvironment WebHostEnvironment) : base(CategoryWIREColorService, WebHostEnvironment)
    {
    _CategoryWIREColorService = CategoryWIREColorService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

