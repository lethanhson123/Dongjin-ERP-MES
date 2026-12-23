namespace Data.Model
{
    /// <summary>
    /// Một bước trong chuỗi phê duyệt của phiếu điều chuyển.
    /// Người giữ tài sản (Source = Holder) tự động đứng trước, người chọn qua
    /// modal (Source = Manual) theo sau. Tất cả đều là Approver thật bên RAD.
    /// </summary>
    public partial class EAMAssetTransferApprover : BaseModel
    {
        public long? TransferRequestID { get; set; }
        /// <summary>ID người dùng bên hệ RAD (ContactPerson.Id).</summary>
        public int? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        public int? ApproverDepartmentID { get; set; }
        /// <summary>Thứ tự duyệt, bắt đầu từ 1.</summary>
        public int? Sequence { get; set; }
        /// <summary>Holder (tự động từ người giữ) | Manual (chọn qua picker)</summary>
        public string? Source { get; set; }
        public EAMAssetTransferApprover()
        {
            Active = true;
        }
    }
}
