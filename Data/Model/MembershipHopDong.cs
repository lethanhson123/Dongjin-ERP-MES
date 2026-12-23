namespace Data.Model
{
    public partial class MembershipHopDong : BaseModel
    {
        public long? CategoryHRMTaiLieuID { get; set; }
        public string? CategoryHRMTaiLieuName { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? Day { get; set; }
        public int? Hour { get; set; }
        public int? Salary { get; set; }
        public int? SalaryTotal { get; set; }
        public int? SalaryDay { get; set; }
        public int? SalaryHour { get; set; }

        public MembershipHopDong()
        {
            DateBegin = GlobalHelper.InitializationDateTime;
            DateEnd = GlobalHelper.InitializationDateTime;
            Day = 26;
            Hour = 8;
            Salary = 5000000;
            SalaryTotal = 5000000;
        }
    }
}

