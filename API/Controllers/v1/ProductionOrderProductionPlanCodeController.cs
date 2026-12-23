namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ProductionOrderProductionPlanCodeController : BaseController<ProductionOrderProductionPlanCode, IProductionOrderProductionPlanCodeService>
    {
    private readonly IProductionOrderProductionPlanCodeService _ProductionOrderProductionPlanCodeService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public ProductionOrderProductionPlanCodeController(IProductionOrderProductionPlanCodeService ProductionOrderProductionPlanCodeService, IWebHostEnvironment WebHostEnvironment) : base(ProductionOrderProductionPlanCodeService, WebHostEnvironment)
    {
    _ProductionOrderProductionPlanCodeService = ProductionOrderProductionPlanCodeService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

