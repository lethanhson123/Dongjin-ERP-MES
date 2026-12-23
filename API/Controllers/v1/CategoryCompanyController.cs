namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryCompanyController : BaseController<CategoryCompany, ICategoryCompanyService>
    {
        private readonly ICategoryCompanyService _CategoryCompanyService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryCompanyController(ICategoryCompanyService CategoryCompanyService, IWebHostEnvironment WebHostEnvironment) : base(CategoryCompanyService, WebHostEnvironment)
        {
            _CategoryCompanyService = CategoryCompanyService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("CategoryCompanyGetAllToListAsync")]
        public virtual async Task<BaseResult<CategoryCompany>> CategoryCompanyGetAllToListAsync()
        {
            var result = new BaseResult<CategoryCompany>();
            result.StatusCode = 200;
            result.Message = "Success";
            try
            {
                var BaseParameter = new BaseParameter<CategoryCompany>();
                result = await _CategoryCompanyService.GetAllToListAsync();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
                result.StatusCode = 500;
                result.Message = "Not Success";
            }
            return result;
        }
    }
}