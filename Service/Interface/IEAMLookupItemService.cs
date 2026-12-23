namespace Service.Interface
{
    public interface IEAMLookupItemService : IBaseService<EAMLookupItem>
    {
        Task<BaseResult<EAMLookupItem>> GetBySearchStringToListAsync(BaseParameter<EAMLookupItem> BaseParameter);
        Task<BaseResult<EAMLookupItem>> GetByCategoryToListAsync(BaseParameter<EAMLookupItem> BaseParameter);
    }
}
