using System;
using System.Collections.Generic;

namespace RDModels.Entities;

/// <summary>
/// Bảng [ApprovalRequest] thuộc DB RaD_DB — yêu cầu phê duyệt.
/// API.RD chỉ đọc/ghi 3 quan hệ con: Approvers, Histories, và người tạo.
/// </summary>
public partial class ApprovalRequest
{
    public int Id { get; set; }

    public string RequestCode { get; set; } = null!;

    public string? DocumentTitle { get; set; }

    public string Title { get; set; } = null!;

    public int? StoragePeriod { get; set; }

    public string? Type { get; set; }

    public int? Department_Id { get; set; }

    public string? Content { get; set; }

    public string? ProjectCode { get; set; }

    public string? PONumber { get; set; }

    public string? Description { get; set; }

    public int? TemplateId { get; set; }

    public int CreatedBy { get; set; }

    public int? RelatedVehicleId { get; set; }

    public string? RelatedModule { get; set; }

    public int? RelatedId { get; set; }

    public string Status { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public DateTime? SubmitDate { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public bool IsDeleted { get; set; }

    // ── Navigation ─────────────────────────────────────────────────────
    public virtual ICollection<ApprovalApprover> ApprovalApprovers { get; set; } = new List<ApprovalApprover>();

    public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; } = new List<ApprovalHistory>();
}
