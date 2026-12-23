using System.Collections.Generic;

namespace RDData.Model;

/// <summary>
/// Dữ liệu phiếu nghỉ phép công nhân cho HRM, gồm người xem và metadata nhân sự hiện tại.
/// Không trả đường dẫn vật lý của file đính kèm.
/// </summary>
public class AnnualLeaveWorkerDraftResult
{
    public int ApprovalRequestId { get; set; }
    public int WorkerRequestId { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public long CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public string CreatedByAvatarUrl { get; set; } = string.Empty;
    public string CreatedByPicture { get; set; } = string.Empty;
    public string CreatedByEmployeeCode { get; set; } = string.Empty;
    public string CreatedByDepartmentName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanCopy { get; set; }
    public bool CanSubmit { get; set; }
    public bool CanRecall { get; set; }
    public List<AnnualLeaveWorkerAttachmentInfo> Attachments { get; set; } = new();
    public List<AnnualLeaveWorkerDraftDetail> Details { get; set; } = new();
    public List<AnnualLeaveWorkerDraftApprover> Approvers { get; set; } = new();
    public List<AnnualLeaveWorkerDraftViewer> Viewers { get; set; } = new();
    public List<AnnualLeaveWorkerHistoryItem> Histories { get; set; } = new();
}

public class AnnualLeaveWorkerHistoryItem
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PerformedByName { get; set; }
    public DateTime ActionDate { get; set; }
}

public class AnnualLeaveWorkerAttachmentInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public long Size { get; set; }
}

public class AnnualLeaveWorkerDraftDetail
{
    public bool Exists { get; set; }
    public bool? IsActive { get; set; }
    public long? CurrentCompanyId { get; set; }
    public bool? IsWorker { get; set; }
    public int Id { get; set; }
    public long MembershipId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public long? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public DateTime? FromDate { get; set; }
    public TimeSpan? FromTime { get; set; }
    public DateTime? ToDate { get; set; }
    public TimeSpan? ToTime { get; set; }
    public decimal? LeaveDays { get; set; }
    public string? LeaveType { get; set; }
    public string? LeaveReason { get; set; }
    public int SortOrder { get; set; }
}

public class AnnualLeaveWorkerDraftApprover
{
    public bool Exists { get; set; }
    public bool? IsActive { get; set; }
    public int ApproverId { get; set; }
    public string ApproverName { get; set; } = string.Empty;
    public string ApproverPicture { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public long? DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string? ApproverRole { get; set; }
    public int Sequence { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class AnnualLeaveWorkerDraftViewer
{
    public int ViewerId { get; set; }
    public string ViewerName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string Picture { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;
    public bool Exists { get; set; }
    public bool? IsActive { get; set; }
}
