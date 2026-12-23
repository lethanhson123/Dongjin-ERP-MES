namespace RDData.Model;

public class AnnualLeaveWorkerSaveResult
{
    public int StatusCode { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int ApprovalRequestId { get; set; }
    public int WorkerRequestId { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public string? Status { get; set; }
    public bool ApprovalSaved { get; set; }
    public bool BusinessDataSaved { get; set; }
    public string? FailedStep { get; set; }
    public bool OutcomeUncertain { get; set; }
    public string? EmailWarning { get; set; }
}
