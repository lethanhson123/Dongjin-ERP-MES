namespace Data.Model
{
    /// <summary>
    /// Danh mục máy chấm công (IP/Port kết nối).
    /// Quy ước: Name = tên máy, Description = IP máy, Note = Port máy.
    /// </summary>
    public partial class HRMMayChamCong : BaseModel
    {
        public string? Person { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public HRMMayChamCong()
        {
            Active = Active ?? true;
            SortOrder = SortOrder ?? 1;
        }
    }
}
