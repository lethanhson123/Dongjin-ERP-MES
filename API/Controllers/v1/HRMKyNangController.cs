namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMKyNangController : BaseController<HRMKyNang, IHRMKyNangService>
    {
        private readonly IHRMKyNangService _HRMKyNangService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMKyNangController(IHRMKyNangService HRMKyNangService, IWebHostEnvironment WebHostEnvironment) : base(HRMKyNangService, WebHostEnvironment)
        {
            _HRMKyNangService = HRMKyNangService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByCategoryDepartmentIDToListAsync")]
        public virtual async Task<BaseResult<HRMKyNang>> GetByCategoryDepartmentIDToListAsync()
        {
            var result = new BaseResult<HRMKyNang>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMKyNang>>(Request.Form["BaseParameter"]);
                result = await _HRMKyNangService.GetByCategoryDepartmentIDToListAsync(BaseParameter);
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