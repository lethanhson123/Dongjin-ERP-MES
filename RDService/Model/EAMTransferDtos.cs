using System;
using System.Collections.Generic;

namespace RDService.Model
{
    /// <summary>
    /// Một người duyệt trong chuỗi, sau khi resolve từ người giữ tài sản.
    /// </summary>
    public class ResolvedApprover
    {
        public int ContactPersonId { get; set; }
        public string? Name { get; set; }
        public int? DepartmentId { get; set; }
        /// <summary>Holder | Manual</summary>
        public string Source { get; set; } = "Holder";
        /// <summary>Các tài sản mà người này đang giữ (chỉ có nghĩa với Source = Holder).</summary>
        public List<long> AssetIds { get; set; } = new List<long>();
    }

    /// <summary>
    /// Kết quả resolve chuỗi duyệt từ người giữ. Warnings trả về UI để cảnh báo
    /// những tài sản không xác định được người giữ trong ContactPerson.
    /// </summary>
    public class HolderResolution
    {
        public List<ResolvedApprover> Approvers { get; set; } = new List<ResolvedApprover>();
        public List<string> Warnings { get; set; } = new List<string>();
    }

    /// <summary>Người giữ bị bỏ khỏi chuỗi duyệt, kèm lý do bắt buộc.</summary>
    public class SkipHolderModel
    {
        /// <summary>EmployeeCode của người giữ (khớp EAMAsset.CurrentUserID).</summary>
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Reason { get; set; }
    }

    /// <summary>Người duyệt chọn tay từ picker.</summary>
    public class ManualApproverModel
    {
        public int ContactPersonId { get; set; }
        public string? Name { get; set; }
        public int? DepartmentId { get; set; }
    }

    public class TransferPreviewModel
    {
        public List<long> AssetIds { get; set; } = new List<long>();
        public string? ToUserID { get; set; }
        public string? ToUserName { get; set; }
        public long? ToLocationID { get; set; }
        public string? ToLocationName { get; set; }
        public List<ManualApproverModel> ManualApprovers { get; set; } = new List<ManualApproverModel>();
        public List<int> ApproverOrder { get; set; } = new List<int>();
        public List<SkipHolderModel> SkippedHolders { get; set; } = new List<SkipHolderModel>();
    }

    public class TransferEligibleAssetDto
    {
        public long ID { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? CurrentUserID { get; set; }
        public string? CurrentUserName { get; set; }
        public long? CurrentLocationID { get; set; }
        public string? CurrentLocationName { get; set; }
        public string? Status { get; set; }
        public bool HasPendingTransfer { get; set; }
        public string? PendingTransferCode { get; set; }
    }

    public class TransferPreviewDto
    {
        public List<TransferEligibleAssetDto> Assets { get; set; } = new List<TransferEligibleAssetDto>();
        public List<ResolvedApprover> Approvers { get; set; } = new List<ResolvedApprover>();
        public List<string> Warnings { get; set; } = new List<string>();
        public List<string> Errors { get; set; } = new List<string>();
        public bool CanSubmit { get; set; }
    }

    public class CreateTransferRequestModel
    {
        public List<long> AssetIds { get; set; } = new List<long>();
        public string? Reason { get; set; }
        public string? ConditionNotes { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? ToUserID { get; set; }
        public string? ToUserName { get; set; }
        public long? ToDepartmentID { get; set; }
        public string? ToDepartmentName { get; set; }
        public long? ToLocationID { get; set; }
        public string? ToLocationName { get; set; }
        public List<ManualApproverModel> ManualApprovers { get; set; } = new List<ManualApproverModel>();
        public List<int> ApproverOrder { get; set; } = new List<int>();
        public List<SkipHolderModel> SkippedHolders { get; set; } = new List<SkipHolderModel>();
        /// <summary>Chống gửi trùng khi người dùng bấm "Gửi phê duyệt" hai lần.</summary>
        public string? IdempotencyKey { get; set; }
    }

    public class TransferOperationResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public long RequestId { get; set; }
        public string? Code { get; set; }
    }

    /// <summary>Bộ lọc màn danh sách phiếu điều chuyển.</summary>
    public class TransferListQuery
    {
        /// <summary>All | WaitingForMe | CreatedByMe | Applied | Rejected</summary>
        public string? Tab { get; set; } = "All";
        public string? SearchString { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class TransferKpiDto
    {
        public int All { get; set; }
        public int Pending { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
    }

    public class TransferListItemDto
    {
        public long ID { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? ApprovalRequestCode { get; set; }
        public string? ToUserName { get; set; }
        public string? ToLocationName { get; set; }
        public string? CreateUserName { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int AssetCount { get; set; }
    }

    public class TransferListResult
    {
        public List<TransferListItemDto> Items { get; set; } = new List<TransferListItemDto>();
        public int Total { get; set; }
        public TransferKpiDto Kpi { get; set; } = new TransferKpiDto();
    }

    public class TransferApproverDto
    {
        public int? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        public int? Sequence { get; set; }
        public string? Source { get; set; }
        public string? Status { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Comments { get; set; }
    }

    public class TransferDetailItemDto
    {
        public long ID { get; set; }
        public long? AssetID { get; set; }
        public string? AssetCode { get; set; }
        public string? AssetName { get; set; }
        public string? FromUserID { get; set; }
        public string? FromUserName { get; set; }
        public string? FromLocationName { get; set; }
        public string? ToUserID { get; set; }
        public string? ToUserName { get; set; }
        public string? ToLocationName { get; set; }
        public string? ApplyStatus { get; set; }
    }

    public class TransferSkipDto
    {
        public string? SkippedUserId { get; set; }
        public string? SkippedUserName { get; set; }
        public string? Reason { get; set; }
    }

    public class TransferDetailDto
    {
        public long ID { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? Reason { get; set; }
        public string? ConditionNotes { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? ToUserID { get; set; }
        public string? ToUserName { get; set; }
        public long? ToLocationID { get; set; }
        public string? ToLocationName { get; set; }
        public int? ApprovalRequestId { get; set; }
        public string? ApprovalRequestCode { get; set; }
        public string? ApprovalStatus { get; set; }
        public long? CreateUserID { get; set; }
        public string? CreateUserName { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string? RejectedReason { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string? ApplyFailedReason { get; set; }
        public long? ParentTransferRequestID { get; set; }
        public List<TransferDetailItemDto> Details { get; set; } = new List<TransferDetailItemDto>();
        public List<TransferApproverDto> Approvers { get; set; } = new List<TransferApproverDto>();
        public List<TransferSkipDto> Skips { get; set; } = new List<TransferSkipDto>();
    }
}
