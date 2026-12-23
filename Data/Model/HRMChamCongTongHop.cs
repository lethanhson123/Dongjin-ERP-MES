namespace Data.Model
{
    public class HRMChamCongTongHop
    {
        public long? CompanyID { get; set; }
        public bool? IsOffice { get; set; }
        public bool? IsAll { get; set; }
        public DateTime? Date { get; set; }
        public long? MembershipID { get; set; }
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public long? CategoryHRMPhongBanID { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public long? CategoryHRMCaLamViecID { get; set; }
        public string? CategoryHRMCaLamViecName { get; set; }
        public string? StandardCheckIn { get; set; }
        public string? StandardCheckOut { get; set; }
        public string? CheckIn01 { get; set; }
        public string? CheckOut01 { get; set; }
        public string? CheckIn02 { get; set; }
        public string? CheckOut02 { get; set; }
        public string? CheckIn03 { get; set; }
        public string? CheckOut03 { get; set; }
        public double StandardHour { get; set; }
        public double ActualHour { get; set; }
        public double Workday { get; set; }
        public double LateMinutes { get; set; }
        public double EarlyLeaveMinutes { get; set; }
        public double OvertimeHourThucTe { get; set; }
        public double OvertimeHourChamCong { get; set; }
        public decimal OvertimeHour { get; set; }
        public decimal OvertimeHour150 { get; set; }
        public decimal OvertimeHour185 { get; set; }
        public decimal OvertimeHour210 { get; set; }
        public decimal OvertimeHour200 { get; set; }
        public decimal OvertimeHour270 { get; set; }
        public decimal OvertimeHour300 { get; set; }
        public string? Status { get; set; }
        public string? LeaveStatus { get; set; }
        public string? LeaveFromTime { get; set; }
        public string? LeaveToTime { get; set; }
    }
}
