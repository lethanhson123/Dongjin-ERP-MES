namespace RDData.Model;

/// <summary>
/// Kết quả tạo nháp nghỉ phép công nhân cho HRM.
/// Lỗi identity/nghiệp vụ trả về StatusCode khác 200 kèm ErrorCode và Message.
/// </summary>
public class AnnualLeaveWorkerCreateDraftResult
{
    public int StatusCode { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int ApprovalRequestId { get; set; }
    public int WorkerRequestId { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public long CompanyId { get; set; }
    public long? CreatedByDepartmentId { get; set; }
    public string? CreatedByDepartmentName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? CreatorName { get; set; }

    public bool Success => StatusCode == 200 && ApprovalRequestId > 0 && WorkerRequestId > 0;
}
