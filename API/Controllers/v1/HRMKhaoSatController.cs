namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMKhaoSatController : BaseController<HRMKhaoSat, IHRMKhaoSatService>
    {
        private readonly IHRMKhaoSatService _HRMKhaoSatService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMKhaoSatController(IHRMKhaoSatService HRMKhaoSatService, IWebHostEnvironment WebHostEnvironment) : base(HRMKhaoSatService, WebHostEnvironment)
        {
            _HRMKhaoSatService = HRMKhaoSatService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByIDAsync")]
        public override async Task<BaseResult<HRMKhaoSat>> GetByIDAsync()
        {
            var result = new BaseResult<HRMKhaoSat>();
            try
            {                
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMKhaoSat>>(Request.Form["BaseParameter"]);              
                result = await _HRMKhaoSatService.GetByIDAsync(BaseParameter);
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