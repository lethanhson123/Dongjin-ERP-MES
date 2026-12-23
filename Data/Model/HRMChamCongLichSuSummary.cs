namespace Data.Model
{
    public class HRMChamCongLichSuSummary
    {
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public bool? HasFingerprint { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public DateTime? Date { get; set; }
        public string? DayOfWeek { get; set; }
        public string? CheckIn01 { get; set; }
        public string? CheckOut01 { get; set; }
        public string? CheckIn02 { get; set; }
        public string? CheckOut02 { get; set; }
        public string? CheckIn03 { get; set; }
        public string? CheckOut03 { get; set; }
        public double Workday { get; set; }
        public double Hour { get; set; }
        public double WorkdayPlus { get; set; }
        public double HourPlus { get; set; }
        public double LateMinutes { get; set; }
        public double EarlyLeaveMinutes { get; set; }
        public string? Overtime01 { get; set; }
        public string? Overtime02 { get; set; }
        public string? Overtime03 { get; set; }
        public string? ShiftName { get; set; }
        public string? Symbol { get; set; }
        public string? SymbolPlus { get; set; }
        public double TotalHour { get; set; }
        public string? CategoryHRMSuatAnName { get; set; }
        public string? CategoryHRMPhongBanNameAtCheckout { get; set; }
    }
}
