namespace Service.Interface
{
    public interface IBOMService : IBaseService<BOM>
    {
        Task<BaseResult<BOM>> SyncBOMBySQLAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> CreateAutoAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> SyncAutoCodeByBOMIDsAsync(List<long> bomIDs, bool overwriteExisting = false);
        Task<BaseResult<BOM>> SyncRADInfoByCompanyIDAsync(long CompanyID);
        Task<BaseResult<BOM>> GetByCode_MaterialCodeToListAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> GetByCompanyID_Code_MaterialCodeToListAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> GetByCompanyID_SearchStringToListAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> GetByCompanyID_PageAndPageSizeToListAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> GetByCompanyID_PageAndPageSizeToListAsync20261217(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> ExportBOMLeadByIDToExcelAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> ExportBOMLeadByECNToExcelAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> ExportBOMByCompanyIDToExcelAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> SyncFinishGoodsListOftrackmtimAsync(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> Update2026Async(BaseParameter<BOM> BaseParameter);
        Task<BaseResult<BOM>> SyncERPToMESByIDAsync(BaseParameter<BOM> BaseParameter);
        Task<string> ValidateBOMUploadL1AndECNAsync(List<string> ListMaterialCode, List<string> ListECN, List<string> ListFileName, List<string> ListColumnName, long? CompanyID,
            List<(string FileName, string CellAddress, string? Version)> ListFileVersion);
        Task<BaseResult<BOM>> GetByApprovalPartNoL1ToListAsync(BaseParameter<BOM> BaseParameter, string employeeCode);
    }
}

