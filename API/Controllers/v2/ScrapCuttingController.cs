namespace API.Controllers.v2
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    public class ScrapCuttingController : BaseController<BOM, IScrapCuttingService>
    {
        private readonly IScrapCuttingService _ScrapCuttingService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ScrapCuttingController(IScrapCuttingService ScrapCuttingService, IWebHostEnvironment WebHostEnvironment) : base(ScrapCuttingService, WebHostEnvironment)
        {
            _ScrapCuttingService = ScrapCuttingService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByParentIDToListAsync")]
        public virtual async Task<BaseResult<ScrapCutting>> GetByParentIDToListAsync()
        {
            var result = new BaseResult<ScrapCutting>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ScrapCutting>>(Request.Form["BaseParameter"]);
                result = await _ScrapCuttingService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}