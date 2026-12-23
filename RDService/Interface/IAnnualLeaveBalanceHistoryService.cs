namespace RDService.Interface
{
    public interface IAnnualLeaveBalanceHistoryService
    {
        Task<BaseResult<AnnualLeaveBalanceHistoryDto>> GetPagedListAsync(AnnualLeaveBalanceHistoryFilter filter);
        Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(AnnualLeaveBalanceHistoryFilter filter);
        Task<BaseResult<AnnualLeaveBalanceHistoryEmployeeOptionDto>> GetEmployeeOptionsAsync(AnnualLeaveBalanceHistoryEmployeeOptionsFilter filter);
        Task<AnnualLeaveBalanceFileDto> ExportExcelAsync(AnnualLeaveBalanceHistoryFilter filter);
    }
}
