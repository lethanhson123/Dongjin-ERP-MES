namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMNhanSuKeHoachCaLamViecDetailController : BaseController<HRMNhanSuKeHoachCaLamViecDetail, IHRMNhanSuKeHoachCaLamViecDetailService>
    {
        private readonly IHRMNhanSuKeHoachCaLamViecDetailService _HRMNhanSuKeHoachCaLamViecDetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMNhanSuKeHoachCaLamViecDetailController(IHRMNhanSuKeHoachCaLamViecDetailService HRMNhanSuKeHoachCaLamViecDetailService, IWebHostEnvironment WebHostEnvironment) : base(HRMNhanSuKeHoachCaLamViecDetailService, WebHostEnvironment)
        {
            _HRMNhanSuKeHoachCaLamViecDetailService = HRMNhanSuKeHoachCaLamViecDetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("SaveListAsync")]
        public override async Task<BaseResult<HRMNhanSuKeHoachCaLamViecDetail>> SaveListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViecDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViecDetail>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecDetailService.SaveListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

