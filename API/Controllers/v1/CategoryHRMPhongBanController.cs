namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMPhongBanController : BaseController<CategoryHRMPhongBan, ICategoryHRMPhongBanService>
    {
    private readonly ICategoryHRMPhongBanService _CategoryHRMPhongBanService;
    private readonly IWebHostEnvironment _WebHostEnvironment;
    private readonly Service.Interface.IMembershipService _MembershipService;
    public CategoryHRMPhongBanController(ICategoryHRMPhongBanService CategoryHRMPhongBanService, IWebHostEnvironment WebHostEnvironment, Service.Interface.IMembershipService MembershipService) : base(CategoryHRMPhongBanService, WebHostEnvironment)
    {
    _CategoryHRMPhongBanService = CategoryHRMPhongBanService;
    _WebHostEnvironment = WebHostEnvironment;
    _MembershipService = MembershipService;
    }

    [HttpPost]
    [Route("SaveAsync")]
    public override async Task<BaseResult<CategoryHRMPhongBan>> SaveAsync()
    {
        var parameter = JsonConvert.DeserializeObject<BaseParameter<CategoryHRMPhongBan>>(Request.Form["BaseParameter"]);
        var membershipIdClaim = User.Claims.FirstOrDefault(claim => claim.Type == "ID")?.Value;
        if (!long.TryParse(membershipIdClaim, out var membershipID) || membershipID <= 0)
        {
            return new BaseResult<CategoryHRMPhongBan> { StatusCode = 401, Message = "Không xác định được tài khoản đăng nhập." };
        }
        var membershipParameter = new BaseParameter<Membership> { ID = membershipID };
        var membershipResult = await _MembershipService.GetByIDAsync(membershipParameter);
        if (membershipResult?.BaseModel?.CategoryHRMPhongBanID != 118)
        {
            return new BaseResult<CategoryHRMPhongBan> { StatusCode = 403, Message = "Bạn không có quyền tạo phòng ban." };
        }
        else
        {
            return await _CategoryHRMPhongBanService.SaveAsync(parameter);
        }
        
    }
    }
    }

