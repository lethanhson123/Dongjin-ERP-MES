namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class AnnualLeaveDetailsController : BaseController<AnnualLeaveDetails, IAnnualLeaveDetailsService>
    {
        private readonly IAnnualLeaveDetailsService _AnnualLeaveDetailsService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public AnnualLeaveDetailsController(IAnnualLeaveDetailsService AnnualLeaveDetailsService, IWebHostEnvironment WebHostEnvironment) : base(AnnualLeaveDetailsService, WebHostEnvironment)
        {
            _AnnualLeaveDetailsService = AnnualLeaveDetailsService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByParentIDToListAsync")]
        public virtual async Task<BaseResult<AnnualLeaveDetails>> GetByParentIDToListAsync()
        {
            var result = new BaseResult<AnnualLeaveDetails>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveDetails>>(Request.Form["BaseParameter"]);
                result = await _AnnualLeaveDetailsService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

