namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class TraceabilityController : BaseController<Traceability, ITraceabilityService>
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ITraceabilityService _TraceabilityService;
        public TraceabilityController(ITraceabilityService TraceabilityService
            , IWebHostEnvironment WebHostEnvironment


            ) : base(TraceabilityService, WebHostEnvironment)
        {
            _TraceabilityService = TraceabilityService;
            _WebHostEnvironment = WebHostEnvironment;

        }

        [HttpPost]
        [Route("GetByCompanyID_Begin_End_SearchStringToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetByCompanyID_Begin_End_SearchStringToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter);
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
        [Route("GetByRandomToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetByRandomToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetByRandomToListAsync(BaseParameter);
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
        [Route("GetBySearchStringAsync")]
        public virtual async Task<BaseResult<Traceability>> GetBySearchStringAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetBySearchStringAsync(BaseParameter);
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
        [Route("GetByCompanyID_Begin_End_SearchString_ActionToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetByCompanyID_Begin_End_SearchString_ActionToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetByCompanyID_Begin_End_SearchString_ActionToListAsync(BaseParameter);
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
        [Route("GetBySearchStringViaBarcodeRawMaterialToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetBySearchStringViaBarcodeRawMaterialToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetBySearchStringViaBarcodeRawMaterialToListAsync(BaseParameter);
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
        [Route("GetByPOIDToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetByPOIDToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetByPOIDToListAsync(BaseParameter);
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
        [Route("GetDashboardByCompanyID_ProductionOrderDetailIDToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetDashboardByCompanyID_ProductionOrderDetailIDToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetDashboardByCompanyID_ProductionOrderDetailIDToListAsync(BaseParameter);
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
        [Route("GetDashboardByCompanyID_Date_ProductionOrderProductionPlanIDToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetDashboardByCompanyID_Date_ProductionOrderProductionPlanIDToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetDashboardByCompanyID_Date_ProductionOrderProductionPlanIDToListAsync(BaseParameter);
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
        [Route("GetDashboardByCompanyID_DateToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetDashboardByCompanyID_DateToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetDashboardByCompanyID_DateToListAsync(BaseParameter);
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
        [Route("GetBySearchString_ActionToListAsync")]
        public virtual async Task<BaseResult<Traceability>> GetBySearchString_ActionToListAsync()
        {
            var result = new BaseResult<Traceability>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Traceability>>(Request.Form["BaseParameter"]);
                result = await _TraceabilityService.GetBySearchString_ActionToListAsync(BaseParameter);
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

