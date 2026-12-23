using Data.Model;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMAssetRepairController : BaseController<EAMAssetRepair, IEAMAssetRepairService>
    {
        private readonly IEAMAssetRepairService _EAMAssetRepairService;

        public EAMAssetRepairController(
            IEAMAssetRepairService EAMAssetRepairService,
            IWebHostEnvironment WebHostEnvironment) : base(EAMAssetRepairService, WebHostEnvironment)
        {
            _EAMAssetRepairService = EAMAssetRepairService;
        }

        [HttpPost]
        [Route("Complete")]
        public virtual async Task<BaseResult<EAMAssetRepair>> Complete()
        {
            var result = new BaseResult<EAMAssetRepair>();
            var baseParameter = DeserializeRepairParameter();
            if (baseParameter?.BaseModel == null || baseParameter.BaseModel.ID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "A valid repair is required.";
                return result;
            }

            var repairParts = DeserializeRepairParts();
            result = await _EAMAssetRepairService.CompleteRepairAsync(baseParameter, repairParts);
            return result;
        }

        [HttpPost]
        [Route("Fail")]
        public virtual async Task<BaseResult<EAMAssetRepair>> Fail()
        {
            var result = new BaseResult<EAMAssetRepair>();
            var baseParameter = DeserializeRepairParameter();
            if (baseParameter?.BaseModel == null || baseParameter.BaseModel.ID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "A valid repair is required.";
                return result;
            }

            var repairParts = DeserializeRepairParts();
            result = await _EAMAssetRepairService.FailRepairAsync(baseParameter, repairParts);
            return result;
        }

        [HttpPost]
        [Route("Cancel")]
        public virtual async Task<BaseResult<EAMAssetRepair>> Cancel()
        {
            var result = new BaseResult<EAMAssetRepair>();
            var baseParameter = DeserializeRepairParameter();
            if (baseParameter?.BaseModel == null || baseParameter.BaseModel.ID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "A valid repair is required.";
                return result;
            }

            result = await _EAMAssetRepairService.CancelRepairAsync(baseParameter);
            return result;
        }

        private BaseParameter<EAMAssetRepair>? DeserializeRepairParameter()
        {
            var json = Request.Form["BaseParameter"].FirstOrDefault();
            return string.IsNullOrWhiteSpace(json)
                ? null
                : JsonConvert.DeserializeObject<BaseParameter<EAMAssetRepair>>(json);
        }

        private List<RepairPartDto>? DeserializeRepairParts()
        {
            var json = Request.Form["RepairParts"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(json))
                return null;
            try
            {
                return JsonConvert.DeserializeObject<List<RepairPartDto>>(json);
            }
            catch
            {
                return null;
            }
        }
    }
}
