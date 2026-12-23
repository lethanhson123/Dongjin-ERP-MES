namespace API.Controllers.v1
{
    /// <summary>
    /// Tên bổ sung của khuôn do ME quản lý (bảng EAMToolName — 1 khuôn : N tên).
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMToolNameController : BaseController<EAMToolName, IEAMToolNameService>
    {
        private readonly IEAMToolNameService _EAMToolNameService;

        public EAMToolNameController(
            IEAMToolNameService EAMToolNameService,
            IWebHostEnvironment WebHostEnvironment) : base(EAMToolNameService, WebHostEnvironment)
        {
            _EAMToolNameService = EAMToolNameService;
        }

        /// <summary>Danh sách tên của một khuôn (BaseParameter.BaseModel.ToolID).</summary>
        [HttpPost]
        [Route("GetByToolIDToListAsync")]
        public virtual async Task<BaseResult<EAMToolName>> GetByToolIDToListAsync()
        {
            var result = new BaseResult<EAMToolName>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMToolName>>(Request.Form["BaseParameter"])
                         ?? new BaseParameter<EAMToolName>();
                result = await _EAMToolNameService.GetByToolIDToListAsync(bp);
                if (result.List == null) result.List = new List<EAMToolName>();
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>Danh sách tên của NHIỀU khuôn trong một lần gọi (dùng cho danh sách khuôn).</summary>
        [HttpPost]
        [Route("GetByToolIDListToListAsync")]
        public virtual async Task<IActionResult> GetByToolIDListToListAsync()
        {
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMToolName>>(Request.Form["BaseParameter"])
                         ?? new BaseParameter<EAMToolName>();
                var toolIDs = bp.ListID ?? new List<long>();
                var list = await _EAMToolNameService.GetByToolIDsToListAsync(toolIDs);
                return Ok(new { Success = true, Data = list });
            }
            catch (Exception ex)
            {
                return Ok(new { Success = false, Error = ex.Message, Data = new List<EAMToolName>() });
            }
        }

        /// <summary>Loại tên + ngôn ngữ hợp lệ (dùng cho dropdown ở Angular).</summary>
        [HttpGet]
        [Route("GetNameTypeAndLanguageList")]
        public virtual IActionResult GetNameTypeAndLanguageList()
        {
            try
            {
                return Ok(new
                {
                    Success = true,
                    Data = new
                    {
                        NameTypes = _EAMToolNameService.GetNameTypeList(),
                        Languages = _EAMToolNameService.GetLanguageList()
                    }
                });
            }
            catch (Exception ex)
            {
                return Ok(new { Success = false, Error = ex.Message });
            }
        }
    }
}
