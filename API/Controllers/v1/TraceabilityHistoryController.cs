namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class TraceabilityHistoryController : BaseController<TraceabilityHistory, ITraceabilityHistoryService>
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ITraceabilityHistoryService _TraceabilityHistoryService;
        public TraceabilityHistoryController(ITraceabilityHistoryService TraceabilityHistoryService
            , IWebHostEnvironment WebHostEnvironment


            ) : base(TraceabilityHistoryService, WebHostEnvironment)
        {
            _TraceabilityHistoryService = TraceabilityHistoryService;
            _WebHostEnvironment = WebHostEnvironment;

        }
        [HttpPost]
        [Route("GetByCompanyID_Begin_End_SearchStringToListAsync")]
        public virtual async Task<BaseResult<TraceabilityHistory>> GetByCompanyID_Begin_End_SearchStringToListAsync()
        {
            var result = new BaseResult<TraceabilityHistory>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<TraceabilityHistory>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityHistoryService.GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetStockByCompanyID_MaterialIDToListAsync")]
        public virtual async Task<BaseResult<TraceabilityHistory>> GetStockByCompanyID_MaterialIDToListAsync()
        {
            var result = new BaseResult<TraceabilityHistory>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<TraceabilityHistory>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityHistoryService.GetStockByCompanyID_MaterialIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("TraceabilityHistoryCreateAutoAsync")]
        public virtual async Task<BaseResult<TraceabilityHistory>> TraceabilityHistoryCreateAutoAsync()
        {
            var result = new BaseResult<TraceabilityHistory>();
            try
            {
                var BaseParameter = new BaseParameter<TraceabilityHistory>();
                result = await _TraceabilityHistoryService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SaveWorkOrderFromERPAsync")]
        public virtual async Task<BaseResult<TraceabilityHistory>> SaveWorkOrderFromERPAsync()
        {
            var result = new BaseResult<TraceabilityHistory>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<TraceabilityHistory>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityHistoryService.SaveWorkOrderFromERPAsync(BaseParameter);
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

