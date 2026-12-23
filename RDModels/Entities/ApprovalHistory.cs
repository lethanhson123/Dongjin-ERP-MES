using System;

namespace RDModels.Entities;

/// <summary>
/// Bảng [ApprovalHistory] thuộc DB RaD_DB — nhật ký hành động trên một yêu cầu duyệt.
/// </summary>
public partial class ApprovalHistory
{
    public int Id { get; set; }

    public int ApprovalRequestId { get; set; }

    public string Action { get; set; } = null!;

    public string? Description { get; set; }

    public int? PerformedBy { get; set; }

    public string? PerformedByName { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public DateTime ActionDate { get; set; }

    public virtual ApprovalRequest ApprovalRequest { get; set; } = null!;
}
