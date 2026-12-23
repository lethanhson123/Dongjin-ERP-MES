namespace Service.Interface
{
    public interface IHRMChamCongNhatKyService : IBaseService<HRMChamCongNhatKy>
    {
        Task<BaseResult<HRMChamCongNhatKy>> Save202605Async(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> Save2026Async(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_DateBegin_DateEndToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_DateBegin_DateEndToExcelAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToExcelAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> SyncFileNameAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
        Task<BaseResult<HRMChamCongNhatKy>> GetByMembershipID_DateBegin_DateEndToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter);
    }
}

