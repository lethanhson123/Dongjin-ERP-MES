namespace Service.Interface
{
    public interface IBOMConvertToMaterialService : IBaseService<BOMConvertToMaterial>
    {
        Task<BaseResult<BOMConvertToMaterial>> ExportByCodeToExcelAsync(BaseParameter<BOMConvertToMaterial> BaseParameter);
        Task<BaseResult<BOMConvertToMaterial>> SaveAsync20261120(BaseParameter<BOMConvertToMaterial> BaseParameter, List<BOMConvertToMaterial> ListBOMConvertToMaterial, Func<int, int, Task> ReportProgress);
        Task<BaseResult<BOMConvertToMaterial>> GetByBegin_EndToListAsync(BaseParameter<BOMConvertToMaterial> BaseParameter);
    }
}

