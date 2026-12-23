namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryWIRESQController : BaseController<CategoryWIRESQ, ICategoryWIRESQService>
    {
    private readonly ICategoryWIRESQService _CategoryWIRESQService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryWIRESQController(ICategoryWIRESQService CategoryWIRESQService, IWebHostEnvironment WebHostEnvironment) : base(CategoryWIRESQService, WebHostEnvironment)
    {
    _CategoryWIRESQService = CategoryWIRESQService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

