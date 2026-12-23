namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ChatHistoryController : BaseController<ChatHistory, IChatHistoryService>
    {
        private readonly IChatHistoryService _ChatHistoryService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ChatHistoryController(IChatHistoryService ChatHistoryService, IWebHostEnvironment WebHostEnvironment) : base(ChatHistoryService, WebHostEnvironment)
        {
            _ChatHistoryService = ChatHistoryService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("ChatHistoryCreateAutoAsync")]
        public virtual async Task<BaseResult<ChatHistory>> ChatHistoryCreateAutoAsync()
        {
            var result = new BaseResult<ChatHistory>();
            try
            {
                var BaseParameter = new BaseParameter<ChatHistory>();
                result = await _ChatHistoryService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByMembershipIDToListAsync")]
        public virtual async Task<BaseResult<ChatHistory>> GetByMembershipIDToListAsync()
        {
            var result = new BaseResult<ChatHistory>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ChatHistory>>(Request.Form["BaseParameter"]);
                result = await _ChatHistoryService.GetByMembershipIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}