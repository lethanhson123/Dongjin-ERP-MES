namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipFileController : BaseController<MembershipFile, IMembershipFileService>
    {
        private readonly IMembershipFileService _MembershipFileService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipFileController(IMembershipFileService MembershipFileService, IWebHostEnvironment WebHostEnvironment) : base(MembershipFileService, WebHostEnvironment)
        {
            _MembershipFileService = MembershipFileService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}

