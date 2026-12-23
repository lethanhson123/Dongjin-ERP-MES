namespace API.Controllers.v2
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    public class torderlistController : BaseController<BOM, ItorderlistService>
    {
        private readonly ItorderlistService _torderlistService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public torderlistController(ItorderlistService torderlistService, IWebHostEnvironment WebHostEnvironment) : base(torderlistService, WebHostEnvironment)
        {
            _torderlistService = torderlistService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByCompanyID_Begin_End_SearchStringToListAsync")]
        public virtual async Task<BaseResult<torderlist>> GetByCompanyID_Begin_End_SearchStringToListAsync()
        {
            var result = new BaseResult<torderlist>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<torderlist>>(Request.Form["BaseParameter"]);
                result = await _torderlistService.GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_IDToListAsync")]
        public virtual async Task<BaseResult<torderlist>> GetByCompanyID_IDToListAsync()
        {
            var result = new BaseResult<torderlist>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<torderlist>>(Request.Form["BaseParameter"]);
                result = await _torderlistService.GetByCompanyID_IDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}