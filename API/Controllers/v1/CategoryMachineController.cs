namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryMachineController : BaseController<CategoryMachine, ICategoryMachineService>
    {
    private readonly ICategoryMachineService _CategoryMachineService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public CategoryMachineController(ICategoryMachineService CategoryMachineService, IWebHostEnvironment WebHostEnvironment) : base(CategoryMachineService, WebHostEnvironment)
    {
    _CategoryMachineService = CategoryMachineService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

