namespace RDService.Implement
{
    public class AnnualLeaveBalanceService : IAnnualLeaveBalanceService
    {
        private const int QueryChunkSize = 500;
        private static readonly SemaphoreSlim SyncLock = new(1, 1);
        private readonly IAnnualLeaveBalanceRepository _balanceRepository;
        private readonly IAnnualLeaveBalanceFileRepository _fileRepository;
        private readonly IAnnualLeaveBalanceHistoryRepository _historyRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAnnualLeaveRequestRepository _requestRepository;
        private readonly IAnnualLeaveDetailsRepository _detailsRepository;
        private readonly IAnnualLeaveWorkerDetailRepository _workerDetailRepository;
        private readonly IAnnualLeaveTypeService _annualLeaveTypeService;
        private readonly IHrmDepartmentDisplayService _hrmDepartmentDisplayService;

        public AnnualLeaveBalanceService(
            IAnnualLeaveBalanceRepository balanceRepository,
            IAnnualLeaveBalanceFileRepository fileRepository,
            IAnnualLeaveBalanceHistoryRepository historyRepository,
            IMembershipRepository membershipRepository,
            IAnnualLeaveRequestRepository requestRepository,
            IAnnualLeaveDetailsRepository detailsRepository,
            IAnnualLeaveWorkerDetailRepository workerDetailRepository,
            IAnnualLeaveTypeService annualLeaveTypeService,
            IHrmDepartmentDisplayService hrmDepartmentDisplayService)
        {
            _balanceRepository = balanceRepository;
            _fileRepository = fileRepository;
            _historyRepository = historyRepository;
            _membershipRepository = membershipRepository;
            _requestRepository = requestRepository;
            _detailsRepository = detailsRepository;
            _workerDetailRepository = workerDetailRepository;
            _annualLeaveTypeService = annualLeaveTypeService;
            _hrmDepartmentDisplayService = hrmDepartmentDisplayService;
        }

        public async Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(AnnualLeaveBalanceFilter filter)
        {
            if (filter.CompanyID <= 0 || filter.Year <= 0)
            {
                return new List<AnnualLeaveDepartmentOptionDto>();
            }

            var employeeDepartments = await BuildEmployeeScopeQuery(filter, includeColumnFilters: false)
                .Where(membership => membership.CategoryHRMPhongBanID > 0)
                .Select(membership => new
                {
                    membership.UserName,
                    DepartmentId = membership.CategoryHRMPhongBanID!.Value,
                    DepartmentName = membership.CategoryHRMPhongBanName ?? string.Empty
                })
                .ToListAsync();
            var options = employeeDepartments
                .Where(item => !string.IsNullOrWhiteSpace(item.UserName))
                .GroupBy(item => item.DepartmentId)
                .Select(group => new AnnualLeaveDepartmentOptionDto
                {
                    Id = group.Key,
                    Name = group.First().DepartmentName
                })
                .OrderBy(option => option.Name)
                .ToList();
            await ApplyLocalizedDepartmentOptionsAsync(options, filter.Language);
            return options;
        }

        public async Task<BaseResult<AnnualLeaveBalanceEmployeeOptionDto>> GetEmployeeOptionsAsync(
            AnnualLeaveBalanceEmployeeOptionsFilter filter)
        {
            var result = new BaseResult<AnnualLeaveBalanceEmployeeOptionDto>();
            if (filter.CompanyID <= 0)
            {
                return result;
            }

            var employeeQuery = BuildEmployeeScopeQuery(filter, includeColumnFilters: false)
                .Where(employee => employee.UserName != null && employee.UserName != string.Empty);
            var departmentIds = filter.GetEffectiveDepartmentIds();
            if (departmentIds.Count > 0)
            {
                employeeQuery = employeeQuery.Where(employee =>
                    employee.CategoryHRMPhongBanID.HasValue
                    && departmentIds.Contains(employee.CategoryHRMPhongBanID.Value));
            }
            var canonicalMemberships = employeeQuery
                .GroupBy(employee => employee.UserName!)
                .Select(group => new { EmployeeCode = group.Key, MembershipId = group.Min(employee => employee.ID) });
            var optionsQuery =
                from employee in employeeQuery
                join canonicalMembership in canonicalMemberships
                    on new { EmployeeCode = employee.UserName!, employee.ID }
                    equals new { canonicalMembership.EmployeeCode, ID = canonicalMembership.MembershipId }
                select new AnnualLeaveBalanceEmployeeOptionDto
                {
                    EmployeeCode = employee.UserName!,
                    EmployeeName = employee.Name
                };
            var searchText = filter.EmployeeSearchString?.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                optionsQuery = optionsQuery.Where(option =>
                    option.EmployeeCode.Contains(searchText)
                    || (option.EmployeeName != null && option.EmployeeName.Contains(searchText)));
            }

            result.Count = await optionsQuery.CountAsync();
            var pageSize = filter.PageSize <= 0 ? 20 : Math.Min(filter.PageSize, 100);
            var pageOffset = (int)Math.Min((long)Math.Max(0, filter.PageIndex) * pageSize, int.MaxValue);
            result.List = await optionsQuery.OrderBy(option => option.EmployeeCode)
                .Skip(pageOffset).Take(pageSize).ToListAsync();
            return result;
        }

        private async Task ApplyLocalizedDepartmentOptionsAsync(
            List<AnnualLeaveDepartmentOptionDto> options,
            string? language)
        {
            if (options.Count == 0)
            {
                return;
            }

            var namesById = await _hrmDepartmentDisplayService
                .GetHrmNamesByIdsAsync(options.Select(option => option.Id));
            foreach (var option in options)
            {
                namesById.TryGetValue(option.Id ?? 0, out var names);
                option.LocalizedName = _hrmDepartmentDisplayService.ResolveDisplayName(
                    names, language, option.Name);
            }
        }

        private async Task ApplyLocalizedDepartmentNamesAsync(
            List<AnnualLeaveBalanceDto> rows,
            string? language)
        {
            if (rows.Count == 0)
            {
                return;
            }

            var namesById = await _hrmDepartmentDisplayService
                .GetHrmNamesByIdsAsync(rows.Select(row => row.DepartmentId));
            foreach (var row in rows)
            {
                namesById.TryGetValue(row.DepartmentId ?? 0, out var names);
                row.LocalizedDepartmentName = _hrmDepartmentDisplayService.ResolveDisplayName(
                    names, language, row.DepartmentName);
            }
        }

        public async Task<BaseResult<AnnualLeaveBalanceDto>> GetPagedListAsync(AnnualLeaveBalanceFilter filter)
        {
            var result = new BaseResult<AnnualLeaveBalanceDto>();
            var employees = await GetFilteredEmployeesAsync(filter);
            var balances = await GetBalancesByEmployeeCodesAsync(
                employees.Select(employee => employee.UserName!).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
                filter.CompanyID,
                filter.Year);
            var balanceByEmployeeCode = balances.ToDictionary(
                balance => balance.EmployeeCode ?? string.Empty,
                StringComparer.OrdinalIgnoreCase);

            var employeeRows = employees.Select(employee =>
            {
                balanceByEmployeeCode.TryGetValue(employee.UserName ?? string.Empty, out var balance);
                return new AnnualLeaveBalanceDto
                {
                    MembershipId = employee.ID,
                    EmployeeCode = employee.UserName ?? string.Empty,
                    EmployeeName = employee.Name,
                    DepartmentName = employee.CategoryHRMPhongBanName,
                    DepartmentId = employee.CategoryHRMPhongBanID,
                    OpeningBalance = balance?.OpeningBalance ?? 0,
                    OpeningDate = balance?.OpeningDate,
                    CurrentBalance = balance?.CurrentBalance ?? 0,
                    UpdatedDate = balance?.UpdatedDate,
                    UpdatedBy = balance?.UpdatedBy
                };
            }).ToList();

            var descending = string.Equals(filter.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            employeeRows = filter.SortBy?.ToLowerInvariant() switch
            {
                "employeename" => descending
                    ? employeeRows.OrderByDescending(row => row.EmployeeName).ThenBy(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.EmployeeName).ThenBy(row => row.EmployeeCode).ToList(),
                "departmentname" => descending
                    ? employeeRows.OrderByDescending(row => row.DepartmentName).ThenBy(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.DepartmentName).ThenBy(row => row.EmployeeCode).ToList(),
                "openingdate" => descending
                    ? employeeRows.OrderByDescending(row => row.OpeningDate).ThenBy(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.OpeningDate).ThenBy(row => row.EmployeeCode).ToList(),
                "openingbalance" => descending
                    ? employeeRows.OrderByDescending(row => row.OpeningBalance).ThenBy(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.OpeningBalance).ThenBy(row => row.EmployeeCode).ToList(),
                "currentbalance" or "balance" => descending
                    ? employeeRows.OrderByDescending(row => row.CurrentBalance).ThenBy(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.CurrentBalance).ThenBy(row => row.EmployeeCode).ToList(),
                "updateddate" => descending
                    ? employeeRows.OrderByDescending(row => row.UpdatedDate).ThenBy(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.UpdatedDate).ThenBy(row => row.EmployeeCode).ToList(),
                "updatedby" => descending
                    ? employeeRows.OrderByDescending(row => row.UpdatedBy).ThenBy(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.UpdatedBy).ThenBy(row => row.EmployeeCode).ToList(),
                _ => descending
                    ? employeeRows.OrderByDescending(row => row.EmployeeCode).ToList()
                    : employeeRows.OrderBy(row => row.EmployeeCode).ToList()
            };

            result.Count = employeeRows.Count;
            var pageIndex = Math.Max(0, filter.PageIndex);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            result.List = employeeRows.Skip(pageIndex * pageSize).Take(pageSize).ToList();
            await ApplyLocalizedDepartmentNamesAsync(result.List, filter.Language);
            return result;
        }

        public async Task<BaseResult<AnnualLeaveBalanceSyncResultDto>> SyncBalanceAsync(
            AnnualLeaveBalanceSyncFilter filter,
            long updatedByMembershipId)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SyncBalanceAsync: Year={filter.Year}, CompanyID={filter.CompanyID}, EmployeeCode={filter.EmployeeCode ?? "ALL"}");
            await SyncLock.WaitAsync();
            try
            {
                return await SyncBalanceCoreAsync(filter, updatedByMembershipId);
            }
            finally
            {
                SyncLock.Release();
            }
        }

        private async Task<BaseResult<AnnualLeaveBalanceSyncResultDto>> SyncBalanceCoreAsync(
            AnnualLeaveBalanceSyncFilter filter,
            long updatedByMembershipId)
        {
            var result = new BaseResult<AnnualLeaveBalanceSyncResultDto>
            {
                BaseModel = new AnnualLeaveBalanceSyncResultDto()
            };
            var syncData = await BuildAccrualCandidatesAsync(filter, updatedByMembershipId);
            result.BaseModel.TotalEmployeesSynced = syncData.TotalEmployeesSynced;
            result.BaseModel.MonthlyAccrualsAdded = syncData.Candidates.Count(history =>
                history.ChangeType == "MONTHLY_ACCRUAL");
            result.BaseModel.SeniorityAccrualsAdded = syncData.Candidates.Count(history =>
                history.ChangeType == "SENIORITY_ACCRUAL");

            if (syncData.Errors.Count > 0)
            {
                result.StatusCode = 400;
                result.Message = string.Join(" ", syncData.Errors);
                result.BaseModel.Errors.AddRange(syncData.Errors);
                return result;
            }

            await _balanceRepository.SaveBalancesAndHistoryAsync(syncData.Balances, syncData.Candidates);
            return result;
        }

        private async Task<(
            int TotalEmployeesSynced,
            List<AnnualLeaveBalanceHistory> Candidates,
            List<AnnualLeaveBalance> Balances,
            List<string> Errors)> BuildAccrualCandidatesAsync(
            AnnualLeaveBalanceSyncFilter filter,
            long updatedByMembershipId)
        {
            var candidates = new List<AnnualLeaveBalanceHistory>();
            var balancesToSave = new List<AnnualLeaveBalance>();
            var errors = new List<string>();
            if (filter.Year < 1 || filter.Year >= DateTime.MaxValue.Year || filter.CompanyID <= 0)
            {
                errors.Add("Năm và công ty cần đồng bộ không hợp lệ.");
                return (0, candidates, balancesToSave, errors);
            }

            var updatedBy = updatedByMembershipId <= 0
                ? "SYSTEM"
                : await GetUpdatedByEmployeeCodeAsync(updatedByMembershipId);
            if (updatedBy == null)
            {
                errors.Add("Không xác định được mã nhân viên của người thao tác.");
                return (0, candidates, balancesToSave, errors);
            }

            var employeeQuery = _membershipRepository.GetByCondition(employee =>
                employee.CompanyID == filter.CompanyID
                && employee.Active == true
                && employee.UserName != null);
            var employeeCode = filter.EmployeeCode?.Trim();
            if (!string.IsNullOrWhiteSpace(employeeCode))
            {
                employeeQuery = employeeQuery.Where(employee => employee.UserName == employeeCode);
            }

            var rawEmployees = await employeeQuery
                .OrderBy(employee => employee.UserName)
                .ThenBy(employee => employee.ID)
                .ToListAsync();
            var today = DateTime.Today;
            var employees = rawEmployees
                .Where(employee => !string.IsNullOrWhiteSpace(employee.UserName))
                .GroupBy(employee => employee.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .ToList();
            var employmentStartByEmployeeCode = rawEmployees
                .Where(employee => !string.IsNullOrWhiteSpace(employee.UserName)
                    && AnnualLeaveSeniorityAccrualCalculator.IsValidEmploymentStartDate(employee.NgayVaoLam, today))
                .GroupBy(employee => employee.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First().NgayVaoLam, StringComparer.OrdinalIgnoreCase);
            var employeeCodes = employees
                .Select(employee => employee.UserName!.Trim())
                .ToList();
            if (employeeCodes.Count == 0)
            {
                return (0, candidates, balancesToSave, errors);
            }

            var yearStart = new DateTime(filter.Year, 1, 1);
            var eligibleMonthEnds = AnnualLeaveMonthlyAccrualCalculator
                .GetEligibleMonthEnds(filter.Year, today)
                .ToArray();
            var yearHistories = new List<AnnualLeaveBalanceHistory>();
            var balances = new List<AnnualLeaveBalance>();

            foreach (var employeeCodeChunk in employeeCodes.Chunk(QueryChunkSize))
            {
                var codesForQuery = employeeCodeChunk.ToList();
                yearHistories.AddRange(await _historyRepository.GetByEmployeeCodesAndEffectiveYearAsync(
                    codesForQuery, filter.CompanyID, filter.Year));
                balances.AddRange(await _balanceRepository.GetByEmployeeCodesAsync(codesForQuery, filter.CompanyID, filter.Year));
            }

            var balanceByEmployeeCode = balances.ToDictionary(
                balance => balance.EmployeeCode ?? string.Empty,
                StringComparer.OrdinalIgnoreCase);
            var usedLeaveDaysByEmployee = await GetUsedLeaveDaysAfterOpeningAsync(
                employees,
                employeeCodes,
                balanceByEmployeeCode,
                filter.CompanyID,
                filter.Year,
                yearStart);
            foreach (var employee in employees)
            {
                var currentEmployeeCode = employee.UserName?.Trim();
                if (string.IsNullOrWhiteSpace(currentEmployeeCode))
                {
                    continue;
                }

                balanceByEmployeeCode.TryGetValue(currentEmployeeCode, out var balance);
                var employeeHistories = yearHistories
                    .Where(history => string.Equals(
                        history.EmployeeCode,
                        currentEmployeeCode,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var seniorityAccrual = AnnualLeaveSeniorityAccrualCalculator.Calculate(
                    employmentStartByEmployeeCode.GetValueOrDefault(currentEmployeeCode), filter.Year, today);
                var hasSeniorityAccrual = employeeHistories.Any(history =>
                    history.ChangeType == "SENIORITY_ACCRUAL");
                var openingDate = balance?.OpeningDate?.Date;
                if (seniorityAccrual.Days > 0 && !hasSeniorityAccrual)
                {
                    candidates.Add(new AnnualLeaveBalanceHistory
                    {
                        EmployeeCode = currentEmployeeCode,
                        CompanyId = filter.CompanyID,
                        Year = filter.Year,
                        ChangeType = "SENIORITY_ACCRUAL",
                        ChangeAmount = seniorityAccrual.Days,
                        EffectiveDate = seniorityAccrual.EffectiveDate,
                        Reason = $"Cấp phép thâm niên năm {filter.Year}",
                        CreatedBy = updatedBy
                    });
                }

                var recordedMonthlyAccrualMonths = employeeHistories
                    .Where(history => history.ChangeType == "MONTHLY_ACCRUAL")
                    .Select(history => history.EffectiveDate.Month)
                    .ToHashSet();

                foreach (var monthEnd in eligibleMonthEnds)
                {
                    if (recordedMonthlyAccrualMonths.Contains(monthEnd.Month)
                        || (openingDate.HasValue && monthEnd <= openingDate.Value))
                    {
                        continue;
                    }

                    candidates.Add(new AnnualLeaveBalanceHistory
                    {
                        EmployeeCode = currentEmployeeCode,
                        CompanyId = filter.CompanyID,
                        Year = filter.Year,
                        ChangeType = "MONTHLY_ACCRUAL",
                        ChangeAmount = 1m,
                        OldBalance = 0,
                        NewBalance = 0,
                        EffectiveDate = AnnualLeaveMonthlyAccrualCalculator.GetRecordedDate(filter.Year, monthEnd.Month),
                        Reason = $"Cấp phép tháng {monthEnd.Month}/{filter.Year}",
                        CreatedBy = updatedBy
                    });
                }

                var employeeCandidates = candidates
                    .Where(candidate => string.Equals(
                        candidate.EmployeeCode,
                        currentEmployeeCode,
                        StringComparison.OrdinalIgnoreCase))
                    .OrderBy(candidate => candidate.EffectiveDate)
                    .ToList();
                var employeeTransactionsAfterOpening = employeeHistories
                    .Where(history => !IsOpeningBalanceHistory(history.ChangeType))
                    .Where(history => history.ChangeType == "SENIORITY_ACCRUAL"
                        || !openingDate.HasValue
                        || (history.ChangeType == "MONTHLY_ACCRUAL"
                            ? AnnualLeaveMonthlyAccrualCalculator.GetMonthEnd(history.Year, history.EffectiveDate.Month)
                            : history.EffectiveDate.Date) > openingDate.Value)
                    .ToList();
                var currentBalance = balance?.OpeningBalance ?? 0;
                var balanceTransactions = employeeTransactionsAfterOpening
                    .Select(history => (History: history, IsCandidate: false))
                    .Concat(employeeCandidates.Select(history => (History: history, IsCandidate: true)))
                    .OrderBy(transaction => transaction.History.EffectiveDate)
                    .ThenBy(transaction => transaction.IsCandidate ? 1 : 0)
                    .ThenBy(transaction => transaction.History.Id)
                    .ToList();
                foreach (var transaction in balanceTransactions)
                {
                    if (transaction.IsCandidate)
                    {
                        transaction.History.OldBalance = currentBalance;
                        transaction.History.NewBalance = currentBalance + transaction.History.ChangeAmount;
                        currentBalance = transaction.History.NewBalance;
                        continue;
                    }

                    currentBalance += transaction.History.ChangeAmount;
                }
                currentBalance -= usedLeaveDaysByEmployee.GetValueOrDefault(currentEmployeeCode);

                var now = DateTime.Now;
                var updatedBalance = new AnnualLeaveBalance
                {
                    EmployeeCode = currentEmployeeCode,
                    CompanyId = filter.CompanyID,
                    Year = filter.Year,
                    OpeningBalance = balance?.OpeningBalance ?? 0,
                    OpeningDate = balance?.OpeningDate,
                    CurrentBalance = currentBalance,
                    CreatedDate = balance?.CreatedDate ?? now,
                    CreatedBy = balance?.CreatedBy ?? updatedBy,
                    UpdatedDate = now,
                    UpdatedBy = updatedBy
                };

                if (balance == null
                    || balance.OpeningBalance != updatedBalance.OpeningBalance
                    || balance.OpeningDate != updatedBalance.OpeningDate
                    || balance.CurrentBalance != updatedBalance.CurrentBalance)
                {
                    balancesToSave.Add(updatedBalance);
                }
            }

            return (employees.Count, candidates, balancesToSave, errors);
        }

        private async Task<Dictionary<string, decimal>> GetUsedLeaveDaysAfterOpeningAsync(
            List<Membership> employees,
            List<string> employeeCodes,
            Dictionary<string, AnnualLeaveBalance> balanceByEmployeeCode,
            long companyId,
            int year,
            DateTime yearStart)
        {
            var usedDaysByEmployeeCode = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var leaveTypeResult = await _annualLeaveTypeService.GetByLeaveTypeAsync();
            var deductibleLeaveTypes = (leaveTypeResult.List ?? new List<AnnualLeaveTypeItem>())
                .Where(leaveType => leaveType.IsDeduct)
                .Select(leaveType => leaveType.Code)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (deductibleLeaveTypes.Count == 0)
            {
                return usedDaysByEmployeeCode;
            }

            var openingDateByEmployeeCode = employeeCodes
                .ToDictionary(
                    employeeCode => employeeCode,
                    employeeCode => balanceByEmployeeCode.TryGetValue(employeeCode, out var balance)
                        ? balance.OpeningDate?.Date
                        : null,
                    StringComparer.OrdinalIgnoreCase);

            var yearEnd = yearStart.AddYears(1).AddDays(-1);
            foreach (var employeeCodeChunk in employeeCodes.Chunk(QueryChunkSize))
            {
                var approvedRequests = await _requestRepository.GetByCondition(request =>
                        employeeCodeChunk.Contains(request.EmployeeCode!)
                        && request.Year == year
                        && request.Status == "Approved"
                        && request.IsDeleted == 0)
                    .Select(request => new { request.Id, request.EmployeeCode })
                    .ToListAsync();
                var employeeCodeByRequestId = approvedRequests.ToDictionary(
                    request => request.Id,
                    request => request.EmployeeCode ?? string.Empty);

                foreach (var requestIdChunk in employeeCodeByRequestId.Keys.Chunk(QueryChunkSize))
                {
                    var leaveDetails = await _detailsRepository.GetByCondition(detail =>
                            requestIdChunk.Contains(detail.AnnualLeaveRequestId ?? 0)
                            && deductibleLeaveTypes.Contains(detail.LeaveType ?? string.Empty)
                            && detail.FromDate != null
                            && detail.ToDate != null)
                        .Select(detail => new
                        {
                            RequestId = detail.AnnualLeaveRequestId ?? 0,
                            FromDate = detail.FromDate!.Value,
                            ToDate = detail.ToDate!.Value,
                            LeaveDays = detail.LeaveDays ?? 0
                        })
                        .ToListAsync();

                    foreach (var detail in leaveDetails)
                    {
                        if (!employeeCodeByRequestId.TryGetValue(detail.RequestId, out var employeeCode))
                        {
                            continue;
                        }

                        var leaveStart = detail.FromDate.Date;
                        var leaveEnd = detail.ToDate.Date;
                        if (leaveEnd < leaveStart)
                        {
                            continue;
                        }

                        var openingDate = openingDateByEmployeeCode.GetValueOrDefault(employeeCode);
                        var firstEligibleDate = openingDate.HasValue
                            ? openingDate.Value.AddDays(1)
                            : yearStart;
                        if (firstEligibleDate < yearStart)
                        {
                            firstEligibleDate = yearStart;
                        }

                        var countFrom = leaveStart > firstEligibleDate ? leaveStart : firstEligibleDate;
                        var countTo = leaveEnd < yearEnd ? leaveEnd : yearEnd;
                        if (countFrom > countTo)
                        {
                            continue;
                        }

                        var fullCalendarDays = (leaveEnd - leaveStart).Days + 1;
                        var countedCalendarDays = (countTo - countFrom).Days + 1;
                        var eligibleLeaveDays = detail.LeaveDays * countedCalendarDays / fullCalendarDays;
                        usedDaysByEmployeeCode[employeeCode] =
                            usedDaysByEmployeeCode.GetValueOrDefault(employeeCode) + eligibleLeaveDays;
                    }
                }
            }

            await AddWorkerUsedLeaveDaysAfterOpeningAsync(
                employeeCodes,
                openingDateByEmployeeCode,
                usedDaysByEmployeeCode,
                companyId,
                yearStart,
                yearEnd,
                deductibleLeaveTypes);

            return usedDaysByEmployeeCode;
        }

        private async Task AddWorkerUsedLeaveDaysAfterOpeningAsync(
            List<string> employeeCodes,
            Dictionary<string, DateTime?> openingDateByEmployeeCode,
            Dictionary<string, decimal> usedDaysByEmployeeCode,
            long companyId,
            DateTime yearStart,
            DateTime yearEnd,
            HashSet<string> deductibleLeaveTypes)
        {
            var employeeCodesSet = employeeCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (employeeCodesSet.Count == 0 || deductibleLeaveTypes.Count == 0)
            {
                return;
            }

            var workerDetails = await _workerDetailRepository.GetApprovedByCompanyAndDateRangeAsync(
                companyId,
                yearStart,
                yearEnd.AddDays(1),
                deductibleLeaveTypes.ToList());

            foreach (var detail in workerDetails)
            {
                if (!detail.LeaveDays.HasValue || string.IsNullOrWhiteSpace(detail.EmployeeCode))
                {
                    continue;
                }

                var employeeCode = detail.EmployeeCode.Trim();
                if (!employeeCodesSet.Contains(employeeCode))
                {
                    continue;
                }

                var leaveStart = detail.FromDate!.Value.Date;
                var leaveEnd = detail.ToDate!.Value.Date;
                if (leaveEnd < leaveStart)
                {
                    continue;
                }

                var openingDate = openingDateByEmployeeCode.GetValueOrDefault(employeeCode);
                var firstCountedDate = openingDate.HasValue
                    ? openingDate.Value.AddDays(1)
                    : yearStart;
                if (firstCountedDate < yearStart)
                {
                    firstCountedDate = yearStart;
                }

                var countFrom = leaveStart > firstCountedDate ? leaveStart : firstCountedDate;
                var countTo = leaveEnd < yearEnd ? leaveEnd : yearEnd;
                if (countFrom > countTo)
                {
                    continue;
                }

                var fullCalendarDays = (leaveEnd - leaveStart).Days + 1;
                var countedCalendarDays = (countTo - countFrom).Days + 1;
                var countedLeaveDays = detail.LeaveDays.Value * countedCalendarDays / fullCalendarDays;
                usedDaysByEmployeeCode[employeeCode] =
                    usedDaysByEmployeeCode.GetValueOrDefault(employeeCode) + countedLeaveDays;
            }
        }

        private static bool IsOpeningBalanceHistory(string? changeType)
        {
            return changeType == "INITIAL_IMPORT" || changeType == "OPENING_BALANCE";
        }

        public async Task<BaseResult<AnnualLeaveBalanceDto>> AdjustSingleAsync(
            AnnualLeaveBalanceAdjustDto request,
            long updatedByMembershipId)
        {
            var result = new BaseResult<AnnualLeaveBalanceDto>();
            var isAddition = string.Equals(request.AdjustmentType, "ADD", StringComparison.OrdinalIgnoreCase);
            var isSubtraction = string.Equals(request.AdjustmentType, "SUB", StringComparison.OrdinalIgnoreCase);
            if (request.CompanyID <= 0
                || string.IsNullOrWhiteSpace(request.EmployeeCode)
                || request.Year < 1
                || request.Amount <= 0
                || (!isAddition && !isSubtraction))
            {
                result.StatusCode = 400;
                result.Message = "Công ty, mã nhân viên, năm, loại điều chỉnh và số ngày điều chỉnh hợp lệ là bắt buộc.";
                return result;
            }
            var employeeCode = request.EmployeeCode.Trim();

            var membership = await _membershipRepository.GetByCondition(employee =>
                    employee.CompanyID == request.CompanyID
                    && employee.UserName == employeeCode
                    && employee.Active == true)
                .OrderBy(employee => employee.ID)
                .FirstOrDefaultAsync();
            if (membership == null)
            {
                result.StatusCode = 400;
                result.Message = "Không tìm thấy nhân viên đang hoạt động trong công ty đã chọn.";
                return result;
            }

            var updatedBy = await GetUpdatedByEmployeeCodeAsync(updatedByMembershipId);
            if (updatedBy == null)
            {
                result.StatusCode = 401;
                result.Message = "Không xác định được mã nhân viên của người thao tác.";
                return result;
            }

            var now = DateTime.Now;
            var existingBalance = await _balanceRepository.GetByEmployeeCodeAndYearAsync(
                employeeCode, request.CompanyID, request.Year);
            var oldBalance = existingBalance?.CurrentBalance ?? 0;
            var changeAmount = isAddition ? request.Amount : -request.Amount;
            var newBalance = oldBalance + changeAmount;

            var updatedBalance = new AnnualLeaveBalance
            {
                EmployeeCode = employeeCode,
                CompanyId = request.CompanyID,
                Year = request.Year,
                OpeningBalance = existingBalance?.OpeningBalance ?? 0,
                OpeningDate = existingBalance?.OpeningDate,
                CurrentBalance = newBalance,
                CreatedDate = existingBalance?.CreatedDate ?? now,
                CreatedBy = existingBalance?.CreatedBy ?? updatedBy,
                UpdatedDate = now,
                UpdatedBy = updatedBy
            };
            var history = CreateHistory(employeeCode, request.CompanyID, request.Year, "MANUAL_ADJUST", oldBalance, newBalance, request.Reason, updatedBy, now);

            await _balanceRepository.SaveBalancesAndHistoryAsync(
                new List<AnnualLeaveBalance> { updatedBalance },
                new List<AnnualLeaveBalanceHistory> { history });
            result.List = new List<AnnualLeaveBalanceDto>
            {
                new()
                {
                    MembershipId = membership.ID,
                    EmployeeCode = employeeCode,
                    EmployeeName = membership.Name,
                    DepartmentName = membership.CategoryHRMPhongBanName,
                    DepartmentId = membership.CategoryHRMPhongBanID,
                    OpeningBalance = updatedBalance.OpeningBalance,
                    OpeningDate = updatedBalance.OpeningDate,
                    CurrentBalance = newBalance,
                    UpdatedDate = now,
                    UpdatedBy = updatedBy
                }
            };
            result.Count = 1;
            return result;
        }

        public async Task<AnnualLeaveBalanceFileDto> DownloadTemplateAsync(AnnualLeaveBalanceFilter filter)
        {
            var employees = await GetFilteredEmployeesAsync(filter);
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Annual Leave Balance");
            worksheet.Cells[1, 1].Value = "Employee Code";
            worksheet.Cells[1, 2].Value = "Employee Name";
            worksheet.Cells[1, 3].Value = "Opening Balance";
            for (var index = 0; index < employees.Count; index++)
            {
                worksheet.Cells[index + 2, 1].Value = employees[index].UserName;
                worksheet.Cells[index + 2, 2].Value = employees[index].Name;
            }
            worksheet.Cells[worksheet.Dimension?.Address ?? "A1:C1"].AutoFitColumns();
            return new AnnualLeaveBalanceFileDto
            {
                Content = package.GetAsByteArray(),
                FileName = "AnnualLeaveBalance_Template.xlsx"
            };
        }

        public async Task<string> SaveUploadedFileAsync(
            Stream fileStream,
            string fileName,
            string webRootPath,
            string webRootUrl,
            long companyId,
            long uploadedByMembershipId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentException("Công ty áp dụng không hợp lệ.");
            }

            var originalName = Path.GetFileName(fileName.Replace('\\', '/'));
            if (string.IsNullOrWhiteSpace(originalName) || originalName.Length > 255 || originalName.Any(char.IsControl))
            {
                throw new ArgumentException("Tên file Excel không hợp lệ hoặc vượt quá 255 ký tự.");
            }

            var uploadedBy = await GetUpdatedByEmployeeCodeAsync(uploadedByMembershipId);
            if (uploadedBy == null)
            {
                throw new ArgumentException("Không xác định được mã nhân viên của người thao tác.");
            }
            if (uploadedBy.Length > 20)
            {
                throw new ArgumentException("Mã nhân viên upload vượt quá 20 ký tự.");
            }

            var storedName = $"{Guid.NewGuid():N}.xlsx";
            var relativePath = $"uploads/AnnualLeaveBalance/{storedName}";
            var physicalPath = Path.Combine(webRootPath, relativePath);
            var fileUrl = $"{webRootUrl.TrimEnd('/')}/{relativePath}";
            if (fileUrl.Length > 2048)
            {
                throw new ArgumentException("URL lưu file Excel vượt quá 2048 ký tự.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(physicalPath)!);
            var output = new FileStream(physicalPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            long fileSize;
            try
            {
                await using (output)
                {
                    await fileStream.CopyToAsync(output);
                    fileSize = output.Length;
                }
            }
            catch
            {
                try
                {
                    File.Delete(physicalPath);
                }
                catch (Exception exception)
                {
                    Console.WriteLine($"Không dọn được file chốt tồn ghi dở {storedName}: {exception.Message}");
                }

                throw;
            }

            // Giữ file đã ghi xong nếu chưa xác nhận được kết quả lưu metadata.
            await _fileRepository.AddAsync(new AnnualLeaveBalanceFile
            {
                CompanyId = companyId,
                OriginalFileName = originalName,
                StoredFileName = storedName,
                FilePath = relativePath,
                FileUrl = fileUrl,
                FileSize = fileSize,
                UploadedByEmployeeCode = uploadedBy,
                UploadedByMembershipId = uploadedByMembershipId,
                UploadedDate = DateTime.Now
            });

            return physicalPath;
        }

        public async Task<AnnualLeaveBalanceImportResultDto> ImportExcelAsync(
            Stream fileStream,
            long companyId,
            int year,
            DateTime openingDate,
            string? reason,
            long updatedByMembershipId)
        {
            var result = new AnnualLeaveBalanceImportResultDto();
            if (companyId <= 0)
            {
                result.Errors.Add("Công ty áp dụng không hợp lệ.");
                return result;
            }
            if (year < 1)
            {
                result.Errors.Add("Năm áp dụng không hợp lệ.");
                return result;
            }

            var updatedBy = await GetUpdatedByEmployeeCodeAsync(updatedByMembershipId);
            if (updatedBy == null)
            {
                result.Errors.Add("Không xác định được mã nhân viên của người thao tác.");
                return result;
            }

            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();
            if (worksheet?.Dimension == null || worksheet.Dimension.End.Row < 2)
            {
                result.Errors.Add("File Excel không có dữ liệu.");
                return result;
            }

            var importedRows = new List<(int RowNumber, string EmployeeCode, decimal Balance)>();
            var seenEmployeeCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var rowNumber = 2; rowNumber <= worksheet.Dimension.End.Row; rowNumber++)
            {
                var employeeCode = worksheet.Cells[rowNumber, 1].Text.Trim();
                var balanceText = worksheet.Cells[rowNumber, 3].Text.Trim();
                if (string.IsNullOrWhiteSpace(employeeCode) && string.IsNullOrWhiteSpace(balanceText))
                {
                    continue;
                }
                if (string.IsNullOrWhiteSpace(employeeCode))
                {
                    result.Errors.Add($"Dòng {rowNumber}: thiếu mã nhân viên.");
                    continue;
                }
                if (!decimal.TryParse(balanceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var balance)
                    && !decimal.TryParse(balanceText, NumberStyles.Number, CultureInfo.CurrentCulture, out balance))
                {
                    result.Errors.Add($"Dòng {rowNumber}: số dư không phải số hợp lệ.");
                    continue;
                }
                if (!seenEmployeeCodes.Add(employeeCode))
                {
                    result.Errors.Add($"Dòng {rowNumber}: mã nhân viên {employeeCode} bị lặp trong file.");
                    continue;
                }
                importedRows.Add((rowNumber, employeeCode, balance));
            }

            var importedEmployeeCodes = importedRows.Select(row => row.EmployeeCode).ToList();
            var activeMemberships = new List<Membership>();
            foreach (var employeeCodeChunk in importedEmployeeCodes.Chunk(QueryChunkSize))
            {
                var membershipChunk = await _membershipRepository.GetByCondition(employee =>
                        employee.CompanyID == companyId
                        && employee.UserName != null
                        && employeeCodeChunk.Contains(employee.UserName)
                        && employee.Active == true)
                    .ToListAsync();
                activeMemberships.AddRange(membershipChunk);
            }

            var activeEmployeeCodes = activeMemberships
                .Where(membership => !string.IsNullOrWhiteSpace(membership.UserName))
                .Select(membership => membership.UserName!.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var row in importedRows.Where(row =>
                !activeEmployeeCodes.Contains(row.EmployeeCode)))
            {
                result.Errors.Add($"Dòng {row.RowNumber}: không tìm thấy nhân viên {row.EmployeeCode} đang hoạt động trong công ty đã chọn.");
            }

            if (result.Errors.Count > 0)
            {
                return result;
            }
            if (importedRows.Count == 0)
            {
                result.Errors.Add("File Excel không có dòng dữ liệu hợp lệ.");
                return result;
            }

            var now = DateTime.Now;
            var existingBalances = await GetBalancesByEmployeeCodesAsync(importedEmployeeCodes, companyId, year);
            var existingByEmployeeCode = existingBalances.ToDictionary(
                balance => balance.EmployeeCode ?? string.Empty,
                StringComparer.OrdinalIgnoreCase);
            var balancesToSave = new List<AnnualLeaveBalance>();
            var historiesToSave = new List<AnnualLeaveBalanceHistory>();

            foreach (var row in importedRows)
            {
                existingByEmployeeCode.TryGetValue(row.EmployeeCode, out var oldBalanceRecord);
                var oldBalance = oldBalanceRecord?.CurrentBalance ?? 0;
                balancesToSave.Add(new AnnualLeaveBalance
                {
                    EmployeeCode = row.EmployeeCode,
                    CompanyId = companyId,
                    Year = year,
                    OpeningBalance = row.Balance,
                    OpeningDate = openingDate,
                    CurrentBalance = row.Balance,
                    CreatedDate = oldBalanceRecord?.CreatedDate ?? now,
                    CreatedBy = oldBalanceRecord?.CreatedBy ?? updatedBy,
                    UpdatedDate = now,
                    UpdatedBy = updatedBy
                });
                historiesToSave.Add(CreateHistory(row.EmployeeCode, companyId, year, "INITIAL_IMPORT", oldBalance, row.Balance, reason, updatedBy, openingDate));
            }

            await _balanceRepository.SaveBalancesAndHistoryAsync(balancesToSave, historiesToSave);
            result.SuccessCount = importedRows.Count;

            foreach (var row in importedRows)
            {
                var syncResult = await SyncBalanceAsync(new AnnualLeaveBalanceSyncFilter
                {
                    Year = year,
                    CompanyID = companyId,
                    EmployeeCode = row.EmployeeCode
                }, updatedByMembershipId);
                if (syncResult.StatusCode >= 400)
                {
                    var syncErrors = syncResult.BaseModel?.Errors ?? new List<string>();
                    var syncMessage = syncErrors.Count > 0
                        ? string.Join(" ", syncErrors)
                        : syncResult.Message ?? "Không xác định được lỗi đồng bộ.";
                    result.Errors.Add(
                        $"Dòng {row.RowNumber}: đã nhập tồn cho {row.EmployeeCode}, nhưng đồng bộ thất bại: {syncMessage}");
                }
            }

            return result;
        }

        public async Task<AnnualLeaveBalanceFileDto> ExportExcelAsync(AnnualLeaveBalanceFilter filter)
        {
            var employees = await GetFilteredEmployeesAsync(filter);
            var balanceByEmployeeCode = (await GetBalancesByEmployeeCodesAsync(
                    employees.Select(employee => employee.UserName!).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
                    filter.CompanyID,
                    filter.Year))
                .ToDictionary(balance => balance.EmployeeCode ?? string.Empty, StringComparer.OrdinalIgnoreCase);
            var employeeRows = employees.Select(employee =>
            {
                balanceByEmployeeCode.TryGetValue(employee.UserName ?? string.Empty, out var balance);
                return new AnnualLeaveBalanceDto
                {
                    EmployeeCode = employee.UserName ?? string.Empty,
                    EmployeeName = employee.Name,
                    DepartmentName = employee.CategoryHRMPhongBanName,
                    DepartmentId = employee.CategoryHRMPhongBanID,
                    OpeningBalance = balance?.OpeningBalance ?? 0,
                    OpeningDate = balance?.OpeningDate,
                    CurrentBalance = balance?.CurrentBalance ?? 0,
                    UpdatedDate = balance?.UpdatedDate
                };
            }).ToList();
            await ApplyLocalizedDepartmentNamesAsync(employeeRows, filter.Language);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Annual Leave Balance");
            worksheet.Cells[1, 1].Value = "Employee Code";
            worksheet.Cells[1, 2].Value = "Employee Name";
            worksheet.Cells[1, 3].Value = "Department";
            worksheet.Cells[1, 4].Value = "Opening Balance";
            worksheet.Cells[1, 5].Value = "Opening Date";
            worksheet.Cells[1, 6].Value = "Current Balance";
            worksheet.Cells[1, 7].Value = "Last Updated";
            for (var index = 0; index < employeeRows.Count; index++)
            {
                var employee = employeeRows[index];
                worksheet.Cells[index + 2, 1].Value = employee.EmployeeCode;
                worksheet.Cells[index + 2, 2].Value = employee.EmployeeName;
                worksheet.Cells[index + 2, 3].Value = employee.LocalizedDepartmentName;
                worksheet.Cells[index + 2, 4].Value = employee.OpeningBalance;
                worksheet.Cells[index + 2, 5].Value = employee.OpeningDate;
                worksheet.Cells[index + 2, 6].Value = employee.CurrentBalance;
                worksheet.Cells[index + 2, 7].Value = employee.UpdatedDate;
            }
            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            }
            return new AnnualLeaveBalanceFileDto
            {
                Content = package.GetAsByteArray(),
                FileName = $"AnnualLeaveBalance_{filter.Year}.xlsx"
            };
        }

        private Task<List<Membership>> GetFilteredEmployeesAsync(AnnualLeaveBalanceFilter filter)
        {
            return BuildEmployeeScopeQuery(filter).OrderBy(employee => employee.UserName).ToListAsync();
        }

        private IQueryable<Membership> BuildEmployeeScopeQuery(
            AnnualLeaveBalanceFilter filter, bool includeColumnFilters = true)
        {
            var employeeQuery = _membershipRepository.GetByCondition(employee =>
                employee.CompanyID == filter.CompanyID && employee.Active == true);
            if (includeColumnFilters)
            {
                var departmentIds = filter.GetEffectiveDepartmentIds();
                if (departmentIds.Count > 0)
                {
                    employeeQuery = employeeQuery.Where(employee =>
                        employee.CategoryHRMPhongBanID.HasValue
                        && departmentIds.Contains(employee.CategoryHRMPhongBanID.Value));
                }
                var employeeCodes = filter.GetNormalizedEmployeeCodes();
                if (employeeCodes.Count > 0)
                {
                    employeeQuery = employeeQuery.Where(employee =>
                        employee.UserName != null && employeeCodes.Contains(employee.UserName));
                }
            }
            if (filter.IsOffice.HasValue)
            {
                employeeQuery = employeeQuery.Where(employee => filter.IsOffice.Value
                    ? employee.IsOffice == true
                    : employee.IsOffice == false || employee.IsOffice == null);
            }
            var searchString = filter.SearchString?.Trim();
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                employeeQuery = employeeQuery.Where(employee =>
                    (employee.UserName != null && employee.UserName.Contains(searchString))
                    || (employee.Name != null && employee.Name.Contains(searchString)));
            }
            return employeeQuery;
        }

        private async Task<List<AnnualLeaveBalance>> GetBalancesByEmployeeCodesAsync(
            List<string> employeeCodes, long companyId, int year)
        {
            var balanceList = new List<AnnualLeaveBalance>();
            foreach (var employeeCodeChunk in employeeCodes.Chunk(QueryChunkSize))
            {
                balanceList.AddRange(await _balanceRepository.GetByEmployeeCodesAsync(employeeCodeChunk.ToList(), companyId, year));
            }
            return balanceList;
        }

        private static AnnualLeaveBalanceHistory CreateHistory(
            string employeeCode,
            long companyId,
            int year,
            string changeType,
            decimal oldBalance,
            decimal newBalance,
            string? reason,
            string? updatedBy,
            DateTime effectiveDate)
        {
            return new AnnualLeaveBalanceHistory
            {
                EmployeeCode = employeeCode,
                CompanyId = companyId,
                Year = year,
                ChangeType = changeType,
                OldBalance = oldBalance,
                ChangeAmount = newBalance - oldBalance,
                NewBalance = newBalance,
                Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
                EffectiveDate = effectiveDate,
                CreatedBy = updatedBy
            };
        }

        private async Task<string?> GetUpdatedByEmployeeCodeAsync(long membershipId)
        {
            if (membershipId <= 0)
            {
                return null;
            }

            var membership = await _membershipRepository.GetByCondition(employee =>
                    employee.ID == membershipId && employee.Active == true)
                .FirstOrDefaultAsync();

            return string.IsNullOrWhiteSpace(membership?.UserName)
                ? null
                : membership.UserName;
        }
    }
}
