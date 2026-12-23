namespace Service.Interface
{
    public interface IProductionOrderSPSTOrderService : IBaseService<ProductionOrderSPSTOrder>
    {
        Task<BaseResult<ProductionOrderSPSTOrder>> GetByParentID_DateToListAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
        Task<BaseResult<ProductionOrderSPSTOrder>> ExportToExcelAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
        Task<BaseResult<ProductionOrderSPSTOrder>> ExportPreviewToExcelAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
        Task<BaseResult<ProductionOrderSPSTOrder>> ExportPreviewToExcelAndSaveFileForC06Async(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
        Task<BaseResult<ProductionOrderSPSTOrder>> SyncPreviewToMESC06Async(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
        Task<BaseResult<ProductionOrderSPSTOrder>> SyncByParentID_DateToListAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
        Task<BaseResult<ProductionOrderSPSTOrder>> PreviewByParentID_DateToListAsync20261215(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
        Task<BaseResult<ProductionOrderSPSTOrder>> SyncMESByParentID_DateToListAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter);
    }
}

