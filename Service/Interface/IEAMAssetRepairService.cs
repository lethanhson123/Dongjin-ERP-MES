using Data.Model;

namespace Service.Interface
{
    public interface IEAMAssetRepairService : IBaseService<EAMAssetRepair>
    {
        Task<BaseResult<EAMAssetRepair>> GetBySearchStringToListAsync(BaseParameter<EAMAssetRepair> BaseParameter);
        Task<BaseResult<EAMAssetRepair>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMAssetRepair> BaseParameter);

        /// <summary>Completes a repair: saves, processes parts, adds timeline, restores asset — all in a transaction.</summary>
        Task<BaseResult<EAMAssetRepair>> CompleteRepairAsync(BaseParameter<EAMAssetRepair> parameter, List<RepairPartDto>? repairParts);

        /// <summary>Fails a repair: saves, processes parts (if any), adds timeline, sets asset status — all in a transaction.</summary>
        Task<BaseResult<EAMAssetRepair>> FailRepairAsync(BaseParameter<EAMAssetRepair> parameter, List<RepairPartDto>? repairParts);

        /// <summary>Cancels a repair: saves, adds timeline, restores asset — all in a transaction.</summary>
        Task<BaseResult<EAMAssetRepair>> CancelRepairAsync(BaseParameter<EAMAssetRepair> parameter);
    }
}
