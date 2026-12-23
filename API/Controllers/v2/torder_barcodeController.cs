namespace API.Controllers.v2
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    public class torder_barcodeController : BaseController<BOM, Itorder_barcodeService>
    {
        private readonly Itorder_barcodeService _torder_barcodeService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public torder_barcodeController(Itorder_barcodeService torder_barcodeService, IWebHostEnvironment WebHostEnvironment) : base(torder_barcodeService, WebHostEnvironment)
        {
            _torder_barcodeService = torder_barcodeService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByParentIDToListAsync")]
        public virtual async Task<BaseResult<torder_barcode>> GetByParentIDToListAsync()
        {
            var result = new BaseResult<torder_barcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<torder_barcode>>(Request.Form["BaseParameter"]);
                result = await _torder_barcodeService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}