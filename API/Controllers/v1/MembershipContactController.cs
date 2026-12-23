namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipContactController : BaseController<MembershipContact, IMembershipContactService>
    {
        private readonly IMembershipContactService _MembershipContactService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipContactController(IMembershipContactService MembershipContactService, IWebHostEnvironment WebHostEnvironment) : base(MembershipContactService, WebHostEnvironment)
        {
            _MembershipContactService = MembershipContactService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
