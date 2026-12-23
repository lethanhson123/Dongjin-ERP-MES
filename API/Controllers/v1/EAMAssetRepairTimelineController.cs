namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMAssetRepairTimelineController : BaseController<EAMAssetRepairTimeline, IEAMAssetRepairTimelineService>
    {
        private readonly IEAMAssetRepairTimelineService _EAMAssetRepairTimelineService;
        public EAMAssetRepairTimelineController(IEAMAssetRepairTimelineService EAMAssetRepairTimelineService, IWebHostEnvironment WebHostEnvironment) : base(EAMAssetRepairTimelineService, WebHostEnvironment)
        {
            _EAMAssetRepairTimelineService = EAMAssetRepairTimelineService;
        }

        /// <summary>
        /// Create a new timeline entry for a repair.
        /// </summary>
        [HttpPost]
        [Route("CreateEntry")]
        public virtual BaseResult<EAMAssetRepairTimeline> CreateEntry()
        {
            var result = new BaseResult<EAMAssetRepairTimeline>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMAssetRepairTimeline>>(Request.Form["BaseParameter"]);
                if (BaseParameter?.BaseModel != null)
                {
                    var entry = BaseParameter.BaseModel;
                    // Auto-fill Date if missing
                    if (entry.Date == null)
                        entry.Date = DateTime.Now;
                    entry.Active = true;
                    BaseParameter.BaseModel = entry;
                    result = _EAMAssetRepairTimelineService.SaveAsync(BaseParameter).Result;
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// Get all timeline entries for a specific repair, ordered by date ascending.
        /// </summary>
        [HttpPost]
        [Route("GetByRepairIDToListAsync")]
        public virtual BaseResult<EAMAssetRepairTimeline> GetByRepairIDToListAsync()
        {
            var result = new BaseResult<EAMAssetRepairTimeline>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMAssetRepairTimeline>>(Request.Form["BaseParameter"]);
                long repairId = BaseParameter?.BaseModel?.RepairID ?? 0;
                if (repairId > 0)
                {
                    result.List = _EAMAssetRepairTimelineService
                        .GetByCondition(o => o.RepairID == repairId)
                        .OrderByDescending(o => o.CreateDate)
                        .ToList();
                    result.StatusCode = 200;
                }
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
