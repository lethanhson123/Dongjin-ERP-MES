namespace Data.Model
{
    /// <summary>
    /// Ghi nhận một người đang giữ tài sản bị bỏ khỏi chuỗi phê duyệt.
    /// Lý do là bắt buộc và được lưu lại để audit + hiển thị cho người duyệt trên RAD.
    /// </summary>
    public partial class EAMAssetTransferSkip : BaseModel
    {
        public long? TransferRequestID { get; set; }
        public string? SkippedUserId { get; set; }
        public string? SkippedUserName { get; set; }
        public long? SkippedAssetID { get; set; }
        public string? SkippedAssetCode { get; set; }
        /// <summary>Lý do bỏ qua — bắt buộc, không được rỗng.</summary>
        public string? Reason { get; set; }
        public EAMAssetTransferSkip()
        {
            Active = true;
        }
    }
}
