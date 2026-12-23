namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMChamCongBarcodeController : BaseController<HRMChamCongBarcode, IHRMChamCongBarcodeService>
    {
        private readonly IHRMChamCongBarcodeService _HRMChamCongBarcodeService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMChamCongBarcodeController(IHRMChamCongBarcodeService HRMChamCongBarcodeService, IWebHostEnvironment WebHostEnvironment) : base(HRMChamCongBarcodeService, WebHostEnvironment)
        {
            _HRMChamCongBarcodeService = HRMChamCongBarcodeService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCodeAsync")]
        public virtual async Task<BaseResult<HRMChamCongBarcode>> GetCodeAsync()
        {
            var result = new BaseResult<HRMChamCongBarcode>();
            try
            {
                var BaseParameter = new BaseParameter<HRMChamCongBarcode>();
                result = await _HRMChamCongBarcodeService.GetCodeAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetBySearchString_RandomToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongBarcode>> GetBySearchString_RandomToListAsync()
        {
            var result = new BaseResult<HRMChamCongBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongBarcode>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongBarcodeService.GetBySearchString_RandomToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByCategoryDepartmentID_SearchString_RandomToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongBarcode>> GetByCategoryDepartmentID_SearchString_RandomToListAsync()
        {
            var result = new BaseResult<HRMChamCongBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongBarcode>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongBarcodeService.GetByCategoryDepartmentID_SearchString_RandomToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}