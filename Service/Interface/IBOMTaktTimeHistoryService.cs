namespace Service.Interface
{
    public interface IBOMTaktTimeHistoryService : IBaseService<BOMTaktTimeHistory>
    {
        Task<BaseResult<BOMTaktTimeHistory>> CreateAutoAsync(BaseParameter<BOMTaktTimeHistory> BaseParameter);
    }
}

