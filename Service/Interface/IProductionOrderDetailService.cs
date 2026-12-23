namespace Service.Interface
{
    public interface IProductionOrderDetailService : IBaseService<ProductionOrderDetail>
    {
        Task<BaseResult<ProductionOrderDetail>> GetByParentIDAndSearchStringToListAsync(BaseParameter<ProductionOrderDetail> BaseParameter);
        Task<BaseResult<ProductionOrderDetail>> GetByCompanyIDViaProductionOrderToListAsync(BaseParameter<ProductionOrderDetail> BaseParameter);
        Task<BaseResult<ProductionOrderDetail>> GetDashboardByCompanyIDToListAsync(BaseParameter<ProductionOrderDetail> BaseParameter);
        Task<BaseResult<ProductionOrderDetail>> Update20261222Async(BaseParameter<ProductionOrderDetail> BaseParameter);
    }
}

