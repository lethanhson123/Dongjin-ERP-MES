namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MachineController : BaseController<Machine, IMachineService>
    {
    private readonly IMachineService _MachineService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public MachineController(IMachineService MachineService, IWebHostEnvironment WebHostEnvironment) : base(MachineService, WebHostEnvironment)
    {
    _MachineService = MachineService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

