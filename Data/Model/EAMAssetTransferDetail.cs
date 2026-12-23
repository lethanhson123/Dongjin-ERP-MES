namespace Data.Model
{
    /// <summary>
    /// Một dòng tài sản trong phiếu điều chuyển.
    /// Lưu snapshot trạng thái nguồn tại thời điểm lập phiếu để phát hiện
    /// tài sản đã bị thay đổi trước khi áp dụng.
    /// </summary>
    public partial class EAMAssetTransferDetail : BaseModel
    {
        public long? TransferRequestID { get; set; }
        public long? AssetID { get; set; }
        public string? AssetCode { get; set; }
        public string? AssetName { get; set; }
        // ── Snapshot nguồn (tại thời điểm lập phiếu) ──────────────────────────
        public string? FromUserID { get; set; }
        public string? FromUserName { get; set; }
        public long? FromLocationID { get; set; }
        public string? FromLocationName { get; set; }
        public string? FromDepartmentName { get; set; }
        // ── Đích (lấy từ header) ─────────────────────────────────────────────
        public string? ToUserID { get; set; }
        public string? ToUserName { get; set; }
        public long? ToLocationID { get; set; }
        public string? ToLocationName { get; set; }
        public string? ToDepartmentName { get; set; }
        public string? AssetStatusAtRequest { get; set; }
        public int? AssetRowVersionAtRequest { get; set; }
        /// <summary>PendingApproval | Applied | ApplyFailed | Cancelled. Khớp cột ảo PendingGuard để chặn trùng ở mức DB.</summary>
        public string? ApplyStatus { get; set; }
        /// <summary>
        /// Cột ảo (generated stored) bên DB = AssetID khi dòng đang chờ duyệt, NULL các trường hợp khác.
        /// Có UNIQUE KEY nên mỗi tài sản chỉ nằm trong một phiếu chờ duyệt tại một thời điểm.
        /// EF không được quản lý cột này.
        /// </summary>
        [NotMapped]
        public long? PendingGuard { get; set; }
        public EAMAssetTransferDetail()
        {
            Active = true;
        }
    }
}
