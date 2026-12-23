namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMLookupItemController : BaseController<EAMLookupItem, IEAMLookupItemService>
    {
        private readonly IEAMLookupItemService _EAMLookupItemService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public EAMLookupItemController(IEAMLookupItemService EAMLookupItemService, IWebHostEnvironment WebHostEnvironment) : base(EAMLookupItemService, WebHostEnvironment)
        {
            _EAMLookupItemService = EAMLookupItemService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetByCategory")]
        public virtual async Task<BaseResult<EAMLookupItem>> GetByCategory()
        {
            var result = new BaseResult<EAMLookupItem>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMLookupItem>>(Request.Form["BaseParameter"]);
                result = await _EAMLookupItemService.GetByCategoryToListAsync(BaseParameter);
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
