namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMSoDoToChucController : BaseController<HRMSoDoToChuc, IHRMSoDoToChucService>
    {
        private readonly IHRMSoDoToChucService _HRMSoDoToChucService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMSoDoToChucController(IHRMSoDoToChucService HRMSoDoToChucService, IWebHostEnvironment WebHostEnvironment) : base(HRMSoDoToChucService, WebHostEnvironment)
        {
            _HRMSoDoToChucService = HRMSoDoToChucService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetByCompanyIDAndActiveToListAsync20261214")]
        public async Task<BaseResult<HRMSoDoToChuc>> GetByCompanyIDAndActiveToListAsync20261214()
        {
            var result = new BaseResult<HRMSoDoToChuc>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMSoDoToChuc>>(Request.Form["BaseParameter"]);
                result = await _HRMSoDoToChucService.GetByCompanyIDAndActiveToListAsync20261214(BaseParameter);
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
