using System;

namespace RDModels.Entities;

/// <summary>
/// Bảng [ApprovalApprover] thuộc DB RaD_DB — một dòng = một người duyệt trong chuỗi.
/// </summary>
public partial class ApprovalApprover
{
    public int Id { get; set; }

    public int ApprovalRequestId { get; set; }

    public int ApproverId { get; set; }

    public int? ApproverDepartmentID { get; set; }

    public string? ApproverRole { get; set; }

    public int Sequence { get; set; }

    public string Status { get; set; } = null!;

    public string? Comments { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? SignatureImage { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime AssignedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ApprovalRequest ApprovalRequest { get; set; } = null!;
}
