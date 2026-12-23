namespace Data.Model
{
    /// <summary>
    /// Header của một phiếu điều chuyển tài sản.
    /// Một phiếu áp dụng cho nhiều tài sản (xem EAMAssetTransferDetail).
    /// Tài sản KHÔNG thay đổi cho tới khi phiếu được phê duyệt hoàn toàn và áp dụng.
    /// </summary>
    public partial class EAMAssetTransferRequest : BaseModel
    {
        /// <summary>ID của ApprovalRequest bên DB RAD.</summary>
        public int? ApprovalRequestId { get; set; }
        /// <summary>Mã phiếu duyệt bên RAD, để hiển thị và tra cứu.</summary>
        public string? ApprovalRequestCode { get; set; }
        /// <summary>PendingApproval | Approved | Rejected | Applied | Cancelled | ApplyFailed</summary>
        public string? Status { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? Reason { get; set; }
        public string? ConditionNotes { get; set; }
        public string? ToUserID { get; set; }
        public string? ToUserName { get; set; }
        public long? ToDepartmentID { get; set; }
        public string? ToDepartmentName { get; set; }
        public long? ToLocationID { get; set; }
        public string? ToLocationName { get; set; }
        /// <summary>Phiếu gốc khi phiếu này được tạo lại từ một phiếu bị từ chối.</summary>
        public long? ParentTransferRequestID { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string? RejectedReason { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string? ApplyFailedReason { get; set; }
        /// <summary>Khoá chống gửi trùng do client sinh một lần cho mỗi lần mở form.</summary>
        public string? IdempotencyKey { get; set; }
        public EAMAssetTransferRequest()
        {
            Active = true;
        }
    }
}
