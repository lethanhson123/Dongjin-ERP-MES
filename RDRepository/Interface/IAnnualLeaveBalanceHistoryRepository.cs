namespace RDRepository.Interface
{
    public interface IAnnualLeaveBalanceHistoryRepository
    {
        Task<List<AnnualLeaveBalanceHistory>> GetByEmployeeCodesAndDateRangeAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime? fromDate,
            DateTime? toDate);
        Task<List<AnnualLeaveBalanceHistory>> GetByEmployeeCodesAndEffectiveYearAsync(
            List<string> employeeCodes,
            long companyId,
            int year);
        Task<List<AnnualLeaveBalanceHistory>> GetByEmployeeCodesAndCompanyAndEffectiveDateBeforeAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime endExclusive);
        Task<Dictionary<string, decimal>> GetManualAdjustmentTotalsAsync(
            List<string> employeeCodes,
            long companyId,
            int year);
        Task<Dictionary<string, decimal>> GetMonthlyLeaveChangeTotalsAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime monthBegin,
            DateTime endExclusive);
        Task<Dictionary<string, (decimal MonthlyAccrualDays, decimal SeniorityAccrualDays, decimal OtherAdjustmentDays)>>
            GetMonthlyLeaveChangeBreakdownsAsync(
                List<string> employeeCodes, long companyId, DateTime monthBegin, DateTime endExclusive);
        Task<List<string>> GetEmployeeCodesWithHistoryAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime? fromDate,
            DateTime? toDate);
        Task<List<AnnualLeaveBalanceHistory>> GetOpeningSnapshotsAsync(
            List<string> employeeCodes,
            long companyId);
    }
}
