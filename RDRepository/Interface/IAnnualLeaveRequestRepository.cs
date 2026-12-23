namespace RDRepository.Interface
{
    public interface IAnnualLeaveRequestRepository : IBaseRepository<AnnualLeaveRequest>
    {
        Task<List<AnnualLeaveRequest>> GetApprovedByEmployeeCodeAsync(string employeeCode);
        Task<List<AnnualLeaveRequest>> GetApprovedForOverviewAsync(string employeeCode);
        Task<List<AnnualLeaveRequest>> GetApprovedByEmployeeCodesAndDateRangeAsync(
            long companyId, List<string> employeeCodes, DateTime dateBegin, DateTime dateEndExclusive);
    }
    }

