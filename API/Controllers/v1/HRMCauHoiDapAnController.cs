namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMCauHoiDapAnController : BaseController<HRMCauHoiDapAn, IHRMCauHoiDapAnService>
    {
        private readonly IHRMCauHoiDapAnService _HRMCauHoiDapAnService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMCauHoiDapAnController(IHRMCauHoiDapAnService HRMCauHoiDapAnService, IWebHostEnvironment WebHostEnvironment) : base(HRMCauHoiDapAnService, WebHostEnvironment)
        {
            _HRMCauHoiDapAnService = HRMCauHoiDapAnService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAllToListAsync")]
        public override async Task<BaseResult<HRMCauHoiDapAn>> GetAllToListAsync()
        {
            var result = new BaseResult<HRMCauHoiDapAn>();
            try
            {
                result = await _HRMCauHoiDapAnService.GetAllToListAsync();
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