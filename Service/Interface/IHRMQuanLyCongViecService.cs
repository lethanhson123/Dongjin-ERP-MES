namespace Service.Interface
{
    public interface IHRMQuanLyCongViecService : IBaseService<HRMQuanLyCongViec>
    {
        Task<BaseResult<HRMQuanLyCongViec>> CreateAutoAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter);
        Task<BaseResult<HRMQuanLyCongViec>> SaveAndUploadFileAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter, string physicalPath);
        Task<BaseResult<HRMQuanLyCongViec>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter);
        Task<BaseResult<HRMQuanLyCongViec>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter);
    }
}
