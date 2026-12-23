namespace Service.Interface
{
    public interface IWarehouseInputDetailBarcodeQCErrorFileService : IBaseService<WarehouseInputDetailBarcodeQCErrorFile>
    {
        Task<BaseResult<WarehouseInputDetailBarcodeQCErrorFile>> GetByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter<WarehouseInputDetailBarcodeQCErrorFile> BaseParameter);        
    }
}

