namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMNhaAnThucDonController : BaseController<HRMNhaAnThucDon, IHRMNhaAnThucDonService>
    {
        private readonly IHRMNhaAnThucDonService _HRMNhaAnThucDonService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMNhaAnThucDonController(IHRMNhaAnThucDonService HRMNhaAnThucDonService, IWebHostEnvironment WebHostEnvironment) : base(HRMNhaAnThucDonService, WebHostEnvironment)
        {
            _HRMNhaAnThucDonService = HRMNhaAnThucDonService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetOrderByDescendingUpdateDateAsync")]
        public virtual async Task<BaseResult<HRMNhaAnThucDon>> GetByUpdateDaGetOrderByDescendingUpdateDateAsyncteToListAsync()
        {
            var result = new BaseResult<HRMNhaAnThucDon>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhaAnThucDon>>(Request.Form["BaseParameter"]);
                result = await _HRMNhaAnThucDonService.GetOrderByDescendingUpdateDateAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

