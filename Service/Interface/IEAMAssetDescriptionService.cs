namespace Service.Interface
{
    public interface IEAMAssetDescriptionService : IBaseService<EAMAssetDescription>
    {
        Task<BaseResult<EAMAssetDescription>> GetByAssetIDToListAsync(BaseParameter<EAMAssetDescription> BaseParameter);
    }
}
