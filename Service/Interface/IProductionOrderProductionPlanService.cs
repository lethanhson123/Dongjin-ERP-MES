namespace Service.Interface
{
    public interface IProductionOrderProductionPlanService : IBaseService<ProductionOrderProductionPlan>
    {
        Task<BaseResult<ProductionOrderProductionPlan>> SyncQuantityToQuantityCutAsync(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
        Task<BaseResult<ProductionOrderProductionPlan>> SyncByDetailAsync(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
        Task<BaseResult<ProductionOrderProductionPlan>> ExportByParentIDToExcelAsync(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
        Task<BaseResult<ProductionOrderProductionPlan>> GetByParentIDAndSearchStringToListAsync(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
        Task<BaseResult<ProductionOrderProductionPlan>> GetByParentIDAndSearchStringToListAsync20261207(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
        Task<BaseResult<ProductionOrderProductionPlan>> GetByCompanyID_DateViaProductionOrderToListAsync(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
        Task<BaseResult<ProductionOrderProductionPlan>> SyncQuantityActualByIDAsync(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
        Task<ProductionOrderProductionResult> GetProductionByParentIDAndSearchStringToListAsync(BaseParameter<ProductionOrderProductionPlan> BaseParameter);
    }
}

