namespace Service.Interface
{
    public interface IEAMAssetBomService : IBaseService<EAMAssetBom>
    {
        Task<BaseResult<EAMAssetBom>> GetBySearchStringToListAsync(BaseParameter<EAMAssetBom> BaseParameter);
        Task<BaseResult<EAMAssetBom>> GetByAssetIDToListAsync(BaseParameter<EAMAssetBom> BaseParameter);
        Task<BaseResult<EAMAssetBom>> GetAllWithDetailsAsync();
    }
}
