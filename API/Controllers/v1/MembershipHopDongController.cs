namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipHopDongController : BaseController<MembershipHopDong, IMembershipHopDongService>
    {
        private readonly IMembershipHopDongService _MembershipHopDongService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipHopDongController(IMembershipHopDongService MembershipHopDongService, IWebHostEnvironment WebHostEnvironment) : base(MembershipHopDongService, WebHostEnvironment)
        {
            _MembershipHopDongService = MembershipHopDongService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}

