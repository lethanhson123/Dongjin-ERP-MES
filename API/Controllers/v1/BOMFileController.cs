namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMFileController : BaseController<BOMFile, IBOMFileService>
    {
        private readonly IBOMFileService _BOMFileService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMFileController(IBOMFileService BOMFileService, IWebHostEnvironment WebHostEnvironment) : base(BOMFileService, WebHostEnvironment)
        {
            _BOMFileService = BOMFileService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDAndEmptyToListAsync")]
        public override async Task<BaseResult<BOMFile>> GetByParentIDAndEmptyToListAsync()
        {
            var result = new BaseResult<BOMFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMFile>>(Request.Form["BaseParameter"]);
                result = await _BOMFileService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

