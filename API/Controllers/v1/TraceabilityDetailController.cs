namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class TraceabilityDetailController : BaseController<TraceabilityDetail, ITraceabilityDetailService>
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ITraceabilityDetailService _TraceabilityDetailService;
        public TraceabilityDetailController(ITraceabilityDetailService TraceabilityDetailService
            , IWebHostEnvironment WebHostEnvironment


            ) : base(TraceabilityDetailService, WebHostEnvironment)
        {
            _TraceabilityDetailService = TraceabilityDetailService;
            _WebHostEnvironment = WebHostEnvironment;

        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDAndActiveToListModelTranferAsync")]
        public virtual async Task<BaseResult<TraceabilityDetailModelTranfer>> GetByParentIDAndActiveToListModelTranferAsync()
        {
            var result = new BaseResult<TraceabilityDetailModelTranfer>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<TraceabilityDetailModelTranfer>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityDetailService.GetByParentIDAndActiveToListModelTranferAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}

