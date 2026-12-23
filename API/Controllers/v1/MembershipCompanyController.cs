namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipCompanyController : BaseController<MembershipCompany, IMembershipCompanyService>
    {
        private readonly IMembershipCompanyService _MembershipCompanyService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipCompanyController(IMembershipCompanyService MembershipCompanyService, IWebHostEnvironment WebHostEnvironment) : base(MembershipCompanyService, WebHostEnvironment)
        {
            _MembershipCompanyService = MembershipCompanyService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<MembershipCompany>> CreateAutoAsync()
        {
            var result = new BaseResult<MembershipCompany>();
            try
            {
                var BaseParameter = new BaseParameter<MembershipCompany>();
                result = await _MembershipCompanyService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

