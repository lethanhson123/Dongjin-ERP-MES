namespace Service.Interface
{
    public interface IBOMTaktTimeService : IBaseService<BOMTaktTime>
    {
        Task<BaseResult<BOMTaktTime>> CreateAutoAsync(BaseParameter<BOMTaktTime> BaseParameter);
    }
}

