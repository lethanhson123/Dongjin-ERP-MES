namespace Service.Interface
{
    public interface IInventoryDetailBarcodeService : IBaseService<InventoryDetailBarcode>
    {
        Task<BaseResult<InventoryDetailBarcode>> GetByCategoryDepartmentIDToListAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> ExportToExcelAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> CreateAutoAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> ExportWithCategoryLocationNameToExcelAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> ExportWithQuantityToExcelAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> ExportWithNotExistToExcelAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> SyncCategoryLocationNameByParentIDAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> SyncQuantityByParentIDAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> SyncByParentIDOutputBarcodeToListAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
        Task<BaseResult<InventoryDetailBarcode>> GetByParentID_Active_SearchString_EmptyToListAsync(BaseParameter<InventoryDetailBarcode> BaseParameter);
    }
}

