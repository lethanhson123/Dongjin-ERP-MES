namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMCaLamViecController : BaseController<CategoryHRMCaLamViec, ICategoryHRMCaLamViecService>
    {
        private readonly ICategoryHRMCaLamViecService _CategoryHRMCaLamViecService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryHRMCaLamViecController(ICategoryHRMCaLamViecService CategoryHRMCaLamViecService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMCaLamViecService, WebHostEnvironment)
        {
            _CategoryHRMCaLamViecService = CategoryHRMCaLamViecService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByActiveToListAsync")]
        public override async Task<BaseResult<CategoryHRMCaLamViec>> GetByActiveToListAsync()
        {
            var result = new BaseResult<CategoryHRMCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryHRMCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _CategoryHRMCaLamViecService.GetByActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("GetByActiveAndOfficeToListAsync")]
        public virtual async Task<BaseResult<CategoryHRMCaLamViec>> GetByActiveAndOfficeToListAsync()
        {
            var result = new BaseResult<CategoryHRMCaLamViec>();
            try
            {
                var baseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryHRMCaLamViec>>(
                    Request.Form["BaseParameter"]);
                if (baseParameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter is required.";
                    return result;
                }

                result = await _CategoryHRMCaLamViecService
                    .GetByActiveAndOfficeToListAsync(baseParameter);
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