namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class WarehouseInputDetailBarcodeQCErrorController : BaseController<WarehouseInputDetailBarcodeQCError, IWarehouseInputDetailBarcodeQCErrorService>
    {
        private readonly IWarehouseInputDetailBarcodeQCErrorService _WarehouseInputDetailBarcodeQCErrorService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public WarehouseInputDetailBarcodeQCErrorController(IWarehouseInputDetailBarcodeQCErrorService WarehouseInputDetailBarcodeQCErrorService, IWebHostEnvironment WebHostEnvironment) : base(WarehouseInputDetailBarcodeQCErrorService, WebHostEnvironment)
        {
            _WarehouseInputDetailBarcodeQCErrorService = WarehouseInputDetailBarcodeQCErrorService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByWarehouseInputDetailBarcodeIDToListAsync")]
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCError>> GetByWarehouseInputDetailBarcodeIDToListAsync()
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCError>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<WarehouseInputDetailBarcodeQCError>>(Request.Form["BaseParameter"]);
                result = await _WarehouseInputDetailBarcodeQCErrorService.GetByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync")]
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCError>> UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync()
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCError>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<WarehouseInputDetailBarcodeQCError>>(Request.Form["BaseParameter"]);
                result = await _WarehouseInputDetailBarcodeQCErrorService.UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

