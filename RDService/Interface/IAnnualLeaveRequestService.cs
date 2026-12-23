namespace RDService.Interface
{
    public interface IAnnualLeaveRequestService : IBaseService<AnnualLeaveRequest>
    {
        Task<BaseResult<AnnualLeaveRequest>> GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<AnnualLeaveRequest> BaseParameter, AnnualLeaveRequestFilter? filter = null);
        Task<BaseResult<AnnualLeaveRequest>> GetPagedListAsync(AnnualLeaveRequestFilter filter);
        Task<BaseResult<AnnualLeaveRequest>> GetByDateBegin_DateEnd_SearchStringToListAsync(BaseParameter<AnnualLeaveRequest> BaseParameter);
        Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(BaseParameter<AnnualLeaveRequest> BaseParameter);
        Task<BaseResult<AnnualLeaveRequestEmployeeOptionDto>> GetEmployeeOptionsAsync(AnnualLeaveRequestFilter filter);
        Task<AnnualLeaveRequestExcelExportDto?> GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<AnnualLeaveRequest> BaseParameter, AnnualLeaveRequestFilter? filter = null);
        Task<BaseResult<AnnualLeaveRequest>> SaveFullAsync(BaseParameter<AnnualLeaveSaveModel> BaseParameter);

    }
}
