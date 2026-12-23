namespace RDService.Interface;

public interface IAnnualLeaveWorkerEmailService
{
    Task SendApprovalRequestEmailAsync(string toEmail, string toName, string requestCode,
        string title, string requesterName, int approvalRequestId, string language = "vn");
}
