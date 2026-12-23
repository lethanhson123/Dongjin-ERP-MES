namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class WarehouseRequestDetailController : BaseController<WarehouseRequestDetail, IWarehouseRequestDetailService>
    {
        private readonly IWarehouseRequestDetailService _WarehouseRequestDetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public WarehouseRequestDetailController(IWarehouseRequestDetailService WarehouseRequestDetailService, IWebHostEnvironment WebHostEnvironment) : base(WarehouseRequestDetailService, WebHostEnvironment)
        {
            _WarehouseRequestDetailService = WarehouseRequestDetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("SyncWIPByParentID_Begin_EndToListAsync")]
        public virtual async Task<BaseResult<WarehouseRequestDetail>> SyncWIPByParentID_Begin_EndToListAsync()
        {
            var result = new BaseResult<WarehouseRequestDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<WarehouseRequestDetail>>(Request.Form["BaseParameter"]);
                result = await _WarehouseRequestDetailService.SyncWIPByParentID_Begin_EndToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncWIPByParentIDListAsync")]
        public virtual async Task<BaseResult<WarehouseRequestDetail>> SyncWIPByParentIDListAsync()
        {
            var result = new BaseResult<WarehouseRequestDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<WarehouseRequestDetail>>(Request.Form["BaseParameter"]);
                result = await _WarehouseRequestDetailService.SyncWIPByParentIDListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

