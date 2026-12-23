namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ApplicationController : BaseController<Application, IApplicationService>
    {
        private readonly IApplicationService _ApplicationService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ApplicationController(IApplicationService ApplicationService, IWebHostEnvironment WebHostEnvironment) : base(ApplicationService, WebHostEnvironment)
        {
            _ApplicationService = ApplicationService;
            _WebHostEnvironment = WebHostEnvironment;
        }        
        [HttpPost]
        [Route("GetByMembershipID_ActiveToListAsync")]
        public virtual async Task<BaseResult<Application>> GetByMembershipID_ActiveToListAsync()
        {
            var result = new BaseResult<Application>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Application>>(Request.Form["BaseParameter"]);
                result = await _ApplicationService.GetByMembershipID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}