namespace Service.Interface
{
    public interface ITraceabilityHistoryService : IBaseService<TraceabilityHistory>
    {
        Task<BaseResult<TraceabilityHistory>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<TraceabilityHistory> BaseParameter);
        Task<BaseResult<TraceabilityHistory>> GetStockByCompanyID_MaterialIDToListAsync(BaseParameter<TraceabilityHistory> BaseParameter);
        Task<BaseResult<TraceabilityHistory>> CreateAutoAsync(BaseParameter<TraceabilityHistory> BaseParameter);
        Task<BaseResult<TraceabilityHistory>> SaveWorkOrderFromERPAsync(BaseParameter<TraceabilityHistory> BaseParameter);
    }
}

