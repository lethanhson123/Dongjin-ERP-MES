namespace RDRepository.Implement
{
    public class AnnualLeaveBalanceHistoryRepository : IAnnualLeaveBalanceHistoryRepository
    {
        private readonly RDContext.Context.Context _context;

        public AnnualLeaveBalanceHistoryRepository(RDContext.Context.Context context)
        {
            _context = context;
        }

        public Task<List<AnnualLeaveBalanceHistory>> GetByEmployeeCodesAndDateRangeAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var historyQuery = _context.AnnualLeaveBalanceHistory
                .Where(history => history.CompanyId == companyId
                    && history.EmployeeCode != null
                    && employeeCodes.Contains(history.EmployeeCode));
            if (fromDate.HasValue)
            {
                historyQuery = historyQuery.Where(history => history.CreatedDate >= fromDate.Value.Date);
            }
            if (toDate.HasValue)
            {
                var toDateExclusive = toDate.Value.Date.AddDays(1);
                historyQuery = historyQuery.Where(history => history.CreatedDate < toDateExclusive);
            }
            return historyQuery.OrderByDescending(history => history.CreatedDate).ToListAsync();
        }

        public Task<List<AnnualLeaveBalanceHistory>> GetByEmployeeCodesAndEffectiveYearAsync(
            List<string> employeeCodes,
            long companyId,
            int year)
        {
            var yearStart = new DateTime(year, 1, 1);
            var nextYearStart = yearStart.AddYears(1);

            return _context.AnnualLeaveBalanceHistory
                .AsNoTracking()
                .Where(history => history.CompanyId == companyId
                    && history.EmployeeCode != null
                    && employeeCodes.Contains(history.EmployeeCode)
                    && history.Year == year
                    && history.EffectiveDate >= yearStart
                    && history.EffectiveDate < nextYearStart)
                .ToListAsync();
        }

        public async Task<List<AnnualLeaveBalanceHistory>> GetByEmployeeCodesAndCompanyAndEffectiveDateBeforeAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime endExclusive)
        {
            if (employeeCodes.Count == 0)
            {
                return new List<AnnualLeaveBalanceHistory>();
            }

            // Mốc chốt gần nhất có thể thuộc năm phép trước.
            return await _context.AnnualLeaveBalanceHistory
                .AsNoTracking()
                .Where(history => history.CompanyId == companyId
                    && history.EmployeeCode != null
                    && employeeCodes.Contains(history.EmployeeCode)
                    && history.EffectiveDate < endExclusive)
                .ToListAsync();
        }

        public Task<List<AnnualLeaveBalanceHistory>> GetOpeningSnapshotsAsync(
            List<string> employeeCodes,
            long companyId)
        {
            if (employeeCodes.Count == 0)
                return Task.FromResult(new List<AnnualLeaveBalanceHistory>());

            return _context.AnnualLeaveBalanceHistory
                .AsNoTracking()
                .Where(history => history.CompanyId == companyId
                    && history.EmployeeCode != null
                    && employeeCodes.Contains(history.EmployeeCode)
                    && history.ChangeType == "INITIAL_IMPORT")
                .ToListAsync();
        }

        public async Task<List<string>> GetEmployeeCodesWithHistoryAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            if (employeeCodes.Count == 0)
            {
                return new List<string>();
            }

            var historyQuery = _context.AnnualLeaveBalanceHistory
                .AsNoTracking()
                .Where(history => history.CompanyId == companyId
                    && history.EmployeeCode != null
                    && employeeCodes.Contains(history.EmployeeCode));
            if (fromDate.HasValue)
            {
                historyQuery = historyQuery.Where(history => history.CreatedDate >= fromDate.Value.Date);
            }
            if (toDate.HasValue)
            {
                var toDateExclusive = toDate.Value.Date.AddDays(1);
                historyQuery = historyQuery.Where(history => history.CreatedDate < toDateExclusive);
            }

            return await historyQuery
                .Select(history => history.EmployeeCode!)
                .Distinct()
                .ToListAsync();
        }

        public async Task<Dictionary<string, decimal>> GetManualAdjustmentTotalsAsync(
            List<string> employeeCodes,
            long companyId,
            int year)
        {
            if (employeeCodes.Count == 0 || year <= 0)
            {
                return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            }

            var yearStart = new DateTime(year, 1, 1);
            var nextYearStart = yearStart.AddYears(1);
            var manualAdjustmentTotals = await (
                from history in _context.AnnualLeaveBalanceHistory
                join balance in _context.AnnualLeaveBalance
                     on new { history.EmployeeCode, history.CompanyId, history.Year }
                     equals new { balance.EmployeeCode, balance.CompanyId, balance.Year }
                    into balanceGroup
                from balance in balanceGroup.DefaultIfEmpty()
                 where history.CompanyId == companyId
                     && history.EmployeeCode != null
                    && employeeCodes.Contains(history.EmployeeCode)
                    && history.Year == year
                    && history.ChangeType == "MANUAL_ADJUST"
                    && history.EffectiveDate >= yearStart
                    && history.EffectiveDate < nextYearStart
                    && (balance == null
                        || balance.OpeningDate == null
                        || history.EffectiveDate.Date > balance.OpeningDate.Value.Date)
                group history by history.EmployeeCode into employeeHistory
                select new
                {
                    EmployeeCode = employeeHistory.Key,
                    TotalChangeAmount = employeeHistory.Sum(history => history.ChangeAmount)
                })
                .ToListAsync();

            return manualAdjustmentTotals.ToDictionary(
                total => total.EmployeeCode!,
                total => total.TotalChangeAmount,
                StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Dictionary<string, decimal>> GetMonthlyLeaveChangeTotalsAsync(
            List<string> employeeCodes,
            long companyId,
            DateTime monthBegin,
            DateTime endExclusive)
        {
            var monthlyTotals = await GetMonthlyLeaveChanges(employeeCodes, companyId, monthBegin, endExclusive)
                .Select(employeeHistory => new
                {
                    EmployeeCode = employeeHistory.Key,
                    TotalChangeAmount = employeeHistory.Sum(history => history.ChangeAmount)
                })
                .ToListAsync();

            return monthlyTotals.ToDictionary(
                total => total.EmployeeCode!,
                total => total.TotalChangeAmount,
                StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Dictionary<string, (decimal MonthlyAccrualDays, decimal SeniorityAccrualDays, decimal OtherAdjustmentDays)>>
            GetMonthlyLeaveChangeBreakdownsAsync(
                List<string> employeeCodes, long companyId, DateTime monthBegin, DateTime endExclusive)
        {
            var monthlyChanges = await GetMonthlyLeaveChanges(employeeCodes, companyId, monthBegin, endExclusive)
                .Select(employeeHistory => new
                {
                    EmployeeCode = employeeHistory.Key,
                    MonthlyAccrualDays = employeeHistory.Sum(history =>
                        history.ChangeType == "MONTHLY_ACCRUAL" ? history.ChangeAmount : 0m),
                    SeniorityAccrualDays = employeeHistory.Sum(history =>
                        history.ChangeType == "SENIORITY_ACCRUAL" ? history.ChangeAmount : 0m),
                    OtherAdjustmentDays = employeeHistory.Sum(history =>
                        history.ChangeType == "MANUAL_ADJUST" ? history.ChangeAmount : 0m)
                })
                .ToListAsync();

            return monthlyChanges.ToDictionary(
                change => change.EmployeeCode!,
                change => (change.MonthlyAccrualDays, change.SeniorityAccrualDays, change.OtherAdjustmentDays),
                StringComparer.OrdinalIgnoreCase);
        }

        private IQueryable<IGrouping<string?, AnnualLeaveBalanceHistory>> GetMonthlyLeaveChanges(
            List<string> employeeCodes, long companyId, DateTime monthBegin, DateTime endExclusive)
        {
            // Kỳ báo cáo theo ngày hiệu lực, kể cả khi phát sinh thuộc năm phép khác.
            return _context.AnnualLeaveBalanceHistory
                .Where(history => history.CompanyId == companyId
                    && history.EmployeeCode != null
                    && employeeCodes.Contains(history.EmployeeCode)
                    && (history.ChangeType == "MONTHLY_ACCRUAL"
                        || history.ChangeType == "SENIORITY_ACCRUAL"
                        || history.ChangeType == "MANUAL_ADJUST")
                    && history.EffectiveDate >= monthBegin
                    && history.EffectiveDate < endExclusive)
                .GroupBy(history => history.EmployeeCode);
        }
    }
}
