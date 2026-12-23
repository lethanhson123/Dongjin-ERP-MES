namespace Service.Interface
{
    public interface ILogisticsTemService : IBaseService<LogisticsTem>
    {
        Task<BaseResult<LogisticsTem>> GetByDate_SearchStringFilterToListAsync(BaseParameter<LogisticsTem> BaseParameter);
        Task<BaseResult<LogisticsTem>> PrintByListAsync(BaseParameter<LogisticsTem> BaseParameter);
    }
}

