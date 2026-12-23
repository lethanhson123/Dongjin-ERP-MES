namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipApplicationController : BaseController<MembershipApplication, IMembershipApplicationService>
    {
        private readonly IMembershipApplicationService _MembershipApplicationService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipApplicationController(IMembershipApplicationService MembershipApplicationService, IWebHostEnvironment WebHostEnvironment) : base(MembershipApplicationService, WebHostEnvironment)
        {
            _MembershipApplicationService = MembershipApplicationService;
            _WebHostEnvironment = WebHostEnvironment;
        }        
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<MembershipApplication>> CreateAutoAsync()
        {
            var result = new BaseResult<MembershipApplication>();
            try
            {
                var BaseParameter = new BaseParameter<MembershipApplication>();
                result = await _MembershipApplicationService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}