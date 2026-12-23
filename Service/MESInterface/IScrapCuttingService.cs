namespace Service.Interface
{
    public interface IScrapCuttingService : IBaseService<BOM>
    {
        Task<BaseResult<ScrapCutting>> GetByParentIDToListAsync(BaseParameter<ScrapCutting> BaseParameter);
    }
}

