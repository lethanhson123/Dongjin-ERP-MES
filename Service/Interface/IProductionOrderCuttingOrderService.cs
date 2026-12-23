namespace Service.Interface
{
    public interface IProductionOrderCuttingOrderService : IBaseService<ProductionOrderCuttingOrder>
    {
        Task<BaseResult<ProductionOrderCuttingOrder>> GetByParentID_DateToListAsync(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
        Task<BaseResult<ProductionOrderCuttingOrder>> ExportToExcelAsync(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
        Task<BaseResult<ProductionOrderCuttingOrder>> ExportPreviewToExcelAsync(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
        Task<BaseResult<ProductionOrderCuttingOrder>> ExportPreviewToExcelAndSaveFileAsync(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
        Task<BaseResult<ProductionOrderCuttingOrder>> SyncByParentID_DateToListAsync(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
        Task<BaseResult<ProductionOrderCuttingOrder>> SyncMESByParentID_DateToListAsync(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
        Task<BaseResult<ProductionOrderCuttingOrder>> SyncMESByParentID_DateToListAsync20261210(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
        Task<BaseResult<ProductionOrderCuttingOrder>> PreviewByParentID_DateToListAsync(BaseParameter<ProductionOrderCuttingOrder> BaseParameter);
    }
}

