namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMNhaAnFileController : BaseController<HRMNhaAnFile, IHRMNhaAnFileService>
    {
        private readonly IHRMNhaAnFileService _HRMNhaAnFileService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMNhaAnFileController(IHRMNhaAnFileService HRMNhaAnFileService, IWebHostEnvironment WebHostEnvironment) : base(HRMNhaAnFileService, WebHostEnvironment)
        {
            _HRMNhaAnFileService = HRMNhaAnFileService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByUpdateDateToListAsync")]
        public virtual async Task<BaseResult<HRMNhaAnFile>> GetByUpdateDateToListAsync()
        {
            var result = new BaseResult<HRMNhaAnFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhaAnFile>>(Request.Form["BaseParameter"]);
                result = await _HRMNhaAnFileService.GetByUpdateDateToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

