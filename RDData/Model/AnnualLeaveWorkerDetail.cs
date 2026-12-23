namespace RDData.Model
{
    public class AnnualLeaveWorkerDetail
    {
        public int Id { get; set; }
        public int AnnualLeaveWorkerRequestId { get; set; }
        public long MembershipId { get; set; }
        public string EmployeeCode { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public long? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public DateTime? FromDate { get; set; }
        public TimeSpan? FromTime { get; set; }
        public DateTime? ToDate { get; set; }
        public TimeSpan? ToTime { get; set; }
        public decimal? LeaveDays { get; set; }
        public string? LeaveType { get; set; }
        public string? LeaveReason { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedDate { get; set; }

        public AnnualLeaveWorkerRequest AnnualLeaveWorkerRequest { get; set; } = null!;
    }
}
