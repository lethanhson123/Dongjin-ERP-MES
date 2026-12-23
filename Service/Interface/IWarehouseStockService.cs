namespace Service.Interface
{
    public interface IWarehouseStockService : IBaseService<WarehouseStock>
    {
        Task<BaseResult<WarehouseStock>> GetByCompanyIDAndCategoryDepartmentIDAndYearAndMonthAndDayAndActionToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStockByMaterial>> GetStockByMaterialRealtimeToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStockByValue>> GetStockByValueRealtimeToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseInvoiceQuantityVariance>> GetInvoiceQuantityVarianceToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStockByValue>> GetStockByValueTotalPriceDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStockByValue>> GetStockByValueStockDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStockByTime>> GetStockByTimeToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStockByValue>> GetStockByTimeInputDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStockByValue>> GetStockByTimeOutputDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStock>> SyncAsync(BaseParameter<WarehouseStock> BaseParameter);
        Task<BaseResult<WarehouseStock>> Sync2026Async(BaseParameter<WarehouseStock> BaseParameter);
    }
}

