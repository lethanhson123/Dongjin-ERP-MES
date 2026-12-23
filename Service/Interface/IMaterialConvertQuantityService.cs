namespace Service.Interface
{
    public interface IMaterialConvertQuantityService : IBaseService<MaterialConvertQuantity>
    {
        Task<BaseResult<MaterialConvertQuantity>> GetByCompanyID_Date_EmptyToListAsync(BaseParameter<MaterialConvertQuantity> BaseParameter);
        Task<BaseResult<MaterialConvertQuantity>> SyncToWarehouseInputDetailBarcodeByCodeAsync(BaseParameter<MaterialConvertQuantity> BaseParameter);
    }
}

