namespace RDData.Model;

public class AnnualLeaveWorkerSaveModel
{
    public int ApprovalRequestId { get; set; }
    public string Title { get; set; } = string.Empty;
    public long CompanyId { get; set; }
    public List<int>? AttachmentsToRemove { get; set; }
    public List<AnnualLeaveWorkerDetailSaveModel> Details { get; set; } = new();
    public List<AnnualLeaveWorkerApproverSaveModel> Approvers { get; set; } = new();
    public List<AnnualLeaveWorkerViewerSaveModel> Viewers { get; set; } = new();
}

public class AnnualLeaveWorkerDetailSaveModel
{
    public long? MembershipId { get; set; }
    public DateTime? FromDate { get; set; }
    public string? FromTime { get; set; }
    public DateTime? ToDate { get; set; }
    public string? ToTime { get; set; }
    public string? LeaveType { get; set; }
    public string? LeaveReason { get; set; }
    public int SortOrder { get; set; }
}

public class AnnualLeaveWorkerApproverSaveModel
{
    // UserId là ContactPersonId RAD, không phải MembershipId ERP.
    public int UserId { get; set; }
    public string Role { get; set; } = "Approver";
    public int Order { get; set; }
    public int? DepartmentId { get; set; }
}

public class AnnualLeaveWorkerViewerSaveModel
{
    public int UserId { get; set; }
    public int? DepartmentId { get; set; }
}
