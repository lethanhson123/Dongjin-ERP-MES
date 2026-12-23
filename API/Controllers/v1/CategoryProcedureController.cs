namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryProcedureController : BaseController<CategoryProcedure, ICategoryProcedureService>
    {
    private readonly ICategoryProcedureService _CategoryProcedureService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryProcedureController(ICategoryProcedureService CategoryProcedureService, IWebHostEnvironment WebHostEnvironment) : base(CategoryProcedureService, WebHostEnvironment)
    {
    _CategoryProcedureService = CategoryProcedureService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

