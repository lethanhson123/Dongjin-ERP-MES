namespace RDData.Model;

public class AnnualLeaveWorkerExcelValidationResult
{
    public bool IsValid { get; set; }
    public int TotalRows { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<AnnualLeaveWorkerExcelRow> Rows { get; set; } = new();
}

public class AnnualLeaveWorkerExcelRow
{
    public int RowIndex { get; set; }
    public long? MembershipId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public long? DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string FromDate { get; set; } = string.Empty;
    public string FromTime { get; set; } = string.Empty;
    public string ToDate { get; set; } = string.Empty;
    public string ToTime { get; set; } = string.Empty;
    public string LeaveType { get; set; } = string.Empty;
    public string LeaveReason { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();
}
