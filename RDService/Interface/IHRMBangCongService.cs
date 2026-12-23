namespace RDService.Interface
{
    public interface IHRMBangCongService
    {
        Task<HRMBangCongReportPage?> GetPagedAsync(
            HRMBangCongReportFilter filter, long membershipID);

        Task<byte[]?> ExportExcelAsync(HRMBangCongReportFilter filter, long membershipID, bool showDetails);

        Task<HRMBangCongDetail?> GetDetailAsync(
            long membershipID, long currentMembershipID, string period, string? language);

        Task<HRMBangCongEmployeeOptionsPage?> GetEmployeeOptionsAsync(
            long companyID, string? searchString, int page, long[] departmentIds,
            long membershipID);

        Task<List<HRMBangCongDepartmentOption>?> GetDepartmentOptionsAsync(
            long companyID, string? language, long membershipID);
    }
}
