namespace Service.Interface
{
    public interface ITraceabilityDetailService : IBaseService<TraceabilityDetail>
    {
        Task<BaseResult<Traceability>> SyncTraceabilityDetailAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<TraceabilityDetailModelTranfer>> GetByParentIDAndActiveToListModelTranferAsync(BaseParameter<TraceabilityDetailModelTranfer> BaseParameter);
    }
}

