namespace Service.Interface
{
    public interface IEAMAssetService : IBaseService<EAMAsset>
    {
        Task<BaseResult<EAMAsset>> GetBySearchStringToListAsync(BaseParameter<EAMAsset> BaseParameter);
        Task<BaseResult<EAMAsset>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMAsset> BaseParameter);
        Task<BaseResult<EAMAsset>> GetByCompanyID_PageAndPageSizeToListAsync(BaseParameter<EAMAsset> BaseParameter);
        string GetNextCode(string prefix);
    }
}
