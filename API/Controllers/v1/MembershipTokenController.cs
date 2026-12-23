namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipTokenController : BaseController<MembershipToken, IMembershipTokenService>
    {
        private readonly IMembershipTokenService _MembershipTokenService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipTokenController(IMembershipTokenService MembershipTokenService, IWebHostEnvironment WebHostEnvironment) : base(MembershipTokenService, WebHostEnvironment)
        {
            _MembershipTokenService = MembershipTokenService;
            _WebHostEnvironment = WebHostEnvironment;
        }        
        [AllowAnonymous]
        [HttpPost]
        [Route("AuthenticationByTokenAsync")]
        public virtual async Task<BaseResult<MembershipToken>> AuthenticationByTokenAsync()
        {
            var result = new BaseResult<MembershipToken>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipToken>>(Request.Form["BaseParameter"]);
                result = await _MembershipTokenService.AuthenticationByTokenAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

