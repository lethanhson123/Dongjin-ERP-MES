namespace Service.Interface
{
    public interface IHRMChamCongNhaAnService : IBaseService<HRMChamCongNhaAn>
    {
        Task<BaseResult<HRMChamCongNhaAn>> CreateAutoAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter);
        Task<BaseResult<HRMChamCongNhaAn>> SaveByBarcodeAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter);
        Task<BaseResult<HRMChamCongNhaAn>> SaveByUserNameAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter);
        Task<BaseResult<HRMChamCongNhaAn>> SaveByUserName20261116Async(BaseParameter<HRMChamCongNhaAn> BaseParameter);
        Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter);
        Task<BaseResult<HRMChamCongNhaAn>> GetMyHistoryPagedAsync(long membershipID, int pageIndex, int pageSize);
        Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter);
        Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter);
        Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter);
    }
}

