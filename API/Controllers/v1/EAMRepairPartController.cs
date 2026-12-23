namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMRepairPartController : BaseController<EAMRepairPart, IEAMRepairPartService>
    {
        private readonly IEAMRepairPartService _EAMRepairPartService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public EAMRepairPartController(IEAMRepairPartService EAMRepairPartService, IWebHostEnvironment WebHostEnvironment) : base(EAMRepairPartService, WebHostEnvironment)
        {
            _EAMRepairPartService = EAMRepairPartService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpGet]
        [Route("GetByRepairID")]
        public virtual BaseResult<EAMRepairPart> GetByRepairID(long repairID)
        {
            var result = new BaseResult<EAMRepairPart>();
            try
            {
                var bp = new BaseParameter<EAMRepairPart>();
                result.List = _EAMRepairPartService.GetByCondition(o => o.Active == true && o.RepairID == repairID).ToList();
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
