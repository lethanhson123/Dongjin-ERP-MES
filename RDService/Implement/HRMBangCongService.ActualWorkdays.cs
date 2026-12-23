namespace RDService.Implement
{
    public sealed partial class HRMBangCongService
    {
        private const long DefaultWorkerShiftId = 17;
        private const decimal HalfWorkday = 0.5m;
        private const decimal FullWorkday = 1m;
        private readonly record struct ActualWorkdayShift(WorkInterval Interval, bool IsOffice);

        private async Task<(IReadOnlyDictionary<long, decimal> Totals, Dictionary<DateTime, string[]> HolidayNamesByDate)> GetActualWorkdaysAsync(
            long companyId, DateTime monthBegin, DateTime monthEnd, DateTime endExclusive, List<string> employeeCodes,
            IEnumerable<(long ID, string? AttendanceCode, bool IsOffice)> employees,
            List<LeaveEntry> workdayLeaveEntries)
        {
            var scheduleBegin = workdayLeaveEntries.Select(entry => entry.FromDate!.Value.Date).Append(monthBegin).Min();
            var scheduleEnd = AddWorkdayContext(endExclusive, TimeSpan.FromDays(1));
            var schedules = await _workScheduleRepository.GetByEmployeeCodesAndDateRangeAsync(
                companyId, employeeCodes, scheduleBegin, scheduleEnd);
            var shiftIds = schedules.Where(schedule => schedule.CategoryHRMCaLamViecID.HasValue)
                .Select(schedule => (long)schedule.CategoryHRMCaLamViecID!.Value)
                .Append(DefaultOfficeShiftId)
                .Append(DefaultWorkerShiftId)
                .Distinct()
                .ToArray();
            var shiftsById = await _shiftRepository.GetByCondition(shift => shiftIds.Contains(shift.ID))
                .ToDictionaryAsync(shift => shift.ID);
            var holidays = await _holidayRepository.GetByCondition(holiday => holiday.CompanyID == companyId
                    && holiday.Active == true && holiday.DateBegin < endExclusive && holiday.DateEnd >= monthBegin)
                .Select(holiday => new { holiday.DateBegin, holiday.DateEnd, holiday.Name })
                .ToListAsync();
            var holidayNamesByDate = new Dictionary<DateTime, string[]>();
            for (var day = monthBegin; day < endExclusive; day = AddWorkdayContext(day, TimeSpan.FromDays(1)))
            {
                var holidaysOnDay = holidays.Where(holiday =>
                    holiday.DateBegin!.Value.Date <= day && holiday.DateEnd!.Value.Date >= day).ToArray();
                if (holidaysOnDay.Length > 0)
                {
                    holidayNamesByDate.Add(day, holidaysOnDay
                        .Select(holiday => holiday.Name?.Trim() ?? string.Empty)
                        .Where(name => name.Length > 0)
                        .Distinct(StringComparer.Ordinal)
                        .OrderBy(name => name, StringComparer.Ordinal)
                        .ToArray());
                }
            }
            var attendanceLogs = await _attendanceRepository.GetByEmployeeCodesAndDateRangeAsync(
                companyId, employeeCodes, AddWorkdayContext(monthBegin, -PunchBuffer),
                AddWorkdayContext(scheduleEnd, PunchBuffer));

            var schedulesByCode = schedules.ToLookup(
                schedule => schedule.MembershipCode!.Trim(), StringComparer.OrdinalIgnoreCase);
            var punchesByCode = attendanceLogs.ToLookup(
                punch => punch.MembershipCode!.Trim(), punch => punch.Date!.Value, StringComparer.OrdinalIgnoreCase);
            var leaveByCode = workdayLeaveEntries.ToLookup(
                entry => entry.EmployeeCode!.Trim(), StringComparer.OrdinalIgnoreCase);

            var totals = new Dictionary<long, decimal>();
            var holidayDates = holidayNamesByDate.Keys.ToHashSet();
            foreach (var employee in employees)
            {
                var employeeCode = employee.AttendanceCode?.Trim() ?? string.Empty;
                var leaveEntries = leaveByCode[employeeCode];
                var firstDate = leaveEntries.Select(entry => entry.FromDate!.Value.Date).Append(monthBegin).Min();
                var shiftsByDate = ResolveActualWorkdayShifts(companyId, employee.ID, employee.IsOffice, firstDate,
                    scheduleEnd, schedulesByCode[employeeCode], shiftsById);
                var leaveByDate = AllocateWorkdayLeave(leaveEntries, shiftsByDate, monthEnd);
                var punches = punchesByCode[employeeCode].OrderBy(punch => punch).ToArray();
                totals[employee.ID] = SumActualWorkdays(monthBegin, endExclusive, shiftsByDate, holidayDates, leaveByDate, punches);
            }
            return (totals, holidayNamesByDate);
        }

        private static Dictionary<DateTime, ActualWorkdayShift> ResolveActualWorkdayShifts(
            long companyId, long employeeId, bool isOffice, DateTime firstDate, DateTime endExclusive,
            IEnumerable<HRMCaLamViecKeHoach> schedules, Dictionary<long, CategoryHRMCaLamViec> shiftsById)
        {
            var schedulesByDate = schedules.ToLookup(schedule => schedule.Date!.Value.Date);
            var defaultShiftId = isOffice ? DefaultOfficeShiftId : DefaultWorkerShiftId;
            var shifts = new Dictionary<DateTime, ActualWorkdayShift>();
            for (var day = firstDate; day < endExclusive; day = AddWorkdayContext(day, TimeSpan.FromDays(1)))
            {
                var plan = schedulesByDate[day]
                    .OrderByDescending(schedule => schedule.UpdateDate ?? schedule.CreateDate)
                    .ThenByDescending(schedule => schedule.ID)
                    .FirstOrDefault();
                long? shiftId = plan == null ? defaultShiftId : plan.CategoryHRMCaLamViecID;
                if (shiftId is not long id || id <= 0)
                {
                    LogInvalidWorkdayShift(companyId, employeeId, day, shiftId, "Mã ca khai báo trống hoặc không hợp lệ");
                    continue;
                }
                if (!shiftsById.TryGetValue(id, out var shift))
                {
                    var source = plan == null ? "Ca mặc định" : "Ca khai báo";
                    LogInvalidWorkdayShift(companyId, employeeId, day, shiftId, $"{source} không có trong danh mục ca");
                    continue;
                }
                if (shift.IsOffice is not bool isOfficeShift)
                {
                    LogInvalidWorkdayShift(companyId, employeeId, day, shiftId, "Danh mục ca chưa có giá trị IsOffice");
                    continue;
                }
                if (isOfficeShift && day.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                var start = GetShiftTime(shift.Quantity01, shift.Quantity02);
                var end = GetShiftTime(shift.Quantity03, shift.Quantity04);
                if (!start.HasValue || !end.HasValue || start == end
                    || (end < start && day == DateTime.MaxValue.Date))
                {
                    LogInvalidWorkdayShift(companyId, employeeId, day, shiftId, "Giờ ca không hợp lệ");
                    continue;
                }

                shifts.Add(day, new ActualWorkdayShift(GetWorkInterval(day, start.Value, end.Value), isOfficeShift));
            }
            return shifts;
        }

        private static Dictionary<DateTime, decimal> AllocateWorkdayLeave(
            IEnumerable<LeaveEntry> leaveEntries, Dictionary<DateTime, ActualWorkdayShift> shiftsByDate, DateTime monthEnd)
        {
            var leaveByDate = new Dictionary<DateTime, decimal>();
            foreach (var entry in leaveEntries)
            {
                var firstDate = entry.FromDate!.Value.Date;
                var lastDate = entry.ToDate!.Value.Date;
                var lastDateInReport = lastDate < monthEnd ? lastDate : monthEnd;
                var remaining = decimal.Floor(entry.LeaveDays!.Value / HalfWorkday) * HalfWorkday;
                for (var day = firstDate; day <= lastDateInReport && remaining > 0; day = day.AddDays(1))
                {
                    if (shiftsByDate.TryGetValue(day, out var shift))
                    {
                        var allocation = Math.Min(remaining, GetWorkdayLeaveLimit(entry, day, shift.Interval));
                        leaveByDate[day] = Math.Min(FullWorkday, leaveByDate.GetValueOrDefault(day) + allocation);
                        // Không chuyển phần phép bị trùng sang ngày khác.
                        remaining -= allocation;
                    }
                    if (day == lastDateInReport)
                        break;
                }
            }
            return leaveByDate;
        }

        private static decimal GetWorkdayLeaveLimit(LeaveEntry entry, DateTime day, WorkInterval shift)
        {
            if (entry.FromTime is not TimeSpan fromTime || entry.ToTime is not TimeSpan toTime
                || fromTime < TimeSpan.Zero || fromTime >= TimeSpan.FromDays(1)
                || toTime < TimeSpan.Zero || toTime >= TimeSpan.FromDays(1))
                return FullWorkday;

            var firstDate = entry.FromDate!.Value.Date;
            var lastDate = entry.ToDate!.Value.Date;
            var leaveStart = firstDate.Add(fromTime);
            var leaveEnd = lastDate.Add(toTime);
            if (leaveEnd <= leaveStart)
                return FullWorkday;

            // Giờ đầu/cuối giới hạn phần nghỉ của ca; phần giao được tính cả khi ca qua đêm.
            var coveredStart = shift.Start > leaveStart ? shift.Start : leaveStart;
            var coveredEnd = shift.End < leaveEnd ? shift.End : leaveEnd;
            if (coveredEnd <= coveredStart)
                return 0m;

            if (day == firstDate || day == lastDate || shift.End.Date == lastDate)
            {
                var halfShift = (shift.End - shift.Start).Ticks / 2;
                if ((coveredEnd - coveredStart).Ticks <= halfShift)
                    return HalfWorkday;
            }
            return FullWorkday;
        }

        private static decimal SumActualWorkdays(
            DateTime monthBegin, DateTime endExclusive, Dictionary<DateTime, ActualWorkdayShift> shiftsByDate,
            HashSet<DateTime> holidayDates, Dictionary<DateTime, decimal> leaveByDate, DateTime[] punches)
        {
            var total = 0m;
            for (var day = monthBegin; day < endExclusive; day = AddWorkdayContext(day, TimeSpan.FromDays(1)))
            {
                if (!shiftsByDate.TryGetValue(day, out var shift))
                    continue;

                DateTime? nextShiftStart = null;
                if (day != DateTime.MaxValue.Date
                    && shiftsByDate.TryGetValue(day.AddDays(1), out var nextShift)
                    && GetPunchWindowStart(nextShift.Interval.Start) <= AddWorkdayContext(shift.Interval.End, PunchBuffer))
                {
                    nextShiftStart = nextShift.Interval.Start;
                }

                var hasPair = false;
                if (punches.Length > 0)
                {
                    var (checkIn, checkOut) = MatchAttendancePunches(
                        punches, shift.Interval.Start, shift.Interval.End, nextShiftStart);
                    hasPair = checkIn.HasValue && checkOut.HasValue;
                }
                total += hasPair || (shift.IsOffice && holidayDates.Contains(day))
                    ? FullWorkday
                    : leaveByDate.GetValueOrDefault(day);
            }
            return total;
        }

        private static DateTime AddWorkdayContext(DateTime date, TimeSpan offset)
        {
            var ticks = Math.Clamp(date.Ticks + offset.Ticks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks);
            return new DateTime(ticks);
        }

        private static void LogInvalidWorkdayShift(long companyId, long employeeId, DateTime date, long? shiftId, string reason)
        {
            var shiftLabel = shiftId.HasValue ? $", ca {shiftId.Value}" : string.Empty;
            Console.WriteLine(
                $"[HRMBangCong] Bỏ qua ngày công: công ty {companyId}, nhân viên {employeeId}, ngày {date:yyyy-MM-dd}{shiftLabel}: {reason}");
        }
    }
}
