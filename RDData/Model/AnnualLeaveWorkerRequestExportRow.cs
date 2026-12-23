namespace RDData.Model;

public class AnnualLeaveWorkerRequestExportRow
{
    public int WorkerRequestId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public DateTime? FromDate { get; set; }
    public TimeSpan? FromTime { get; set; }
    public DateTime? ToDate { get; set; }
    public TimeSpan? ToTime { get; set; }
    public decimal? LeaveDays { get; set; }
    public string? LeaveType { get; set; }
    public string? LeaveReason { get; set; }
}
