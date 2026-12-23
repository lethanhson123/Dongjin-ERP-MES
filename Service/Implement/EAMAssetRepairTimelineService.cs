namespace Service.Implement
{
    public class EAMAssetRepairTimelineService : BaseService<EAMAssetRepairTimeline, IEAMAssetRepairTimelineRepository>, IEAMAssetRepairTimelineService
    {
        private readonly IEAMAssetRepairRepository _EAMAssetRepairRepository;
        public EAMAssetRepairTimelineService(
            IEAMAssetRepairTimelineRepository EAMAssetRepairTimelineRepository,
            IEAMAssetRepairRepository EAMAssetRepairRepository) : base(EAMAssetRepairTimelineRepository)
        {
            _EAMAssetRepairRepository = EAMAssetRepairRepository;
        }
        public override async Task<BaseResult<EAMAssetRepairTimeline>> SaveAsync(BaseParameter<EAMAssetRepairTimeline> BaseParameter)
        {
            var result = new BaseResult<EAMAssetRepairTimeline>();
            if (BaseParameter == null || BaseParameter.BaseModel == null)
            {
                result.StatusCode = 400;
                result.Message = "Invalid request: BaseParameter or BaseModel is null.";
                return result;
            }

            var model = BaseParameter.BaseModel;

            // FIX BUG #14: validate the RepairID FK up-front. Previously a bad RepairID reached
            // EF SaveChanges and surfaced a raw DbUpdateException (HTTP 500) leaking the inner
            // SQL/constraint details. Return a clean 400 instead.
            if (model.RepairID.HasValue && model.RepairID.Value > 0)
            {
                var repair = _EAMAssetRepairRepository.GetByID(model.RepairID.Value);
                if (repair == null || repair.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = $"Validation failed: Repair with ID {model.RepairID.Value} does not exist.";
                    return result;
                }
            }
            else if (model.RepairID.HasValue && model.RepairID.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: RepairID cannot be negative.";
                return result;
            }

            if (model.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }
    }
}
