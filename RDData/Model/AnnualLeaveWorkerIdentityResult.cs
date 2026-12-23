namespace RDData.Model;

public class AnnualLeaveWorkerIdentityResult
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
    public int ContactPersonId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public bool Success => StatusCode == 200 && ContactPersonId > 0;
}
