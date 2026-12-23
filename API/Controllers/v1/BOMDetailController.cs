namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMDetailController : BaseController<BOMDetail, IBOMDetailService>
    {
        private readonly IBOMDetailService _BOMDetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMDetailController(IBOMDetailService BOMDetailService, IWebHostEnvironment WebHostEnvironment) : base(BOMDetailService, WebHostEnvironment)
        {
            _BOMDetailService = BOMDetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync")]
        public virtual async Task<BaseResult<BOMDetail>> GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncFinishGoodsListOftrackmtimAsync")]
        public virtual async Task<BaseResult<BOMDetail>> SyncFinishGoodsListOftrackmtimAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.SyncFinishGoodsListOftrackmtimAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ExportByParentIDToExcelAsync")]
        public virtual async Task<BaseResult<BOMDetail>> ExportByParentIDToExcelAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.ExportByParentIDToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("Update2026Async")]
        public virtual async Task<BaseResult<BOMDetail>> Update2026Async()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.Update2026Async(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDAndEmptyToListAsync")]
        public override async Task<BaseResult<BOMDetail>> GetByParentIDAndEmptyToListAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetCompareByCompanyIDToListAsync")]
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByCompanyIDToListAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.GetCompareByCompanyIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetCompareByCompanyIDAndSearchStringToListAsync")]
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByCompanyIDAndSearchStringToListAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.GetCompareByCompanyIDAndSearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetCompareByParentIDToListAsync")]
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByParentIDToListAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.GetCompareByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetCompareByParentIDAndSearchStringToListAsync")]
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByParentIDAndSearchStringToListAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.GetCompareByParentIDAndSearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_SearchStringToListAsync")]
        public virtual async Task<BaseResult<BOMDetail>> GetByCompanyID_SearchStringToListAsync()
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMDetail>>(Request.Form["BaseParameter"]);
                result = await _BOMDetailService.GetByCompanyID_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

