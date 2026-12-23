namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MachinesController : BaseController<Machines, IMachinesService>
    {
        private readonly IMachinesService _MachinesService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MachinesController(IMachinesService MachinesService, IWebHostEnvironment WebHostEnvironment) : base(MachinesService, WebHostEnvironment)
        {
            _MachinesService = MachinesService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}

