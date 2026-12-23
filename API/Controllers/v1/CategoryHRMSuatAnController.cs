using System.Threading.Tasks;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMSuatAnController : BaseController<CategoryHRMSuatAn, ICategoryHRMSuatAnService>
    {
        private readonly ICategoryHRMSuatAnService _CategoryHRMSuatAnService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryHRMSuatAnController(ICategoryHRMSuatAnService CategoryHRMSuatAnService, IWebHostEnvironment WebHostEnvironment) : base(CategoryHRMSuatAnService, WebHostEnvironment)
        {
            _CategoryHRMSuatAnService = CategoryHRMSuatAnService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByActiveToListAsync")]
        public override async Task<BaseResult<CategoryHRMSuatAn>> GetByActiveToListAsync()
        {
            var result = new BaseResult<CategoryHRMSuatAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryHRMSuatAn>>(Request.Form["BaseParameter"]);
                result = await _CategoryHRMSuatAnService.GetByActiveToListAsync(BaseParameter);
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

