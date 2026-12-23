namespace RDRepository.Interface
{
    public interface IAnnualLeaveBalanceRepository
    {
        Task<List<AnnualLeaveBalance>> GetByEmployeeCodesAsync(List<string> employeeCodes, long companyId, int year);
        Task<List<string>> GetEmployeeCodesWithBalanceAsync(List<string> employeeCodes, long companyId, int year);
        Task<AnnualLeaveBalance?> GetByEmployeeCodeAndYearAsync(string employeeCode, long companyId, int year);
        Task SaveBalancesAndHistoryAsync(List<AnnualLeaveBalance> balances, List<AnnualLeaveBalanceHistory> histories);
    }
}
