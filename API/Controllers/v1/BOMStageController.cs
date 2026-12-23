namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMStageController : BaseController<BOMStage, IBOMStageService>
    {
        private readonly IBOMStageService _BOMStageService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMStageController(IBOMStageService BOMStageService, IWebHostEnvironment WebHostEnvironment) : base(BOMStageService, WebHostEnvironment)
        {
            _BOMStageService = BOMStageService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDAndEmptyToListAsync")]
        public override async Task<BaseResult<BOMStage>> GetByParentIDAndEmptyToListAsync()
        {
            var result = new BaseResult<BOMStage>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMStage>>(Request.Form["BaseParameter"]);
                result = await _BOMStageService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

