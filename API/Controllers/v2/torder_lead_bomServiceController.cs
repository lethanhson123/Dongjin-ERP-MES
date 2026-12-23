namespace API.Controllers.v2
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    public class torder_lead_bomController : BaseController<BOM, Itorder_lead_bomService>
    {
        private readonly Itorder_lead_bomService _torder_lead_bomService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public torder_lead_bomController(Itorder_lead_bomService torder_lead_bomService, IWebHostEnvironment WebHostEnvironment) : base(torder_lead_bomService, WebHostEnvironment)
        {
            _torder_lead_bomService = torder_lead_bomService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetBySearchStringToListAsync")]
        public virtual async Task<BaseResult<torder_lead_bom>> GetBySearchStringToListAsync()
        {
            var result = new BaseResult<torder_lead_bom>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<torder_lead_bom>>(Request.Form["BaseParameter"]);
                result = await _torder_lead_bomService.GetBySearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}