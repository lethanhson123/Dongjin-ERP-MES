namespace RDRepository.Implement
{
    public class AnnualLeaveBalanceRepository : IAnnualLeaveBalanceRepository
    {
        private readonly RDContext.Context.Context _context;

        public AnnualLeaveBalanceRepository(RDContext.Context.Context context)
        {
            _context = context;
        }

        public Task<List<AnnualLeaveBalance>> GetByEmployeeCodesAsync(List<string> employeeCodes, long companyId, int year)
        {
            return _context.AnnualLeaveBalance
                .Where(balance => balance.CompanyId == companyId
                    && employeeCodes.Contains(balance.EmployeeCode!)
                    && balance.Year == year)
                .ToListAsync();
        }

        public async Task<List<string>> GetEmployeeCodesWithBalanceAsync(List<string> employeeCodes, long companyId, int year)
        {
            if (employeeCodes.Count == 0 || year <= 0)
            {
                return new List<string>();
            }

            return await _context.AnnualLeaveBalance
                .AsNoTracking()
                .Where(balance => balance.CompanyId == companyId
                    && balance.Year == year
                    && balance.EmployeeCode != null
                    && employeeCodes.Contains(balance.EmployeeCode))
                .Select(balance => balance.EmployeeCode!)
                .Distinct()
                .ToListAsync();
        }

        public Task<AnnualLeaveBalance?> GetByEmployeeCodeAndYearAsync(string employeeCode, long companyId, int year)
        {
            return _context.AnnualLeaveBalance.FirstOrDefaultAsync(balance =>
                balance.CompanyId == companyId && balance.EmployeeCode == employeeCode && balance.Year == year);
        }

        public async Task SaveBalancesAndHistoryAsync(
            List<AnnualLeaveBalance> balances,
            List<AnnualLeaveBalanceHistory> histories)
        {
            foreach (var balance in balances)
            {
                var existingBalance = await _context.AnnualLeaveBalance.FirstOrDefaultAsync(item =>
                    item.CompanyId == balance.CompanyId
                    && item.EmployeeCode == balance.EmployeeCode
                    && item.Year == balance.Year);

                if (existingBalance == null)
                {
                    await _context.AnnualLeaveBalance.AddAsync(balance);
                }
                else
                {
                    existingBalance.OpeningBalance = balance.OpeningBalance;
                    existingBalance.OpeningDate = balance.OpeningDate;
                    existingBalance.CurrentBalance = balance.CurrentBalance;
                    existingBalance.UpdatedDate = balance.UpdatedDate;
                    existingBalance.UpdatedBy = balance.UpdatedBy;
                }
            }

            var createdDate = DateTime.Now;
            foreach (var history in histories)
            {
                history.CreatedDate = createdDate;
            }

            await _context.AnnualLeaveBalanceHistory.AddRangeAsync(histories);
            await _context.SaveChangesAsync();
        }
    }
}
