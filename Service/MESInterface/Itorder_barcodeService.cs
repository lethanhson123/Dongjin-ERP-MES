namespace Service.Interface
{
    public interface Itorder_barcodeService : IBaseService<BOM>
    {
        Task<BaseResult<torder_barcode>> GetByParentIDToListAsync(BaseParameter<torder_barcode> BaseParameter);
    }
}

