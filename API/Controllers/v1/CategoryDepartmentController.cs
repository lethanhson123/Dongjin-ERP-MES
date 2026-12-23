using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryDepartmentController : BaseController<CategoryDepartment, ICategoryDepartmentService>
    {
        private readonly ICategoryDepartmentService _CategoryDepartmentService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryDepartmentController(ICategoryDepartmentService CategoryDepartmentService, IWebHostEnvironment WebHostEnvironment) : base(CategoryDepartmentService, WebHostEnvironment)
        {
            _CategoryDepartmentService = CategoryDepartmentService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<CategoryDepartment>> CreateAutoAsync()
        {
            var result = new BaseResult<CategoryDepartment>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryDepartment>>(Request.Form["BaseParameter"]);
                result = await _CategoryDepartmentService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByMembershipID_ActiveToListAsync")]
        public virtual async Task<BaseResult<CategoryDepartment>> GetByMembershipID_ActiveToListAsync()
        {
            var result = new BaseResult<CategoryDepartment>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryDepartment>>(Request.Form["BaseParameter"]);
                result = await _CategoryDepartmentService.GetByMembershipID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByMembershipID_CompanyID_ActiveToListAsync")]
        public virtual async Task<BaseResult<CategoryDepartment>> GetByMembershipID_CompanyID_ActiveToListAsync()
        {
            var result = new BaseResult<CategoryDepartment>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryDepartment>>(Request.Form["BaseParameter"]);
                result = await _CategoryDepartmentService.GetByMembershipID_CompanyID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByCompanyIDAndActiveToList")]
        public override BaseResult<CategoryDepartment> GetByCompanyIDAndActiveToList()
        {
            var result = new BaseResult<CategoryDepartment>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryDepartment>>(Request.Form["BaseParameter"]);
                result = _CategoryDepartmentService.GetByCompanyIDAndActiveToList(BaseParameter);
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
        [Route("GetByCompanyID_IsNewToListAsync")]
        public virtual async Task<BaseResult<CategoryDepartment>> GetByCompanyID_IsNewToListAsync()
        {
            var result = new BaseResult<CategoryDepartment>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryDepartment>>(Request.Form["BaseParameter"]);
                result = await _CategoryDepartmentService.GetByCompanyID_IsNewToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }        
        [HttpPost]
        [Route("GetByCompanyID_Active_IsOfficeToListAsync")]
        public virtual async Task<BaseResult<CategoryDepartment>> GetByCompanyID_Active_IsOfficeToListAsync()
        {
            var result = new BaseResult<CategoryDepartment>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<CategoryDepartment>>(Request.Form["BaseParameter"]);
                result = await _CategoryDepartmentService.GetByCompanyID_Active_IsOfficeToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

