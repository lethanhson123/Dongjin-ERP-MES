namespace Service.Model
{
    // Tiến độ xử lý theo từng đợt import, dùng cho màn hình hiển thị progress
    public class BOMConvertToMaterialProgress
    {
        public string Code { get; set; } = string.Empty;
        public int Total { get; set; }
        public int Processed { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
