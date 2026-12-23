namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MachineFileController : BaseController<MachineFile, IMachineFileService>
    {
    private readonly IMachineFileService _MachineFileService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    public MachineFileController(IMachineFileService MachineFileService, IWebHostEnvironment WebHostEnvironment) : base(MachineFileService, WebHostEnvironment)
    {
    _MachineFileService = MachineFileService;
    _WebHostEnvironment = WebHostEnvironment;
    }
    }
    }

