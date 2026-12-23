namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipMenuGroupController : BaseController<MembershipMenuGroup, IMembershipMenuGroupService>
    {
        private readonly IMembershipMenuGroupService _MembershipMenuGroupService;

        public MembershipMenuGroupController(
            IMembershipMenuGroupService MembershipMenuGroupService,
            IWebHostEnvironment WebHostEnvironment)
            : base(MembershipMenuGroupService, WebHostEnvironment)
        {
            _MembershipMenuGroupService = MembershipMenuGroupService;
        }

        [HttpPost]
        [Route("SaveWithPermissionsAsync")]
        public async Task<BaseResult<MembershipMenuGroup>> SaveWithPermissionsAsync()
        {
            var result = new BaseResult<MembershipMenuGroup>();
            try
            {
                var requestParameter = JsonConvert.DeserializeObject<MembershipMenuGroupSaveParameter>(
                    Request.Form["BaseParameter"]);
                result = await _MembershipMenuGroupService
                    .SaveWithPermissionsAsync(requestParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("CopyGroupAsync")]
        public async Task<BaseResult<MembershipMenuGroup>> CopyGroupAsync()
        {
            var result = new BaseResult<MembershipMenuGroup>();
            try
            {
                var requestParameter = JsonConvert.DeserializeObject<BaseParameter<MembershipMenuGroup>>(
                    Request.Form["BaseParameter"]);
                if (requestParameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "Thông tin yêu cầu sao chép group không hợp lệ.";
                    return result;
                }

                var requestGroup = requestParameter.BaseModel;
                var sourceGroupID = requestGroup != null && requestGroup.ID > 0
                    ? requestGroup.ID
                    : requestParameter.ID;
                var currentUserID = requestParameter.UpdateUserID
                    ?? requestGroup?.UpdateUserID
                    ?? requestParameter.MembershipID;
                var currentUserCode = requestParameter.UpdateUserCode
                    ?? requestGroup?.UpdateUserCode;
                var currentUserName = requestParameter.UpdateUserName
                    ?? requestGroup?.UpdateUserName;

                result = await _MembershipMenuGroupService.CopyGroupAsync(
                    sourceGroupID,
                    currentUserID,
                    currentUserCode,
                    currentUserName);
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
