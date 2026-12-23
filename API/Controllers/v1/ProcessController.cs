namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ProcessController : BaseController<Process, IProcessService>
    {
    private readonly IProcessService _ProcessService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public ProcessController(IProcessService ProcessService, IWebHostEnvironment WebHostEnvironment) : base(ProcessService, WebHostEnvironment)
    {
    _ProcessService = ProcessService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

