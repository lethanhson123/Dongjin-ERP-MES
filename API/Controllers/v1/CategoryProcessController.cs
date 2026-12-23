namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryProcessController : BaseController<CategoryProcess, ICategoryProcessService>
    {
        private readonly ICategoryProcessService _CategoryProcessService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryProcessController(ICategoryProcessService CategoryProcessService, IWebHostEnvironment WebHostEnvironment) : base(CategoryProcessService, WebHostEnvironment)
        {
            _CategoryProcessService = CategoryProcessService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByActiveToListAsync")]
        public override async Task<BaseResult<CategoryProcess>> GetByActiveToListAsync()
        {
            var result = new BaseResult<CategoryProcess>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryProcess>>(Request.Form["BaseParameter"]);
                result = await _CategoryProcessService.GetByActiveToListAsync(BaseParameter);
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