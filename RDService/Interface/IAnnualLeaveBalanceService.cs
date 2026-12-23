namespace RDService.Interface
{
    public interface IAnnualLeaveBalanceService
    {
        Task<BaseResult<AnnualLeaveBalanceDto>> GetPagedListAsync(AnnualLeaveBalanceFilter filter);
        Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(AnnualLeaveBalanceFilter filter);
        Task<BaseResult<AnnualLeaveBalanceEmployeeOptionDto>> GetEmployeeOptionsAsync(AnnualLeaveBalanceEmployeeOptionsFilter filter);
        Task<BaseResult<AnnualLeaveBalanceSyncResultDto>> SyncBalanceAsync(
            AnnualLeaveBalanceSyncFilter filter,
            long updatedByMembershipId);
        Task<BaseResult<AnnualLeaveBalanceDto>> AdjustSingleAsync(AnnualLeaveBalanceAdjustDto request, long updatedByMembershipId);
        Task<AnnualLeaveBalanceFileDto> DownloadTemplateAsync(AnnualLeaveBalanceFilter filter);
        Task<string> SaveUploadedFileAsync(
            Stream fileStream,
            string fileName,
            string webRootPath,
            string webRootUrl,
            long companyId,
            long uploadedByMembershipId);
        Task<AnnualLeaveBalanceImportResultDto> ImportExcelAsync(Stream fileStream, long companyId, int year, DateTime openingDate, string? reason, long updatedByMembershipId);
        Task<AnnualLeaveBalanceFileDto> ExportExcelAsync(AnnualLeaveBalanceFilter filter);
    }
}
