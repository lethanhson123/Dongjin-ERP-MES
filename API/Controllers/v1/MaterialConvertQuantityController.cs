namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MaterialConvertQuantityController : BaseController<MaterialConvertQuantity, IMaterialConvertQuantityService>
    {
        private readonly IMaterialConvertQuantityService _MaterialConvertQuantityService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MaterialConvertQuantityController(IMaterialConvertQuantityService MaterialConvertQuantityService, IWebHostEnvironment WebHostEnvironment) : base(MaterialConvertQuantityService, WebHostEnvironment)
        {
            _MaterialConvertQuantityService = MaterialConvertQuantityService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByCompanyID_Date_EmptyToListAsync")]
        public virtual async Task<BaseResult<MaterialConvertQuantity>> GetByCompanyID_Date_EmptyToListAsync()
        {
            var result = new BaseResult<MaterialConvertQuantity>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MaterialConvertQuantity>>(Request.Form["BaseParameter"]);
                result = await _MaterialConvertQuantityService.GetByCompanyID_Date_EmptyToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncToWarehouseInputDetailBarcodeByCodeAsync")]
        public virtual async Task<BaseResult<MaterialConvertQuantity>> GetByCompanyID_SyncToWarehouseInputDetailBarcodeByCodeAsyncDate_EmptyToListAsync()
        {
            var result = new BaseResult<MaterialConvertQuantity>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MaterialConvertQuantity>>(Request.Form["BaseParameter"]);
                result = await _MaterialConvertQuantityService.SyncToWarehouseInputDetailBarcodeByCodeAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

