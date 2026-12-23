namespace Service.Interface
{
    public interface IBOMDetailService : IBaseService<BOMDetail>
    {
        Task<BaseResult<BOMDetail>> GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> SyncFinishGoodsListOftrackmtimAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> ExportByParentIDToExcelAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> Update2026Async(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> SyncSQLAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> GetCompareByCompanyIDToListAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> GetCompareByCompanyIDAndSearchStringToListAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> GetCompareByParentIDToListAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> GetCompareByParentIDAndSearchStringToListAsync(BaseParameter<BOMDetail> BaseParameter);
        Task<BaseResult<BOMDetail>> GetByCompanyID_SearchStringToListAsync(BaseParameter<BOMDetail> BaseParameter);
    }
}

