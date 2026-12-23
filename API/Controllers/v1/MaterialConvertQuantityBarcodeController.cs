namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MaterialConvertQuantityBarcodeController : BaseController<MaterialConvertQuantityBarcode, IMaterialConvertQuantityBarcodeService>
    {
        private readonly IMaterialConvertQuantityBarcodeService _MaterialConvertQuantityBarcodeService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MaterialConvertQuantityBarcodeController(IMaterialConvertQuantityBarcodeService MaterialConvertQuantityBarcodeService, IWebHostEnvironment WebHostEnvironment) : base(MaterialConvertQuantityBarcodeService, WebHostEnvironment)
        {
            _MaterialConvertQuantityBarcodeService = MaterialConvertQuantityBarcodeService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}

