namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMChamCongNhatKyCountController : BaseController<HRMChamCongNhatKyCount, IHRMChamCongNhatKyCountService>
    {
        private readonly IHRMChamCongNhatKyCountService _HRMChamCongNhatKyCountService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMChamCongNhatKyCountController(IHRMChamCongNhatKyCountService HRMChamCongNhatKyCountService, IWebHostEnvironment WebHostEnvironment) : base(HRMChamCongNhatKyCountService, WebHostEnvironment)
        {
            _HRMChamCongNhatKyCountService = HRMChamCongNhatKyCountService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByCompanyID_DateToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKyCount>> GetByCompanyID_DateToListAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKyCount>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKyCount>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyCountService.GetByCompanyID_DateToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}