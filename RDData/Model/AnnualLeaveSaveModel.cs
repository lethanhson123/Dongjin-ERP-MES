namespace RDData.Model
{
    public class AnnualLeaveSaveModel
    {
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public int? DepartmentId { get; set; }
        public string? SupervisorName { get; set; }
        public int? CreatedBy { get; set; }
        public int Year { get; set; }
        public string? LeaveType { get; set; }
        public string? LeaveReason { get; set; }
        public string? Notes { get; set; }
        public decimal? TotalLeaveDays { get; set; }
        public List<AnnualLeaveDetailSaveModel> Details { get; set; } = new();
        public List<AnnualLeaveApproverSaveModel> Approvers { get; set; } = new();
        public List<AnnualLeaveViewerSaveModel> Viewers { get; set; } = new();
    }

    public class AnnualLeaveDetailSaveModel
    {
        public DateTime? FromDate { get; set; }
        public string? FromTime { get; set; }
        public DateTime? ToDate { get; set; }
        public string? ToTime { get; set; }
        public string? LeaveType { get; set; }
        public decimal LeaveDays { get; set; }
        public string? LeaveReason { get; set; }
    }

    public class AnnualLeaveApproverSaveModel
    {
        public string? UserName { get; set; }
        public string? Role { get; set; }
        public int? Order { get; set; }
    }

    public class AnnualLeaveViewerSaveModel
    {
        public string? UserName { get; set; }
    }
}
