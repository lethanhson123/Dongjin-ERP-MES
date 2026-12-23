namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMKhaoSatCauHoiController : BaseController<HRMKhaoSatCauHoi, IHRMKhaoSatCauHoiService>
    {
        private readonly IHRMKhaoSatCauHoiService _HRMKhaoSatCauHoiService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMKhaoSatCauHoiController(IHRMKhaoSatCauHoiService HRMKhaoSatCauHoiService, IWebHostEnvironment WebHostEnvironment) : base(HRMKhaoSatCauHoiService, WebHostEnvironment)
        {
            _HRMKhaoSatCauHoiService = HRMKhaoSatCauHoiService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDAndActiveToListAsync")]
        public override async Task<BaseResult<HRMKhaoSatCauHoi>> GetByParentIDAndActiveToListAsync()
        {
            var result = new BaseResult<HRMKhaoSatCauHoi>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMKhaoSatCauHoi>>(Request.Form["BaseParameter"]);
                result = await _HRMKhaoSatCauHoiService.GetByParentIDAndActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncAsync")]
        public virtual async Task<BaseResult<HRMKhaoSatCauHoi>> SyncAsync()
        {
            var result = new BaseResult<HRMKhaoSatCauHoi>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMKhaoSatCauHoi>>(Request.Form["BaseParameter"]);
                result = await _HRMKhaoSatCauHoiService.SyncAsync(BaseParameter);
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