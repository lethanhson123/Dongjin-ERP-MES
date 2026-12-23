namespace RDService.Implement
{
    public sealed partial class HRMBangCongService : IHRMBangCongService
    {
        private const long DefaultOfficeShiftId = 15;
        private const string InitialImportChangeType = "INITIAL_IMPORT";
        private const string MonthlyAccrualChangeType = "MONTHLY_ACCRUAL";
        private const string SeniorityAccrualChangeType = "SENIORITY_ACCRUAL";
        private const string ManualAdjustmentChangeType = "MANUAL_ADJUST";
        private static readonly TimeSpan PunchBuffer = TimeSpan.FromHours(5);
        private readonly record struct WorkInterval(DateTime Start, DateTime End);
        private sealed record EmployeeAttendance(
            HRMBangCongAttendanceDay[] Attendance,
            HRMBangCongOvertimeDay[] Overtime,
            HRMBangCongDetailDay[]? DetailDays);

        private sealed record ReportEmployee(
            long ID,
            long? CompanyID,
            string? EmployeeCode,
            string? AttendanceCode,
            bool IsOffice,
            bool IsForeignOffice,
            string? Name,
            long? CategoryHRMPhongBanID,
            string? CategoryHRMPhongBanName,
            DateTime? NgayVaoLam);

        private readonly IMembershipRepository _membershipRepository;
        private readonly IMembershipCompanyRepository _membershipCompanyRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ICategoryHRMPhongBanRepository _departmentRepository;
        private readonly IHRMCaLamViecKeHoachRepository _workScheduleRepository;
        private readonly IHRMChamCongLichSuRepository _attendanceRepository;
        private readonly ICategoryHRMCaLamViecRepository _shiftRepository;
        private readonly IHRMNgayNghiLeRepository _holidayRepository;
        private readonly IApprovalOvertimeEmployeeRepository _overtimeRepository;
        private readonly IAnnualLeaveRequestRepository _annualLeaveRequestRepository;
        private readonly IAnnualLeaveDetailsRepository _annualLeaveDetailsRepository;
        private readonly IAnnualLeaveWorkerDetailRepository _annualLeaveWorkerDetailRepository;
        private readonly IAnnualLeaveTypeService _annualLeaveTypeService;
        private readonly IAnnualLeaveBalanceHistoryRepository _annualLeaveBalanceHistoryRepository;

        public HRMBangCongService(
            IMembershipRepository membershipRepository,
            IMembershipCompanyRepository membershipCompanyRepository,
            ICompanyRepository companyRepository,
            ICategoryHRMPhongBanRepository departmentRepository,
            IHRMCaLamViecKeHoachRepository workScheduleRepository,
            IHRMChamCongLichSuRepository attendanceRepository,
            ICategoryHRMCaLamViecRepository shiftRepository,
            IHRMNgayNghiLeRepository holidayRepository,
            IApprovalOvertimeEmployeeRepository overtimeRepository,
            IAnnualLeaveRequestRepository annualLeaveRequestRepository,
            IAnnualLeaveDetailsRepository annualLeaveDetailsRepository,
            IAnnualLeaveWorkerDetailRepository annualLeaveWorkerDetailRepository,
            IAnnualLeaveTypeService annualLeaveTypeService,
            IAnnualLeaveBalanceHistoryRepository annualLeaveBalanceHistoryRepository)
        {
            _membershipRepository = membershipRepository;
            _membershipCompanyRepository = membershipCompanyRepository;
            _companyRepository = companyRepository;
            _departmentRepository = departmentRepository;
            _workScheduleRepository = workScheduleRepository;
            _attendanceRepository = attendanceRepository;
            _shiftRepository = shiftRepository;
            _holidayRepository = holidayRepository;
            _overtimeRepository = overtimeRepository;
            _annualLeaveRequestRepository = annualLeaveRequestRepository;
            _annualLeaveDetailsRepository = annualLeaveDetailsRepository;
            _annualLeaveWorkerDetailRepository = annualLeaveWorkerDetailRepository;
            _annualLeaveTypeService = annualLeaveTypeService;
            _annualLeaveBalanceHistoryRepository = annualLeaveBalanceHistoryRepository;
        }

        public async Task<HRMBangCongReportPage?> GetPagedAsync(
            HRMBangCongReportFilter filter, long membershipID)
        {
            if (!await HasCompanyAccessAsync(filter.CompanyID, membershipID))
                return null;

            var query = GetOrderedReportEmployees(filter);
            var totalCount = await query.CountAsync();
            var lastPage = totalCount == 0 ? 1 : (totalCount - 1) / filter.PageSize + 1;
            var page = Math.Min(filter.Page, lastPage);
            var pageQuery = query.Skip((page - 1) * filter.PageSize).Take(filter.PageSize);
            var employees = await SelectReportEmployees(pageQuery).ToListAsync();
            var (rows, _) = await BuildReportRowsAsync(
                filter.CompanyID, filter.Period ?? string.Empty, filter.Language, employees, includeDetailDays: false);
            var items = rows.Select(result => result.Row).ToArray();
            return new HRMBangCongReportPage(items, totalCount, page, filter.PageSize);
        }

        private IOrderedQueryable<Membership> GetOrderedReportEmployees(HRMBangCongReportFilter filter)
        {
            var query = GetActiveEmployees(filter.CompanyID, filter.SearchString, filter.DepartmentIds);
            if (filter.IsOffice.HasValue)
            {
                query = filter.IsOffice.Value
                    ? query.Where(employee => employee.IsOffice == true)
                    : query.Where(employee => employee.IsOffice == false || employee.IsOffice == null);
            }

            if (filter.IsForeign.HasValue)
            {
                query = filter.IsForeign.Value
                    ? query.Where(employee => employee.IsForeign == true)
                    : query.Where(employee => employee.IsForeign == false || employee.IsForeign == null);
            }

            if (filter.EmployeeCodes.Length > 0)
            {
                var employeeCodes = filter.EmployeeCodes.Distinct().ToArray();
                query = query.Where(employee =>
                    employeeCodes.Contains((employee.UserName ?? employee.Code)!));
            }

            return query
                .OrderBy(employee => employee.UserName ?? employee.Code)
                .ThenBy(employee => employee.ID);
        }

        private static IQueryable<ReportEmployee> SelectReportEmployees(IQueryable<Membership> query)
        {
            return query.Select(employee => new ReportEmployee(
                employee.ID, employee.CompanyID, employee.UserName ?? employee.Code, employee.UserName,
                employee.IsOffice == true, employee.IsOffice == true && employee.IsForeign == true,
                employee.Name, employee.CategoryHRMPhongBanID, employee.CategoryHRMPhongBanName,
                employee.NgayVaoLam));
        }

        private async Task<(List<(HRMBangCongReportRow Row, HRMBangCongDetailDay[]? DetailDays)> Rows,
            IReadOnlyList<HRMBangCongHolidayDetail> Holidays)> BuildReportRowsAsync(
            long companyID, string period, string? language, IReadOnlyList<ReportEmployee> employees,
            bool includeDetailDays)
        {
            var attendanceByMembershipId = await GetAttendanceDaysAsync(
                companyID, period,
                employees.Select(employee => (employee.ID, employee.AttendanceCode,
                    employee.IsOffice && !employee.IsForeignOffice, employee.IsForeignOffice)),
                includeDetailDays);

            var leaveEmployeeCodes = employees.Select(employee => employee.AttendanceCode)
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Select(code => code!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            IReadOnlyDictionary<string, decimal> usedLeaveDaysByEmployeeCode =
                new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            IReadOnlyDictionary<string, decimal?> leaveRemainingByEmployeeCode =
                new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
            IReadOnlyDictionary<string, decimal> monthlyLeaveChangesByEmployeeCode =
                new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            IReadOnlyDictionary<string, (decimal MonthlyAccrualDays, decimal SeniorityAccrualDays, decimal OtherAdjustmentDays)>?
                leaveChangeBreakdownsByEmployeeCode = null;
            IReadOnlyDictionary<string, IReadOnlyList<HRMBangCongLeaveDay>> leaveDaysByEmployeeCode =
                new Dictionary<string, IReadOnlyList<HRMBangCongLeaveDay>>(StringComparer.OrdinalIgnoreCase);
            var hasValidPeriod = DateTime.TryParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var monthBegin);
            IReadOnlyDictionary<long, decimal> actualWorkdaysByEmployee = new Dictionary<long, decimal>();
            IReadOnlyList<HRMBangCongHolidayDetail> holidays = Array.Empty<HRMBangCongHolidayDetail>();
            if (hasValidPeriod && employees.Count > 0)
            {
                var monthEnd = monthBegin.AddDays(DateTime.DaysInMonth(monthBegin.Year, monthBegin.Month) - 1);
                var endExclusive = monthEnd == DateTime.MaxValue.Date ? DateTime.MaxValue : monthEnd.AddDays(1);
                var workdayLeaveEntries = new List<LeaveEntry>();
                if (leaveEmployeeCodes.Count > 0)
                {
                    (usedLeaveDaysByEmployeeCode, leaveRemainingByEmployeeCode, leaveDaysByEmployeeCode, workdayLeaveEntries) =
                        await GetReportLeaveDaysAsync(
                            companyID, period, leaveEmployeeCodes, monthBegin, monthEnd, endExclusive, includeDetailDays, language);
                    if (includeDetailDays)
                        leaveChangeBreakdownsByEmployeeCode = await _annualLeaveBalanceHistoryRepository
                            .GetMonthlyLeaveChangeBreakdownsAsync(leaveEmployeeCodes, companyID, monthBegin, endExclusive);
                    else
                        monthlyLeaveChangesByEmployeeCode = await _annualLeaveBalanceHistoryRepository
                            .GetMonthlyLeaveChangeTotalsAsync(leaveEmployeeCodes, companyID, monthBegin, endExclusive);
                }
                var (totals, holidayNamesByDate) = await GetActualWorkdaysAsync(
                    companyID, monthBegin, monthEnd, endExclusive, leaveEmployeeCodes,
                    employees.Select(employee => (employee.ID, employee.AttendanceCode, employee.IsOffice)),
                    workdayLeaveEntries);
                actualWorkdaysByEmployee = totals;
                if (includeDetailDays)
                    holidays = holidayNamesByDate.OrderBy(holiday => holiday.Key)
                        .Select(holiday => new HRMBangCongHolidayDetail(holiday.Key.Day, holiday.Value))
                        .ToArray();
            }
            var departmentsById = await GetActiveDepartmentsByIdAsync(
                employees.Select(employee => employee.CategoryHRMPhongBanID));
            var rows = employees.Select(employee =>
            {
                departmentsById.TryGetValue(employee.CategoryHRMPhongBanID ?? 0, out var department);
                var attendance = attendanceByMembershipId.GetValueOrDefault(employee.ID);
                var attendanceDays = attendance?.Attendance ?? Array.Empty<HRMBangCongAttendanceDay>();
                var leaveEmployeeCode = employee.AttendanceCode?.Trim() ?? string.Empty;
                if (hasValidPeriod && leaveEmployeeCode.Length == 0)
                    LogMissingOpeningSnapshot(companyID, employee.EmployeeCode?.Trim() ?? string.Empty, period, "NO_INITIAL_IMPORT");

                HRMBangCongLeaveChangeBreakdown? leaveChangeBreakdown = null;
                if (leaveChangeBreakdownsByEmployeeCode != null && leaveEmployeeCode.Length > 0)
                {
                    var (monthlyAccrual, seniorityAccrual, otherAdjustment) =
                        leaveChangeBreakdownsByEmployeeCode.GetValueOrDefault(leaveEmployeeCode);
                    leaveChangeBreakdown = new HRMBangCongLeaveChangeBreakdown(monthlyAccrual, seniorityAccrual, otherAdjustment);
                }

                var row = new HRMBangCongReportRow(
                    employee.ID,
                    employee.EmployeeCode,
                    employee.Name,
                    employee.CategoryHRMPhongBanName,
                    employee.NgayVaoLam is DateTime startDate ? DateOnly.FromDateTime(startDate) : null)
                {
                    LocalizedDepartmentName = ResolveDepartmentName(
                        department, language, employee.CategoryHRMPhongBanName),
                    UsedLeaveDays = usedLeaveDaysByEmployeeCode.GetValueOrDefault(leaveEmployeeCode),
                    LeaveRemaining = leaveRemainingByEmployeeCode.GetValueOrDefault(leaveEmployeeCode),
                    MonthlyLeaveChangeDays = leaveChangeBreakdown?.TotalDays
                        ?? monthlyLeaveChangesByEmployeeCode.GetValueOrDefault(leaveEmployeeCode),
                    LeaveChangeBreakdown = leaveChangeBreakdown,
                    ActualWorkdays = actualWorkdaysByEmployee.GetValueOrDefault(employee.ID),
                    LateEarlyHours = attendanceDays.Sum(day =>
                        decimal.TryParse(day.Mark, NumberStyles.Number, CultureInfo.InvariantCulture, out var hours)
                        && hours < 0m ? hours : 0m),
                    AttendanceDays = attendanceDays,
                    OvertimeDays = attendance?.Overtime ?? Array.Empty<HRMBangCongOvertimeDay>(),
                    LeaveDays = leaveDaysByEmployeeCode.GetValueOrDefault(leaveEmployeeCode)
                        ?? Array.Empty<HRMBangCongLeaveDay>(),
                    WorkedDays = attendanceDays.Select(day => day.Day).ToArray()
                };
                return (row, attendance?.DetailDays);
            }).ToList();
            return (rows, holidays);
        }

        private static Dictionary<string, AnnualLeaveBalanceHistory> SelectOpeningSnapshotsByEmployeeCode(
            IEnumerable<AnnualLeaveBalanceHistory> histories, long companyId, DateTime endExclusive)
        {
            return histories
                .Where(history => history.CompanyId == companyId
                    && history.ChangeType == InitialImportChangeType
                    && !string.IsNullOrWhiteSpace(history.EmployeeCode)
                    && history.EffectiveDate != default
                    && history.EffectiveDate < endExclusive)
                .GroupBy(history => history.EmployeeCode!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    employeeHistories => employeeHistories.Key,
                    employeeHistories => employeeHistories
                        .OrderByDescending(history => history.EffectiveDate)
                        .ThenByDescending(history => history.CreatedDate)
                        .ThenByDescending(history => history.Id)
                        .First(),
                    StringComparer.OrdinalIgnoreCase);
        }

        private static (DateTime StartInclusive, DateTime EndExclusive)? GetDateRangeAfterSnapshot(
            DateTime snapshotEffectiveDate, DateTime endExclusive)
        {
            var snapshotDate = snapshotEffectiveDate.Date;
            if (snapshotDate == DateTime.MaxValue.Date)
                return null;

            var startInclusive = snapshotDate.AddDays(1);
            if (startInclusive >= endExclusive)
                return null;

            return (startInclusive, endExclusive);
        }

        private static IEnumerable<AnnualLeaveBalanceHistory> GetEmployeeHistoriesAfterSnapshot(
            IEnumerable<AnnualLeaveBalanceHistory> employeeHistories,
            AnnualLeaveBalanceHistory snapshot,
            DateTime endExclusive)
        {
            if (GetDateRangeAfterSnapshot(snapshot.EffectiveDate, endExclusive) is not { } range)
                return Array.Empty<AnnualLeaveBalanceHistory>();

            var snapshotEmployeeCode = snapshot.EmployeeCode?.Trim();
            return employeeHistories.Where(history =>
                history.CompanyId == snapshot.CompanyId
                && history.EffectiveDate >= range.StartInclusive
                && history.EffectiveDate < range.EndExclusive
                && history.EmployeeCode != null
                && string.Equals(history.EmployeeCode.Trim(), snapshotEmployeeCode, StringComparison.OrdinalIgnoreCase));
        }

        private static decimal SumLeaveBalanceChangesAfterSnapshot(
            IEnumerable<AnnualLeaveBalanceHistory> employeeHistories,
            AnnualLeaveBalanceHistory snapshot,
            DateTime endExclusive)
        {
            return GetEmployeeHistoriesAfterSnapshot(employeeHistories, snapshot, endExclusive)
                .Where(history => history.ChangeType is
                    MonthlyAccrualChangeType or SeniorityAccrualChangeType or ManualAdjustmentChangeType)
                .Sum(history => history.ChangeAmount);
        }

        private async Task<(
            IReadOnlyDictionary<string, decimal> UsedDays,
            IReadOnlyDictionary<string, decimal?> RemainingDays,
            IReadOnlyDictionary<string, IReadOnlyList<HRMBangCongLeaveDay>> LeaveDays,
            List<LeaveEntry> WorkdayLeaveEntries)> GetReportLeaveDaysAsync(
            long companyId, string period, List<string> employeeCodes, DateTime monthBegin, DateTime monthEnd,
            DateTime endExclusive, bool includeDetailDays, string? language)
        {
            var histories = await _annualLeaveBalanceHistoryRepository.GetByEmployeeCodesAndCompanyAndEffectiveDateBeforeAsync(
                employeeCodes, companyId, endExclusive);
            var snapshots = SelectOpeningSnapshotsByEmployeeCode(histories, companyId, endExclusive);
            var employeeCodesWithoutSnapshot = employeeCodes.Where(code => !snapshots.ContainsKey(code)).ToList();
            await LogMissingOpeningSnapshotsAsync(companyId, period, employeeCodesWithoutSnapshot, endExclusive);

            // Tải theo lô từ ngày sớm nhất cần tính cho cả số dư và phép đã dùng trong tháng.
            var leaveStart = snapshots.Values
                .Select(snapshot => GetDateRangeAfterSnapshot(snapshot.EffectiveDate, endExclusive)?.StartInclusive ?? monthBegin)
                .Append(monthBegin)
                .Min();
            var leaveEntries = await GetLeaveEntriesAsync(companyId, employeeCodes, leaveStart, endExclusive);
            var leaveEntriesByEmployeeCode = leaveEntries
                .Where(entry => !string.IsNullOrWhiteSpace(entry.EmployeeCode))
                .ToLookup(entry => entry.EmployeeCode!.Trim(), StringComparer.OrdinalIgnoreCase);
            var historiesByEmployeeCode = histories.ToLookup(
                history => history.EmployeeCode!.Trim(), StringComparer.OrdinalIgnoreCase);

            var activeLeaveTypes = await _annualLeaveTypeService.GetByLeaveTypeAsync();
            var deductibleCodes = (activeLeaveTypes.List ?? new List<AnnualLeaveTypeItem>())
                .Where(type => type.IsDeduct)
                .Select(type => type.Code)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var leaveTypes = await _annualLeaveTypeService.GetAllAndEmptyToListAsync();
            var leaveTypesByCode = (leaveTypes.List ?? new List<AnnualLeaveTypeItem>())
                .Where(type => !string.IsNullOrWhiteSpace(type.Code))
                .ToLookup(type => type.Code.Trim(), StringComparer.OrdinalIgnoreCase);

            var usedDays = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var remainingDays = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
            var leaveDays = new Dictionary<string, IReadOnlyList<HRMBangCongLeaveDay>>(StringComparer.OrdinalIgnoreCase);
            foreach (var employeeCode in employeeCodes)
            {
                var employeeLeaveEntries = leaveEntriesByEmployeeCode[employeeCode];
                var deductibleEntries = employeeLeaveEntries
                    .Where(entry => entry.LeaveType != null && deductibleCodes.Contains(entry.LeaveType));
                usedDays[employeeCode] = deductibleEntries.Sum(entry =>
                    CountLeaveDaysInRange(entry, monthBegin, monthEnd) ?? 0m);
                leaveDays[employeeCode] = CreateReportLeaveDays(
                    employeeLeaveEntries, leaveTypesByCode, monthBegin, monthEnd, includeDetailDays, language);

                if (snapshots.TryGetValue(employeeCode, out var snapshot))
                {
                    remainingDays[employeeCode] = CalculateLeaveRemaining(
                        snapshot, historiesByEmployeeCode[employeeCode], deductibleEntries, endExclusive);
                }
            }

            var workdayLeaveEntries = leaveEntriesByEmployeeCode.SelectMany(group => group)
                .Where(entry => entry is { FromDate: DateTime fromDate, ToDate: DateTime toDate, LeaveDays: >= 0.5m }
                    && fromDate.Date <= toDate.Date && fromDate.Date <= monthEnd && toDate.Date >= monthBegin
                    && entry.LeaveType != null && deductibleCodes.Contains(entry.LeaveType.Trim()))
                .ToList();
            return (usedDays, remainingDays, leaveDays, workdayLeaveEntries);
        }

        private static IReadOnlyList<HRMBangCongLeaveDay> CreateReportLeaveDays(
            IEnumerable<LeaveEntry> entries, ILookup<string, AnnualLeaveTypeItem> leaveTypesByCode,
            DateTime monthBegin, DateTime monthEnd, bool includeDetailDays, string? language)
        {
            var days = new List<HRMBangCongLeaveDay>();
            foreach (var entry in entries)
            {
                if (entry.FromDate is not DateTime fromDate || entry.ToDate is not DateTime toDate
                    || string.IsNullOrWhiteSpace(entry.LeaveType))
                    continue;

                var start = fromDate.Date < monthBegin ? monthBegin : fromDate.Date;
                var end = toDate.Date > monthEnd ? monthEnd : toDate.Date;
                if (start > end)
                    continue;

                var code = entry.LeaveType.Trim();
                var type = leaveTypesByCode[code].FirstOrDefault();
                var calendarDayCount = (toDate.Date - fromDate.Date).Days + 1;
                decimal? duration = null;
                string? timeRange = null;
                string? leaveTypeName = null;
                if (includeDetailDays)
                {
                    leaveTypeName = ResolveLeaveTypeName(type, language);

                    if (entry.LeaveDays == calendarDayCount)
                        duration = 1m;
                    else if (calendarDayCount == 1 && entry.LeaveDays is > 0m and < 1m)
                        duration = entry.LeaveDays;

                    if (calendarDayCount == 1 && duration != 1m
                        && entry.FromTime is TimeSpan fromTime && entry.ToTime is TimeSpan toTime
                        && fromTime >= TimeSpan.Zero && toTime > fromTime && toTime < TimeSpan.FromDays(1))
                        timeRange = $"{fromTime:hh\\:mm}–{toTime:hh\\:mm}";
                }

                for (var day = start.Day; day <= end.Day; day++)
                    days.Add(new HRMBangCongLeaveDay(day, type?.Code ?? code, type?.IsDeduct ?? false)
                    {
                        LeaveTypeName = leaveTypeName,
                        DurationDays = duration,
                        TimeRange = timeRange
                    });
            }

            return days
                .DistinctBy(day => (day.Day, day.Code.ToUpperInvariant(), day.DurationDays, day.TimeRange))
                .OrderBy(day => day.Day)
                .ThenBy(day => day.Code, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        private async Task<IEnumerable<LeaveEntry>> GetLeaveEntriesAsync(
            long companyId, List<string> employeeCodes, DateTime startInclusive, DateTime endExclusive)
        {
            var officeLeaveEntries = await GetOfficeLeaveEntriesAsync(
                companyId, employeeCodes, startInclusive, endExclusive);
            var workerDetails = await _annualLeaveWorkerDetailRepository
                .GetApprovedByCompanyEmployeeCodesAndDateRangeAsync(companyId, employeeCodes, startInclusive, endExclusive);
            var workerLeaveEntries = workerDetails.Select(detail =>
                new LeaveEntry(detail.EmployeeCode, detail.FromDate, detail.ToDate, detail.LeaveDays, detail.LeaveType,
                    detail.FromTime, detail.ToTime));

            return officeLeaveEntries.Concat(workerLeaveEntries);
        }

        private async Task<IEnumerable<LeaveEntry>> GetOfficeLeaveEntriesAsync(
            long companyID, List<string> employeeCodes,
            DateTime startInclusive, DateTime endExclusive)
        {
            // Đơn văn phòng có thể không lưu công ty; dùng mã nhân viên của trang đã phân quyền.
            var approvedRequests = _annualLeaveRequestRepository.GetByCondition(request =>
                request.EmployeeCode != null && employeeCodes.Contains(request.EmployeeCode)
                && (request.CompanyID == null || request.CompanyID == companyID)
                && request.Status == "Approved" && request.IsDeleted == 0);
            var datedDetails = _annualLeaveDetailsRepository.GetByCondition(detail =>
                detail.AnnualLeaveRequestId.HasValue && detail.FromDate.HasValue && detail.ToDate.HasValue);
            var officeDetails = await (
                from request in approvedRequests
                join detail in datedDetails on (long?)request.Id equals (long?)detail.AnnualLeaveRequestId
                where detail.FromDate < endExclusive && detail.ToDate >= startInclusive
                select new { request.EmployeeCode, detail.FromDate, detail.ToDate, detail.LeaveType, detail.LeaveDays,
                    detail.FromTime, detail.ToTime })
                .ToListAsync();

            // Chỉ dùng đầu đơn cũ nếu không có chi tiết có ngày, kể cả chi tiết nằm ngoài khoảng tính.
            var legacyRequests = await approvedRequests
                .Where(request => request.FromDate < endExclusive && request.ToDate >= startInclusive
                    && !datedDetails.Any(detail => (long?)detail.AnnualLeaveRequestId == request.Id))
                .Select(request => new { request.EmployeeCode, request.FromDate, request.ToDate, request.LeaveType,
                    request.LeaveDays, request.FromTime, request.ToTime })
                .ToListAsync();

            return officeDetails.Concat(legacyRequests)
                .Select(entry => new LeaveEntry(entry.EmployeeCode, entry.FromDate, entry.ToDate, entry.LeaveDays,
                    entry.LeaveType, entry.FromTime, entry.ToTime));
        }

        private sealed record LeaveEntry(
            string? EmployeeCode, DateTime? FromDate, DateTime? ToDate, decimal? LeaveDays, string? LeaveType,
            TimeSpan? FromTime, TimeSpan? ToTime);

        private static decimal? CountLeaveDaysInRange(
            LeaveEntry entry, DateTime startInclusive, DateTime endInclusive)
        {
            if (entry.FromDate is not DateTime fromDate || entry.ToDate is not DateTime toDate
                || entry.LeaveDays is not decimal leaveDays)
                return null;

            var leaveStart = fromDate.Date;
            var leaveEnd = toDate.Date;
            var countedStart = leaveStart < startInclusive ? startInclusive : leaveStart;
            var countedEnd = leaveEnd > endInclusive ? endInclusive : leaveEnd;
            if (countedStart > countedEnd)
                return null;

            var totalCalendarDays = (leaveEnd - leaveStart).Days + 1;
            var countedCalendarDays = (countedEnd - countedStart).Days + 1;
            return leaveDays * countedCalendarDays / totalCalendarDays;
        }

        private static decimal CalculateLeaveRemaining(
            AnnualLeaveBalanceHistory snapshot,
            IEnumerable<AnnualLeaveBalanceHistory> employeeHistories,
            IEnumerable<LeaveEntry> employeeLeaveEntries,
            DateTime endExclusive)
        {
            if (GetDateRangeAfterSnapshot(snapshot.EffectiveDate, endExclusive) is not { } range)
                return snapshot.NewBalance;

            var endInclusive = range.EndExclusive.AddTicks(-1).Date;
            var usedLeaveDays = employeeLeaveEntries.Sum(entry =>
                CountLeaveDaysInRange(entry, range.StartInclusive, endInclusive) ?? 0m);
            var balanceChanges = SumLeaveBalanceChangesAfterSnapshot(employeeHistories, snapshot, endExclusive);

            return snapshot.NewBalance + balanceChanges - usedLeaveDays;
        }

        private async Task LogMissingOpeningSnapshotsAsync(
            long companyId, string period, List<string> employeeCodesWithoutSnapshot, DateTime endExclusive)
        {
            if (employeeCodesWithoutSnapshot.Count == 0)
                return;

            var snapshots = await _annualLeaveBalanceHistoryRepository.GetOpeningSnapshotsAsync(
                employeeCodesWithoutSnapshot, companyId);
            var datesByEmployeeCode = snapshots.ToLookup(
                snapshot => snapshot.EmployeeCode!.Trim(),
                snapshot => snapshot.EffectiveDate,
                StringComparer.OrdinalIgnoreCase);

            foreach (var employeeCode in employeeCodesWithoutSnapshot)
            {
                var effectiveDates = datesByEmployeeCode[employeeCode];
                if (effectiveDates.Any(date => date != default && date < endExclusive))
                    continue;

                var reason = "NO_INITIAL_IMPORT";
                if (effectiveDates.Any(date => date >= endExclusive))
                    reason = "SNAPSHOT_AFTER_PERIOD";
                else if (effectiveDates.Any())
                    reason = "SNAPSHOT_EFFECTIVE_DATE_MISSING";

                LogMissingOpeningSnapshot(companyId, employeeCode, period, reason);
            }
        }

        private static void LogMissingOpeningSnapshot(long companyId, string employeeCode, string period, string reason)
        {
            Console.WriteLine($"[HRMBangCong][LeaveRemaining] CompanyId={companyId}; EmployeeCode={employeeCode}; Period={period}; Reason={reason}");
        }

        private async Task<Dictionary<long, EmployeeAttendance>> GetAttendanceDaysAsync(
            long companyID,
            string? period,
            IEnumerable<(long ID, string? AttendanceCode, bool IsOffice, bool IsForeignOffice)> employees,
            bool includeDetailDays)
        {
            var attendanceDaysByEmployee = new Dictionary<long, EmployeeAttendance>();
            var today = DateTime.Today;
            if (!DateTime.TryParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var monthBegin) || (!includeDetailDays && monthBegin > today))
                return attendanceDaysByEmployee;

            var employeesWithCodes = employees
                .Where(employee => !string.IsNullOrWhiteSpace(employee.AttendanceCode))
                .Select(employee => (employee.ID, AttendanceCode: employee.AttendanceCode!.Trim(),
                    employee.IsOffice, employee.IsForeignOffice))
                .ToList();
            if (employeesWithCodes.Count == 0)
                return attendanceDaysByEmployee;

            var employeeCodes = employeesWithCodes.Select(employee => employee.AttendanceCode)
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var tomorrow = today.AddDays(1);
            var nextMonth = monthBegin.Year == 9999 && monthBegin.Month == 12
                ? DateTime.MaxValue
                : monthBegin.AddMonths(1);
            var endExclusive = nextMonth < tomorrow ? nextMonth : tomorrow;
            // Lấy thêm ca và đơn hai bên kỳ để ghép các khoảng làm việc qua nửa đêm.
            var contextStart = AddWorkdayContext(monthBegin, TimeSpan.FromDays(-1));
            var contextEnd = endExclusive.AddDays(1);
            var attendanceEnd = contextEnd.AddDays(1).Add(PunchBuffer);
            var attendanceByCode = monthBegin <= today
                ? (await _attendanceRepository.GetByEmployeeCodesAndDateRangeAsync(
                    companyID, employeeCodes, AddWorkdayContext(contextStart, -PunchBuffer),
                    attendanceEnd < tomorrow ? attendanceEnd : tomorrow))
                    .ToLookup(log => log.MembershipCode!.Trim(), log => log.Date!.Value, StringComparer.OrdinalIgnoreCase)
                : Enumerable.Empty<DateTime>().ToLookup(_ => string.Empty);
            if (!includeDetailDays && attendanceByCode.Count == 0)
                return attendanceDaysByEmployee;

            var scheduleEnd = includeDetailDays && nextMonth > contextEnd ? nextMonth : contextEnd;
            var workSchedules = await _workScheduleRepository.GetByEmployeeCodesAndDateRangeAsync(
                companyID, employeeCodes, contextStart, scheduleEnd);
            var overtimeByCode = attendanceByCode.Count > 0
                ? (await _overtimeRepository.GetApprovedIntervalsForAttendanceAsync(
                    companyID, employeeCodes, contextStart, contextEnd < tomorrow ? contextEnd : tomorrow))
                    .ToLookup(row => row.EmployeeCode.Trim(), StringComparer.OrdinalIgnoreCase)
                : Enumerable.Empty<(string EmployeeCode, DateTime Date, TimeSpan Start, TimeSpan End)>()
                    .ToLookup(row => row.EmployeeCode);
            var defaultShiftIDs = new List<long>();
            if (employeesWithCodes.Any(employee => employee.IsOffice))
                defaultShiftIDs.Add(DefaultOfficeShiftId);
            if (employeesWithCodes.Any(employee => !employee.IsOffice && !employee.IsForeignOffice))
                defaultShiftIDs.Add(DefaultWorkerShiftId);

            var defaultShifts = defaultShiftIDs.Count == 0
                ? new Dictionary<long, CategoryHRMCaLamViec>()
                : await _shiftRepository.GetByCondition(shift => defaultShiftIDs.Contains(shift.ID))
                    .ToDictionaryAsync(shift => shift.ID);

            var schedulesByCode = workSchedules
                .ToLookup(schedule => schedule.MembershipCode!.Trim(), StringComparer.OrdinalIgnoreCase);

            foreach (var employee in employeesWithCodes)
            {
                var punches = attendanceByCode[employee.AttendanceCode].OrderBy(time => time).ToArray();
                if (!includeDetailDays && punches.Length == 0)
                    continue;

                var plansByDate = schedulesByCode[employee.AttendanceCode]
                    .ToLookup(schedule => schedule.Date!.Value.Date);
                var defaultShiftID = employee.IsOffice ? DefaultOfficeShiftId : DefaultWorkerShiftId;
                var fallbackShift = employee.IsForeignOffice ? null : defaultShifts.GetValueOrDefault(defaultShiftID);
                var days = new List<HRMBangCongAttendanceDay>();
                var shiftsForOvertime = new List<WorkInterval>();
                var detailDays = includeDetailDays ? new SortedDictionary<int, HRMBangCongDetailDay>() : null;
                for (var date = contextStart; date < scheduleEnd; date = AddWorkdayContext(date, TimeSpan.FromDays(1)))
                {
                    var plan = plansByDate[date].FirstOrDefault();
                    var shiftFallback = date < contextEnd ? fallbackShift : null;
                    var startTime = GetShiftTime(
                        plan == null ? shiftFallback?.Quantity01 : plan.Quantity01,
                        plan == null ? shiftFallback?.Quantity02 : plan.Quantity02);
                    var endTime = GetShiftTime(
                        plan == null ? shiftFallback?.Quantity03 : plan.Quantity03,
                        plan == null ? shiftFallback?.Quantity04 : plan.Quantity04);
                    if (!startTime.HasValue || !endTime.HasValue || startTime == endTime
                        || (date == DateTime.MaxValue.Date && endTime < startTime))
                        continue;

                    var shift = GetWorkInterval(date, startTime.Value, endTime.Value);
                    // Ca mặc định của công nhân chỉ dùng để ghép lượt chấm và tính trễ/sớm.
                    var useShiftForOvertime = plan != null || employee.IsOffice;
                    if (date < contextEnd && useShiftForOvertime)
                        shiftsForOvertime.Add(shift);
                    if (date < monthBegin || date >= nextMonth)
                        continue;

                    DateTime? checkIn = null;
                    DateTime? checkOut = null;
                    decimal? lateEarlyHours = null;
                    IReadOnlyList<DateTime>? additionalPunches = null;
                    if (date < endExclusive && (!employee.IsForeignOffice || includeDetailDays) && punches.Length > 0)
                    {
                        var nextDate = date.AddDays(1);
                        var nextPlans = plansByDate[nextDate];
                        var nextStartTime = nextPlans
                            .Select(nextPlan => GetShiftTime(nextPlan.Quantity01, nextPlan.Quantity02))
                            .Min();
                        DateTime? nextShiftStart = nextDate + nextStartTime;
                        if (nextDate < contextEnd && !nextPlans.Any()
                            && GetShiftTime(fallbackShift?.Quantity01, fallbackShift?.Quantity02) is TimeSpan fallbackStartTime
                            && GetShiftTime(fallbackShift?.Quantity03, fallbackShift?.Quantity04) is TimeSpan fallbackEndTime
                            && fallbackStartTime != fallbackEndTime)
                        {
                            var fallbackStart = nextDate.Add(fallbackStartTime);
                            if (GetPunchWindowStart(fallbackStart) <= AddWorkdayContext(shift.End, PunchBuffer))
                                nextShiftStart = fallbackStart;
                        }

                        (checkIn, checkOut) = MatchAttendancePunches(punches, shift.Start, shift.End, nextShiftStart);
                        if (detailDays != null && (checkIn.HasValue || checkOut.HasValue))
                            additionalPunches = GetAdditionalPunches(punches, shift, nextShiftStart, checkIn, checkOut);

                        if (!employee.IsForeignOffice && checkIn.HasValue && checkOut.HasValue)
                        {
                            lateEarlyHours = GetLateEarlyHours(checkIn.Value, checkOut.Value, shift.Start, shift.End);
                            var mark = lateEarlyHours == 0m ? "-" : lateEarlyHours.Value.ToString(CultureInfo.InvariantCulture);
                            days.Add(new HRMBangCongAttendanceDay(date.Day, mark));
                        }
                    }

                    if (detailDays != null && (plan != null || checkIn.HasValue || checkOut.HasValue))
                    {
                        var shiftLabel = FormattableString.Invariant($"{shift.Start:HH:mm}–{shift.End:HH:mm}");
                        if (shift.End.Date > date)
                            shiftLabel += " (+1)";
                        decimal? overtimeHours = useShiftForOvertime && checkIn.HasValue && checkOut.HasValue ? 0m : null;
                        detailDays.Add(date.Day, new HRMBangCongDetailDay(
                            date.Day, shiftLabel, checkIn, checkOut, lateEarlyHours, overtimeHours)
                        {
                            AdditionalPunches = additionalPunches
                        });
                    }
                }
                var approvedIntervals = overtimeByCode[employee.AttendanceCode]
                    .Where(row => row.Start != row.End)
                    .Select(row => GetWorkInterval(row.Date, row.Start, row.End))
                    .OrderBy(interval => interval.Start)
                    .ToArray();
                var overtimeDays = GetOvertimeDays(punches, shiftsForOvertime, approvedIntervals, monthBegin, endExclusive);
                if (detailDays != null)
                {
                    foreach (var overtimeDay in overtimeDays)
                    {
                        if (detailDays.TryGetValue(overtimeDay.Day, out var detail))
                            detailDays[overtimeDay.Day] = detail with { OvertimeHours = overtimeDay.Hours };
                        else
                            detailDays.Add(overtimeDay.Day, new HRMBangCongDetailDay(
                                overtimeDay.Day, null, null, null, null, overtimeDay.Hours));
                    }
                }

                attendanceDaysByEmployee[employee.ID] = new EmployeeAttendance(
                    days.ToArray(), overtimeDays, detailDays?.Values.ToArray());
            }

            return attendanceDaysByEmployee;
        }

        private static TimeSpan? GetShiftTime(int? hour, int? minute)
        {
            var minutes = minute ?? 0;
            return hour is >= 0 and <= 23 && minutes is >= 0 and <= 59
                ? new TimeSpan(hour.Value, minutes, 0)
                : null;
        }

        private static (DateTime? CheckIn, DateTime? CheckOut) MatchAttendancePunches(
            DateTime[] punches, DateTime shiftStart, DateTime shiftEnd, DateTime? nextShiftStart)
        {
            var windowStart = GetPunchWindowStart(shiftStart);
            var windowEnd = AddWorkdayContext(shiftEnd, PunchBuffer);
            DateTime? nextWindowStart = nextShiftStart.HasValue ? GetPunchWindowStart(nextShiftStart.Value) : null;
            var midpoint = shiftStart.AddTicks((shiftEnd - shiftStart).Ticks / 2);
            DateTime? checkIn = null;
            DateTime? checkOut = null;
            foreach (var punch in punches)
            {
                if (punch < windowStart)
                    continue;
                if (nextWindowStart.HasValue ? punch >= nextWindowStart.Value : punch > windowEnd)
                    break;
                if (punch < midpoint)
                    checkIn ??= punch;
                else
                    checkOut = punch;
            }

            return (checkIn, checkOut);
        }

        private static DateTime GetPunchWindowStart(DateTime shiftStart) =>
            AddWorkdayContext(shiftStart, -PunchBuffer);

        private static IReadOnlyList<DateTime>? GetAdditionalPunches(DateTime[] punches, WorkInterval shift,
            DateTime? nextShiftStart, DateTime? checkIn, DateTime? checkOut)
        {
            var windowStart = GetPunchWindowStart(shift.Start);
            var windowEnd = AddWorkdayContext(shift.End, PunchBuffer);
            DateTime? nextWindowStart = nextShiftStart.HasValue ? GetPunchWindowStart(nextShiftStart.Value) : null;
            var additionalPunches = new List<DateTime>();
            foreach (var punch in punches)
            {
                if (punch < windowStart)
                    continue;
                if (nextWindowStart.HasValue ? punch >= nextWindowStart.Value : punch > windowEnd)
                    break;
                if (punch == checkIn || punch == checkOut)
                    continue;
                if (additionalPunches.Count == 0 || additionalPunches[^1] != punch)
                    additionalPunches.Add(punch);
            }

            return additionalPunches.Count == 0 ? null : additionalPunches;
        }

        private static decimal GetLateEarlyHours(DateTime checkIn, DateTime checkOut, DateTime shiftStart, DateTime shiftEnd)
        {
            var checkInMinute = checkIn.Ticks / TimeSpan.TicksPerMinute;
            var checkOutMinute = checkOut.Ticks / TimeSpan.TicksPerMinute;
            var shiftStartMinute = shiftStart.Ticks / TimeSpan.TicksPerMinute;
            var shiftEndMinute = shiftEnd.Ticks / TimeSpan.TicksPerMinute;
            var lateMinutes = Math.Max(0, checkInMinute - shiftStartMinute);
            var earlyMinutes = Math.Max(0, shiftEndMinute - checkOutMinute);
            return -Math.Ceiling((lateMinutes + earlyMinutes) / 30m) / 2m;
        }

        private static WorkInterval GetWorkInterval(DateTime date, TimeSpan start, TimeSpan end)
        {
            var endDate = end < start ? date.AddDays(1) : date;
            return new WorkInterval(date.Add(start), endDate.Add(end));
        }

        private static HRMBangCongOvertimeDay[] GetOvertimeDays(
            DateTime[] punches, List<WorkInterval> shifts, WorkInterval[] approvedIntervals,
            DateTime periodStart, DateTime periodEnd)
        {
            if (approvedIntervals.Length == 0)
                return Array.Empty<HRMBangCongOvertimeDay>();

            var mergedShifts = MergeWorkIntervals(shifts);
            var workBlocks = MergeWorkIntervals(mergedShifts.Concat(approvedIntervals));
            var ticksByDate = new SortedDictionary<DateTime, long>();
            for (var index = 0; index < workBlocks.Count; index++)
            {
                var block = workBlocks[index];
                var windowStart = block.Start.Subtract(PunchBuffer);
                var windowEnd = block.End.Add(PunchBuffer);
                // Chia khoảng trống tại trung điểm để một lượt chấm không thuộc hai khung rời.
                if (index > 0)
                {
                    var previousEnd = workBlocks[index - 1].End;
                    var boundary = previousEnd.AddTicks((block.Start - previousEnd).Ticks / 2);
                    if (boundary > windowStart)
                        windowStart = boundary;
                }
                if (index + 1 < workBlocks.Count)
                {
                    var nextStart = workBlocks[index + 1].Start;
                    var boundary = block.End.AddTicks((nextStart - block.End).Ticks / 2);
                    if (boundary <= windowEnd)
                        windowEnd = boundary.AddTicks(-1);
                }

                DateTime? checkIn = null;
                DateTime? checkOut = null;
                foreach (var punch in punches)
                {
                    if (punch < windowStart)
                        continue;
                    if (punch > windowEnd)
                        break;
                    checkIn ??= punch;
                    checkOut = punch;
                }
                if (!checkIn.HasValue || !checkOut.HasValue || checkOut <= checkIn)
                    continue;

                // Duyệt theo giờ bắt đầu để phần chồng lấn chỉ được tính một lần.
                var creditedEnd = checkIn.Value;
                foreach (var approved in approvedIntervals)
                {
                    if (approved.Start < block.Start)
                        continue;
                    if (approved.Start >= block.End)
                        break;
                    var start = approved.Start > creditedEnd ? approved.Start : creditedEnd;
                    var end = approved.End < checkOut.Value ? approved.End : checkOut.Value;
                    if (end <= start)
                        continue;

                    creditedEnd = end;
                    var workDate = approved.Start.Date;
                    if (workDate < periodStart || workDate >= periodEnd)
                        continue;

                    // Đơn có phần trùng ca chính chỉ được tính phần ngoài ca.
                    var ticks = (end - start).Ticks;
                    foreach (var shift in mergedShifts)
                    {
                        var overlapStart = start > shift.Start ? start : shift.Start;
                        var overlapEnd = end < shift.End ? end : shift.End;
                        if (overlapEnd > overlapStart)
                            ticks -= (overlapEnd - overlapStart).Ticks;
                    }
                    ticksByDate[workDate] = ticksByDate.GetValueOrDefault(workDate) + ticks;
                }
            }

            return ticksByDate
                .Select(day => new HRMBangCongOvertimeDay(day.Key.Day, day.Value / (TimeSpan.TicksPerHour / 2) / 2m))
                .Where(day => day.Hours > 0)
                .ToArray();
        }

        private static List<WorkInterval> MergeWorkIntervals(IEnumerable<WorkInterval> intervals)
        {
            var merged = new List<WorkInterval>();
            foreach (var interval in intervals.OrderBy(interval => interval.Start))
            {
                if (merged.Count == 0 || interval.Start > merged[^1].End)
                    merged.Add(interval);
                else if (interval.End > merged[^1].End)
                    merged[^1] = new WorkInterval(merged[^1].Start, interval.End);
            }
            return merged;
        }

        public async Task<HRMBangCongEmployeeOptionsPage?> GetEmployeeOptionsAsync(
            long companyID, string? searchString, int page, long[] departmentIds,
            long membershipID)
        {
            if (!await HasCompanyAccessAsync(companyID, membershipID))
                return null;

            const int pageSize = HRMBangCongReportFilter.DefaultPageSize;
            var offset = (page - 1L) * pageSize;
            if (offset > int.MaxValue)
                return new HRMBangCongEmployeeOptionsPage(Array.Empty<HRMBangCongEmployeeOption>(), false);

            var options = await GetActiveEmployees(companyID, searchString, departmentIds)
                .Select(employee => new { Code = employee.UserName ?? employee.Code, employee.Name })
                .Where(employee => employee.Code != null && employee.Code.Trim() != "")
                .GroupBy(employee => employee.Code)
                .Select(group => new { Code = group.Key!, Name = group.Max(employee => employee.Name) })
                .OrderBy(option => option.Code)
                .Skip((int)offset)
                .Take(pageSize + 1)
                .ToListAsync();

            var items = options.Take(pageSize)
                .Select(option => new HRMBangCongEmployeeOption(option.Code, option.Name))
                .ToList();
            return new HRMBangCongEmployeeOptionsPage(items, options.Count > pageSize);
        }

        public async Task<List<HRMBangCongDepartmentOption>?> GetDepartmentOptionsAsync(
            long companyID, string? language, long membershipID)
        {
            if (!await HasCompanyAccessAsync(companyID, membershipID))
                return null;

            var departments = await GetActiveEmployees(companyID, null, Array.Empty<long>())
                .Where(employee => employee.CategoryHRMPhongBanID > 0)
                .GroupBy(employee => employee.CategoryHRMPhongBanID)
                .Select(group => new
                {
                    Id = group.Key,
                    Name = group.Max(employee => employee.CategoryHRMPhongBanName)
                })
                .ToListAsync();

            var departmentsById = await GetActiveDepartmentsByIdAsync(
                departments.Select(department => department.Id));
            return departments.Select(department =>
            {
                var id = department.Id!.Value;
                departmentsById.TryGetValue(id, out var activeDepartment);
                var originalName = string.IsNullOrWhiteSpace(department.Name) ? activeDepartment?.Name : department.Name;
                return new HRMBangCongDepartmentOption(
                    id, originalName, ResolveDepartmentName(activeDepartment, language, originalName));
            })
            .OrderBy(option => option.LocalizedName)
            .ThenBy(option => option.Id)
            .ToList();
        }

        public async Task<HRMBangCongDetail?> GetDetailAsync(
            long membershipID, long currentMembershipID, string period, string? language)
        {
            var query = _membershipRepository.GetByCondition(item => item.ID == membershipID && item.Active == true);
            var employee = await SelectReportEmployees(query).FirstOrDefaultAsync();
            if (employee == null)
                return null;

            if (membershipID != currentMembershipID
                && (employee.CompanyID is not long companyID || companyID <= 0
                    || !await HasCompanyAccessAsync(companyID, currentMembershipID)))
                return null;

            if (employee.CompanyID is long reportCompanyID && reportCompanyID > 0)
            {
                var (rows, holidays) = await BuildReportRowsAsync(
                    reportCompanyID, period, language, new[] { employee }, includeDetailDays: true);
                var (row, detailDays) = rows[0];
                return new HRMBangCongDetail(
                    row.EmployeeCode, row.EmployeeName, row.LocalizedDepartmentName ?? string.Empty, row.StartDate)
                {
                    UsedLeaveDays = row.UsedLeaveDays,
                    MonthlyLeaveChangeDays = row.MonthlyLeaveChangeDays,
                    LeaveChangeBreakdown = row.LeaveChangeBreakdown,
                    LeaveRemaining = row.LeaveRemaining,
                    ActualWorkdays = row.ActualWorkdays,
                    LateEarlyHours = row.LateEarlyHours,
                    Days = detailDays ?? Array.Empty<HRMBangCongDetailDay>(),
                    LeaveDays = row.LeaveDays,
                    HolidayDays = holidays.Select(holiday => holiday.Day).ToArray(),
                    Holidays = holidays
                };
            }

            var departments = await GetActiveDepartmentsByIdAsync(
                new[] { employee.CategoryHRMPhongBanID });
            departments.TryGetValue(employee.CategoryHRMPhongBanID ?? 0, out var department);
            return new HRMBangCongDetail(
                employee.EmployeeCode,
                employee.Name,
                ResolveDepartmentName(department, language, employee.CategoryHRMPhongBanName),
                employee.NgayVaoLam is DateTime startDate ? DateOnly.FromDateTime(startDate) : null);
        }

        private Task<Dictionary<long, CategoryHRMPhongBan>> GetActiveDepartmentsByIdAsync(
            IEnumerable<long?> departmentIds)
        {
            var ids = departmentIds.Where(id => id > 0).Select(id => id!.Value).Distinct().ToArray();
            if (ids.Length == 0)
                return Task.FromResult(new Dictionary<long, CategoryHRMPhongBan>());

            return _departmentRepository.GetByCondition(department =>
                    department.Active == true && ids.Contains(department.ID))
                .ToDictionaryAsync(department => department.ID);
        }

        private static string? ResolveLeaveTypeName(AnnualLeaveTypeItem? leaveType, string? language)
        {
            if (leaveType == null)
                return null;

            var preferredNames = language?.Trim().ToLowerInvariant() switch
            {
                "vi" or "vn" => new[] { leaveType.NameVN, leaveType.NameEN, leaveType.NameKR },
                "kr" or "ko" => new[] { leaveType.NameKR, leaveType.NameEN, leaveType.NameVN },
                _ => new[] { leaveType.NameEN, leaveType.NameVN, leaveType.NameKR }
            };

            return preferredNames.FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))?.Trim();
        }

        private static string ResolveDepartmentName(CategoryHRMPhongBan? department, string? language, string? fallbackName)
        {
            var preferredNames = language?.Trim().ToLowerInvariant() switch
            {
                "vi" or "vn" => new[] { department?.Description, department?.Name, department?.Display },
                "kr" or "ko" => new[] { department?.Display, department?.Name, department?.Description },
                _ => new[] { department?.Name, department?.Display, department?.Description }
            };

            return preferredNames.FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))?.Trim()
                ?? (string.IsNullOrWhiteSpace(fallbackName) ? "—" : fallbackName.Trim());
        }

        private Task<bool> HasCompanyAccessAsync(long companyID, long membershipID)
        {
            return _membershipCompanyRepository.GetByCondition(assignment =>
                assignment.ParentID == membershipID && assignment.CompanyID == companyID && assignment.Active == true)
                .AnyAsync();
        }

        private IQueryable<Membership> GetActiveEmployees(long companyID, string? searchString, long[] departmentIds)
        {
            var query = _membershipRepository.GetByCondition(employee =>
                employee.CompanyID == companyID && employee.Active == true);
            if (departmentIds.Length > 0)
            {
                query = query.Where(employee => employee.CategoryHRMPhongBanID.HasValue
                    && departmentIds.Contains(employee.CategoryHRMPhongBanID.Value));
            }

            var keyword = searchString?.Trim();
            if (string.IsNullOrEmpty(keyword))
                return query;

            return query.Where(employee =>
                (employee.UserName != null && employee.UserName.Contains(keyword))
                || (employee.Code != null && employee.Code.Contains(keyword))
                || (employee.Name != null && employee.Name.Contains(keyword)));
        }
    }
}
