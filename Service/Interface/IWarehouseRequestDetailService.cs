namespace Service.Interface
{
    public interface IWarehouseRequestDetailService : IBaseService<WarehouseRequestDetail>
    {
        Task<BaseResult<WarehouseRequestDetail>> SyncWIPByParentID_Begin_EndToListAsync(BaseParameter<WarehouseRequestDetail> BaseParameter);
        Task<BaseResult<WarehouseRequestDetail>> SyncWIPByParentIDListAsync(BaseParameter<WarehouseRequestDetail> BaseParameter);
    }
}

