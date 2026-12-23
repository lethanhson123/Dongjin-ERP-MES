namespace RDService.Model
{
    public sealed class AnnualLeaveOverviewDto
    {
        public long MembershipId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public long? DepartmentId { get; set; }
        public string LocalizedDepartmentName { get; set; } = string.Empty;
        public DateTime? OpeningDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal MonthlyAccruedDays { get; set; }
        public decimal SeniorityLeaveDays { get; set; }
        public decimal UsedLeaveDays { get; set; }
        public decimal ManualAdjustmentDays { get; set; }
        public decimal CurrentBalance { get; set; }
    }
}
