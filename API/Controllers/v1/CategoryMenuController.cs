namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryMenuController : BaseController<CategoryMenu, ICategoryMenuService>
    {
        private readonly ICategoryMenuService _CategoryMenuService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryMenuController(ICategoryMenuService CategoryMenuService, IWebHostEnvironment WebHostEnvironment) : base(CategoryMenuService, WebHostEnvironment)
        {
            _CategoryMenuService = CategoryMenuService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByMembershipID_ActiveToListAsync")]
        public virtual async Task<BaseResult<CategoryMenu>> GetByMembershipID_ActiveToListAsync()
        {
            var result = new BaseResult<CategoryMenu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryMenu>>(Request.Form["BaseParameter"]);
                result = await _CategoryMenuService.GetByMembershipID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByMembershipID_ApplicationIDToListAsync")]
        public virtual async Task<BaseResult<CategoryMenu>> GetByMembershipID_ApplicationIDToListAsync()
        {
            var result = new BaseResult<CategoryMenu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryMenu>>(Request.Form["BaseParameter"]);
                result = await _CategoryMenuService.GetByMembershipID_ApplicationIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByMembershipID_ApplicationID_ActiveToListAsync")]
        public virtual async Task<BaseResult<CategoryMenu>> GetByMembershipID_ApplicationID_ActiveToListAsync()
        {
            var result = new BaseResult<CategoryMenu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryMenu>>(Request.Form["BaseParameter"]);
                result = await _CategoryMenuService.GetByMembershipID_ApplicationID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByApplicationIDToListAsync")]
        public virtual async Task<BaseResult<CategoryMenu>> GetByApplicationIDToListAsync()
        {
            var result = new BaseResult<CategoryMenu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryMenu>>(Request.Form["BaseParameter"]);
                result = await _CategoryMenuService.GetByApplicationIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByApplicationIDAndEmptyToListAsync")]
        public virtual async Task<BaseResult<CategoryMenu>> GetByApplicationIDAndEmptyToListAsync()
        {
            var result = new BaseResult<CategoryMenu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryMenu>>(Request.Form["BaseParameter"]);
                result = await _CategoryMenuService.GetByApplicationIDAndEmptyToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

