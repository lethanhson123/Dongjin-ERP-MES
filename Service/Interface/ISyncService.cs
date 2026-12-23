namespace Service.Interface
{
    public interface ISyncService : IBaseService<WarehouseOutput>
    {
        Task<BaseResult<WarehouseOutput>> SyncFromMES_C03ByCompanyID_CategoryDepartmentID_SearchString_ActionAsync(BaseParameter<WarehouseOutput> BaseParameter);
        Task<BaseResult<WarehouseOutput>> SyncWarehouseInputDetailBarcodeMaterialAsync(BaseParameter<WarehouseOutput> BaseParameter);
    }
}

