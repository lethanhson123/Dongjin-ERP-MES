namespace Data.Model
{
    /// <summary>
    /// Lịch sử tiến trình kéo dữ liệu từ máy chấm công.
    /// Date là thời điểm chạy; DateBegin/DateEnd là khoảng dữ liệu cần lấy.
    /// </summary>
    public partial class HRMMayChamCongTienTrinh : BaseModel
    {
        public string? Person { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string? Status { get; set; }
        public string? IPMay { get; set; }
    }
}