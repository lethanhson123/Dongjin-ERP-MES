namespace Service.Interface
{
    public interface IEAMLookupCategoryService : IBaseService<EAMLookupCategory>
    {
        Task<BaseResult<EAMLookupCategory>> GetBySearchStringToListAsync(BaseParameter<EAMLookupCategory> BaseParameter);
    }
}
