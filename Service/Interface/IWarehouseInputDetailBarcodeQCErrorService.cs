namespace Service.Interface
{
    public interface IWarehouseInputDetailBarcodeQCErrorService : IBaseService<WarehouseInputDetailBarcodeQCError>
    {
        Task<BaseResult<WarehouseInputDetailBarcodeQCError>> GetByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter<WarehouseInputDetailBarcodeQCError> BaseParameter);
        Task<BaseResult<WarehouseInputDetailBarcodeQCError>> UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter<WarehouseInputDetailBarcodeQCError> BaseParameter);
    }
}

