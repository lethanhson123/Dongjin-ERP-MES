namespace RDData.Model;

public class AnnualLeaveWorkerPrintResult
{
    public int ApprovalRequestId { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public long CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public int? StoragePeriod { get; set; }
    public string? CreatedByName { get; set; }
    public string? CreatedByEmployeeCode { get; set; }
    public string? CreatedByDepartmentName { get; set; }
    public string? CreatedBySignature { get; set; }
    public DateTime CreatedDate { get; set; }
    public List<AnnualLeaveWorkerPrintDetail> Details { get; set; } = new();
    public List<AnnualLeaveWorkerPrintApprover> Approvers { get; set; } = new();
}

public record AnnualLeaveWorkerPrintDetail(string EmployeeCode, string EmployeeName, string? DepartmentName,
    DateTime? FromDate, TimeSpan? FromTime, DateTime? ToDate, TimeSpan? ToTime,
    decimal? LeaveDays, string? LeaveType, string? LeaveReason);

public class AnnualLeaveWorkerPrintApprover
{
    public int ApproverId { get; set; }
    public string? ApproverName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? DepartmentName { get; set; }
    public string? Position { get; set; }
    public string? Responsibilities { get; set; }
    public string? ApproverRole { get; set; }
    public int Sequence { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? ApprovedDate { get; set; }
    public string? SignatureImage { get; set; }
}
