namespace Data.Model
{
    public partial class HRMQuanLyCongViec : BaseModel
    {
        public long? MembershipID { get; set; }
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public string? MembershipFileName { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryPositionID { get; set; }
        public string? CategoryPositionName { get; set; }
        public long? CategoryStatusID { get; set; }
        public string? CategoryStatusName { get; set; }
        public int Complete { get; set; } 
        public int Point { get; set; }
        public DateTime? DateBegin { get; set; }

        public DateTime? DateEnd { get; set; }

        public HRMQuanLyCongViec()
        {
            Complete = 0;
            Point = 0;
            DateBegin = GlobalHelper.InitializationDateTime;
            CreateDate = GlobalHelper.InitializationDateTime;
        }
    }
}
