using System.Text.Json.Serialization;

namespace RDService.Model
{
    public sealed class HRMBangCongReportFilter
    {
        public const int DefaultPageSize = 20;
        public const int MaximumEmployeeCodes = 500;

        public long CompanyID { get; set; }
        public string? Period { get; set; }
        public string? SearchString { get; set; }
        public string[] EmployeeCodes { get; set; } = Array.Empty<string>();
        public long[] DepartmentIds { get; set; } = Array.Empty<long>();
        public bool? IsOffice { get; set; }
        public bool? IsForeign { get; set; }
        public string? Language { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = DefaultPageSize;
    }

    public sealed record HRMBangCongReportRow(
        long MembershipID,
        string? EmployeeCode,
        string? EmployeeName,
        string? Department,
        DateOnly? StartDate)
    {
        public string? LocalizedDepartmentName { get; init; }
        public decimal UsedLeaveDays { get; init; }
        public decimal? LeaveRemaining { get; init; }
        public decimal MonthlyLeaveChangeDays { get; init; }
        internal HRMBangCongLeaveChangeBreakdown? LeaveChangeBreakdown { get; init; }
        public decimal ActualWorkdays { get; init; }
        public decimal LateEarlyHours { get; init; }
        public IReadOnlyList<int> WorkedDays { get; init; } = Array.Empty<int>();
        public IReadOnlyList<HRMBangCongAttendanceDay> AttendanceDays { get; init; } = Array.Empty<HRMBangCongAttendanceDay>();
        public IReadOnlyList<HRMBangCongOvertimeDay> OvertimeDays { get; init; } = Array.Empty<HRMBangCongOvertimeDay>();
        public IReadOnlyList<HRMBangCongLeaveDay> LeaveDays { get; init; } = Array.Empty<HRMBangCongLeaveDay>();
    }

    public sealed record HRMBangCongAttendanceDay(int Day, string Mark);
    public sealed record HRMBangCongOvertimeDay(int Day, decimal Hours);
    public sealed record HRMBangCongLeaveDay(int Day, string Code, bool IsDeduct)
    {
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? LeaveTypeName { get; init; }

        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? DurationDays { get; init; }

        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? TimeRange { get; init; }
    }

    public sealed record HRMBangCongReportPage(
        IReadOnlyList<HRMBangCongReportRow> Items,
        int TotalCount,
        int Page,
        int PageSize);

    public sealed record HRMBangCongDetail(
        string? EmployeeCode,
        string? EmployeeName,
        string Department,
        DateOnly? StartDate)
    {
        public decimal? UsedLeaveDays { get; init; }
        public decimal? MonthlyLeaveChangeDays { get; init; }
        public HRMBangCongLeaveChangeBreakdown? LeaveChangeBreakdown { get; init; }
        public decimal? LeaveRemaining { get; init; }
        public decimal? ActualWorkdays { get; init; }
        public decimal? LateEarlyHours { get; init; }
        public IReadOnlyList<HRMBangCongDetailDay> Days { get; init; } = Array.Empty<HRMBangCongDetailDay>();
        public IReadOnlyList<HRMBangCongLeaveDay> LeaveDays { get; init; } = Array.Empty<HRMBangCongLeaveDay>();
        public IReadOnlyList<int> HolidayDays { get; init; } = Array.Empty<int>();
        public IReadOnlyList<HRMBangCongHolidayDetail> Holidays { get; init; } = Array.Empty<HRMBangCongHolidayDetail>();
    }

    public sealed record HRMBangCongLeaveChangeBreakdown(
        decimal MonthlyAccrualDays, decimal SeniorityAccrualDays, decimal OtherAdjustmentDays)
    {
        internal decimal TotalDays => MonthlyAccrualDays + SeniorityAccrualDays + OtherAdjustmentDays;
    }

    public sealed record HRMBangCongHolidayDetail(int Day, IReadOnlyList<string> Names);

    public sealed record HRMBangCongDetailDay(
        int Day,
        string? Shift,
        DateTime? CheckIn,
        DateTime? CheckOut,
        decimal? LateEarlyHours,
        decimal? OvertimeHours)
    {
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyList<DateTime>? AdditionalPunches { get; init; }
    }

    public sealed record HRMBangCongEmployeeOption(string EmployeeCode, string? EmployeeName);

    public sealed record HRMBangCongEmployeeOptionsPage(
        IReadOnlyList<HRMBangCongEmployeeOption> Items,
        bool HasMore);

    public sealed record HRMBangCongDepartmentOption(long Id, string? Name, string LocalizedName);
}
