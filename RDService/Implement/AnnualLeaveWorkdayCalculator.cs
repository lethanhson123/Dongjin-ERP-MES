namespace RDService.Implement
{
    public static class AnnualLeaveWorkdayCalculator
    {
        private static readonly TimeSpan PunchBuffer = TimeSpan.FromHours(4);
        private static readonly TimeSpan MinimumFallbackPunchGap = TimeSpan.FromMinutes(30);

        public static List<AnnualLeaveWorkedDay> CalculateWorkedDays(
            List<HRMCaLamViecKeHoach> schedules,
            List<HRMChamCongLichSu> attendanceLogs)
        {
            var shiftsByEmployeeCode = schedules
                .Select(CreateShift)
                .Where(shift => shift != null)
                .Select(shift => shift!)
                .GroupBy(shift => shift.EmployeeCode, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);
            var workedDatesByEmployeeCode = new Dictionary<string, HashSet<DateTime>>(
                StringComparer.OrdinalIgnoreCase);

            var attendanceByEmployeeCode = attendanceLogs
                .Where(attendance => attendance.Date.HasValue
                    && !string.IsNullOrWhiteSpace(attendance.MembershipCode))
                .GroupBy(attendance => attendance.MembershipCode!.Trim(), StringComparer.OrdinalIgnoreCase);

            foreach (var employeeAttendance in attendanceByEmployeeCode)
            {
                if (!shiftsByEmployeeCode.TryGetValue(employeeAttendance.Key, out var employeeShifts))
                {
                    continue;
                }

                foreach (var attendanceDateTime in employeeAttendance
                    .Select(attendance => attendance.Date!.Value)
                    .Distinct()
                    .OrderBy(dateTime => dateTime))
                {
                    var matchingShift = employeeShifts
                        .Where(shift => attendanceDateTime >= shift.WindowStart
                            && attendanceDateTime <= shift.WindowEnd)
                        .OrderBy(shift => GetDistanceFromShift(attendanceDateTime, shift))
                        .ThenBy(shift => Math.Abs((attendanceDateTime - shift.Start).Ticks))
                        .ThenBy(shift => shift.Start)
                        .FirstOrDefault();

                    matchingShift?.Punches.Add(attendanceDateTime);
                }
            }

            foreach (var employeeShifts in shiftsByEmployeeCode.Values)
            {
                foreach (var shift in employeeShifts)
                {
                    if (!HasValidPunchPair(shift.Punches))
                    {
                        continue;
                    }

                    if (!workedDatesByEmployeeCode.TryGetValue(shift.EmployeeCode, out var workedDates))
                    {
                        workedDates = new HashSet<DateTime>();
                        workedDatesByEmployeeCode.Add(shift.EmployeeCode, workedDates);
                    }

                    workedDates.Add(shift.WorkDate);
                }
            }

            return workedDatesByEmployeeCode
                .SelectMany(employee => employee.Value.Select(workDate => new AnnualLeaveWorkedDay
                {
                    EmployeeCode = employee.Key,
                    WorkDate = workDate
                }))
                .OrderBy(workedDay => workedDay.WorkDate)
                .ThenBy(workedDay => workedDay.EmployeeCode)
                .ToList();
        }

        public static List<AnnualLeaveWorkedDay> CalculateFallbackWorkedDays(
            List<HRMCaLamViecKeHoach> schedules,
            List<HRMChamCongLichSu> attendanceLogs)
        {
            var scheduledWorkDatesByEmployeeCode = schedules
                .Where(schedule => schedule.Date.HasValue
                    && !string.IsNullOrWhiteSpace(schedule.MembershipCode))
                .GroupBy(schedule => schedule.MembershipCode!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    employeeSchedules => employeeSchedules.Key,
                    employeeSchedules => employeeSchedules
                        .Select(schedule => schedule.Date!.Value.Date)
                        .ToHashSet(),
                    StringComparer.OrdinalIgnoreCase);
            var fallbackWorkedDays = new List<AnnualLeaveWorkedDay>();

            foreach (var employeeAttendance in attendanceLogs
                .Where(attendance => attendance.Date.HasValue
                    && !string.IsNullOrWhiteSpace(attendance.MembershipCode))
                .GroupBy(attendance => attendance.MembershipCode!.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                scheduledWorkDatesByEmployeeCode.TryGetValue(employeeAttendance.Key, out var scheduledWorkDates);
                foreach (var attendanceByDate in employeeAttendance.GroupBy(
                    attendance => attendance.Date!.Value.Date))
                {
                    if (scheduledWorkDates?.Contains(attendanceByDate.Key) == true
                        || attendanceByDate.Max(attendance => attendance.Date!.Value)
                            - attendanceByDate.Min(attendance => attendance.Date!.Value)
                            < MinimumFallbackPunchGap)
                    {
                        continue;
                    }

                    fallbackWorkedDays.Add(new AnnualLeaveWorkedDay
                    {
                        EmployeeCode = employeeAttendance.Key,
                        WorkDate = attendanceByDate.Key
                    });
                }
            }

            return fallbackWorkedDays;
        }

        private static ScheduledShift? CreateShift(HRMCaLamViecKeHoach schedule)
        {
            if (string.IsNullOrWhiteSpace(schedule.MembershipCode) || !schedule.Date.HasValue)
            {
                return null;
            }

            var workDate = schedule.Date.Value.Date;
            var startTime = new TimeSpan(schedule.Quantity01 ?? 0, schedule.Quantity02 ?? 0, 0);
            var endTime = new TimeSpan(schedule.Quantity03 ?? 0, schedule.Quantity04 ?? 0, 0);
            var shiftStart = workDate.Add(startTime);
            var shiftEnd = workDate.Add(endTime);

            if (shiftEnd < shiftStart)
            {
                shiftEnd = shiftEnd.AddDays(1);
            }
            if (shiftEnd == shiftStart)
            {
                return null;
            }

            return new ScheduledShift
            {
                EmployeeCode = schedule.MembershipCode.Trim(),
                WorkDate = workDate,
                Start = shiftStart,
                End = shiftEnd,
                WindowStart = shiftStart.Subtract(PunchBuffer),
                WindowEnd = shiftEnd.Add(PunchBuffer)
            };
        }

        private static long GetDistanceFromShift(DateTime attendanceDateTime, ScheduledShift shift)
        {
            if (attendanceDateTime < shift.Start)
            {
                return (shift.Start - attendanceDateTime).Ticks;
            }
            if (attendanceDateTime > shift.End)
            {
                return (attendanceDateTime - shift.End).Ticks;
            }

            return 0;
        }

        private static bool HasValidPunchPair(List<DateTime> punches)
        {
            var orderedPunches = punches.OrderBy(punch => punch).ToList();
            for (var punchIndex = 0; punchIndex + 1 < orderedPunches.Count; punchIndex += 2)
            {
                if (orderedPunches[punchIndex + 1] > orderedPunches[punchIndex])
                {
                    return true;
                }
            }

            return false;
        }

        private sealed class ScheduledShift
        {
            public string EmployeeCode { get; init; } = string.Empty;
            public DateTime WorkDate { get; init; }
            public DateTime Start { get; init; }
            public DateTime End { get; init; }
            public DateTime WindowStart { get; init; }
            public DateTime WindowEnd { get; init; }
            public List<DateTime> Punches { get; } = new List<DateTime>();
        }
    }
}
