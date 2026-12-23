namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMAssetDescriptionController : BaseController<EAMAssetDescription, IEAMAssetDescriptionService>
    {
        private readonly IEAMAssetDescriptionService _EAMAssetDescriptionService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public EAMAssetDescriptionController(IEAMAssetDescriptionService EAMAssetDescriptionService, IWebHostEnvironment WebHostEnvironment) : base(EAMAssetDescriptionService, WebHostEnvironment)
        {
            _EAMAssetDescriptionService = EAMAssetDescriptionService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetByAssetIdToListAsync")]
        public virtual async Task<BaseResult<EAMAssetDescription>> GetByAssetIdToListAsync()
        {
            var result = new BaseResult<EAMAssetDescription>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAssetDescription>>(Request.Form["BaseParameter"]);
                result = await _EAMAssetDescriptionService.GetByAssetIDToListAsync(bp);
                if (result.List == null) result.List = new List<EAMAssetDescription>();
                result.StatusCode = 200;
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
