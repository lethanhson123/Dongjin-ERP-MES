namespace RDService.Interface
{
    public interface IAnnualLeaveOverviewService
    {
        Task<BaseResult<AnnualLeaveOverviewDto>> GetPagedListAsync(AnnualLeaveOverviewFilter filter);
        Task<AnnualLeaveBalanceFileDto> ExportExcelAsync(AnnualLeaveOverviewFilter filter);
        Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(AnnualLeaveOverviewFilter filter);
        Task<BaseResult<AnnualLeaveOverviewEmployeeOptionDto>> GetEmployeeOptionsAsync(
            AnnualLeaveOverviewEmployeeOptionsFilter filter);
    }
}
