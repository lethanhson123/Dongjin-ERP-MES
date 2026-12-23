namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipMenuController : BaseController<MembershipMenu, IMembershipMenuService>
    {
        private readonly IMembershipMenuService _MembershipMenuService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipMenuController(IMembershipMenuService MembershipMenuService, IWebHostEnvironment WebHostEnvironment) : base(MembershipMenuService, WebHostEnvironment)
        {
            _MembershipMenuService = MembershipMenuService;
            _WebHostEnvironment = WebHostEnvironment;
        }        
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<MembershipMenu>> CreateAutoAsync()
        {
            var result = new BaseResult<MembershipMenu>();
            try
            {
                var BaseParameter = new BaseParameter<MembershipMenu>();
                result = await _MembershipMenuService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("CopyBySearchStringAsync")]
        public virtual async Task<BaseResult<MembershipMenu>> CopyBySearchStringAsync()
        {
            var result = new BaseResult<MembershipMenu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenu>>(Request.Form["BaseParameter"]);
                result = await _MembershipMenuService.CopyBySearchStringAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByParentID_ApplicationIDToListAsync")]
        public virtual async Task<BaseResult<MembershipMenu>> GetByParentID_ApplicationIDToListAsync()
        {
            var result = new BaseResult<MembershipMenu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenu>>(Request.Form["BaseParameter"]);
                result = await _MembershipMenuService.GetByParentID_ApplicationIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetExternalRolesAsync")]
        public virtual async Task<BaseResult<MembershipExternalRoleModel>> GetExternalRolesAsync()
        {
            var result = new BaseResult<MembershipExternalRoleModel>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenu>>(Request.Form["BaseParameter"]);
                long applicationID = BaseParameter?.ApplicationID ?? 0;
                string? userName = BaseParameter?.UserName;

                result = await _MembershipMenuService.GetExternalRolesAsync(applicationID, userName);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("UpdateExternalRoleAsync")]
        public virtual async Task<BaseResult<MembershipExternalRoleModel>> UpdateExternalRoleAsync()
        {
            var result = new BaseResult<MembershipExternalRoleModel>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenu>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter không hợp lệ.";
                    return result;
                }

                long applicationID = BaseParameter.ApplicationID ?? 0;
                long roleID = BaseParameter.ID;
                string? userName = BaseParameter.UserName;
                string? updateUser = BaseParameter.BaseModel?.UpdateUserCode;
                string? fullName = BaseParameter.BaseModel?.Name;

                result = await _MembershipMenuService.UpdateExternalRoleAsync(applicationID, userName, roleID, updateUser, fullName);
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

