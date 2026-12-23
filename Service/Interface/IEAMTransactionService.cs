namespace Service.Interface
{
    public interface IEAMTransactionService : IBaseService<EAMTransaction>
    {
        Task<BaseResult<EAMTransaction>> CreateAllocationAsync(BaseParameter<EAMTransaction> parameter);
        Task<BaseResult<EAMTransaction>> CreateRevocationAsync(BaseParameter<EAMTransaction> parameter);
        Task<BaseResult<EAMTransaction>> GetBySearchStringToListAsync(BaseParameter<EAMTransaction> BaseParameter);
        Task<BaseResult<EAMTransaction>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMTransaction> BaseParameter);
    }
}
