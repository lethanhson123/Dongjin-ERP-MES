namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipMenuGroupDetailController : BaseController<MembershipMenuGroupDetail, IMembershipMenuGroupDetailService>
    {
        private readonly IMembershipMenuGroupDetailService _MembershipMenuGroupDetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipMenuGroupDetailController(IMembershipMenuGroupDetailService MembershipMenuGroupDetailService, IWebHostEnvironment WebHostEnvironment) : base(MembershipMenuGroupDetailService, WebHostEnvironment)
        {
            _MembershipMenuGroupDetailService = MembershipMenuGroupDetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetCompanyPermissionByParentIDToListAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> GetCompanyPermissionByParentIDToListAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .GetCompanyPermissionByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetDepartmentPermissionByParentIDToListAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> GetDepartmentPermissionByParentIDToListAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .GetDepartmentPermissionByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetApplicationPermissionByParentIDToListAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> GetApplicationPermissionByParentIDToListAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .GetApplicationPermissionByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetMenuPermissionByParentIDToListAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> GetMenuPermissionByParentIDToListAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .GetMenuPermissionByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetExternalRolePermissionByParentIDToListAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> GetExternalRolePermissionByParentIDToListAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .GetExternalRolePermissionByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("SyncCompanyPermissionsAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncCompanyPermissionsAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .SyncCompanyPermissionsAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("SyncDepartmentPermissionsAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncDepartmentPermissionsAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .SyncDepartmentPermissionsAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("SyncApplicationPermissionsAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncApplicationPermissionsAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .SyncApplicationPermissionsAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("SyncMenuPermissionsAsync")]
        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncMenuPermissionsAsync()
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroupDetail>>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupDetailService
                    .SyncMenuPermissionsAsync(BaseParameter);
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
