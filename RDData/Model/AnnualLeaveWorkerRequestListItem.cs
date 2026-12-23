namespace RDData.Model;

public class AnnualLeaveWorkerRequestListItem
{
    public int WorkerRequestId { get; set; }
    public int ApprovalRequestId { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public string CreatedByDepartment { get; set; } = string.Empty;
    public List<string> WorkerDepartments { get; set; } = new();
    public int EmployeeCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
