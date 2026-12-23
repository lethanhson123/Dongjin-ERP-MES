namespace Service.Interface
{
    public interface IHRMChamCongLichSuService : IBaseService<HRMChamCongLichSu>
    {
        Task<BaseResult<HRMChamCongLichSu>> CreateAutoAsync(BaseParameter<HRMChamCongLichSu> BaseParameter);
        Task<BaseResult<HRMChamCongLichSu>> SaveByBarcodeAsync(BaseParameter<HRMChamCongLichSu> BaseParameter);
        Task<BaseResult<HRMChamCongLichSu>> SaveByUserNameAsync(BaseParameter<HRMChamCongLichSu> BaseParameter);
        Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongLichSu> BaseParameter);
        Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongLichSu> BaseParameter);
        Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToSummaryAsync(BaseParameter<HRMChamCongLichSu> BaseParameter);

        Task<BaseResult<HRMChamCongLichSu>> GetByDateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongLichSu> BaseParameter);
        Task<ZKTecoBatchSyncResult> SyncZKTecoLogsAsync(List<HRMChamCongLichSu> items);

    }
}

