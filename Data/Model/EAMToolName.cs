namespace Data.Model
{
    /// <summary>
    /// Tên bổ sung của khuôn/Applicator do ME tự quản lý (quan hệ 1-N với <see cref="EAMTool"/>).
    ///
    /// Lý do tách bảng: dữ liệu gốc của khuôn (Applicator, Seq, Type, Gauge...) được đồng bộ
    /// từ MES và bị GHI ĐÈ mỗi lần sync. Các tên/mô tả do ME đặt cần được giữ lâu dài và có
    /// thể có nhiều loại (tên nội bộ, tên tiếng Anh, tên theo sản phẩm, theo khách hàng...),
    /// nên lưu thành các dòng riêng thay vì thêm cột vào EAMTool.
    /// </summary>
    public partial class EAMToolName : BaseModel
    {
        /// <summary>FK → EAMTool.ID</summary>
        public long? ToolID { get; set; }

        /// <summary>
        /// Loại tên: ME / English / Product / Customer / Other.
        /// Whitelist được kiểm tra ở tầng Service (xem EAMToolNameService).
        /// </summary>
        public string? NameType { get; set; }

        /// <summary>Ngôn ngữ của tên: vi / en / ko.</summary>
        public string? Language { get; set; }

        /// <summary>Nội dung tên do ME đặt.</summary>
        public string? NameValue { get; set; }

        /// <summary>Tên này có phải tên hiển thị chính trong cùng loại (NameType) hay không.</summary>
        public bool? IsPrimary { get; set; }

        public EAMToolName()
        {
            Active = true;
            IsPrimary = false;
        }
    }
}
