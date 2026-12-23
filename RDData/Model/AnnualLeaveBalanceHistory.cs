namespace RDData.Model
{
    public class AnnualLeaveBalanceHistory
    {
        public int Id { get; set; }
        public string? EmployeeCode { get; set; }
        public long? CompanyId { get; set; }
        public int Year { get; set; }
        public string? ChangeType { get; set; }
        public decimal OldBalance { get; set; }
        public decimal ChangeAmount { get; set; }
        public decimal NewBalance { get; set; }
        public string? Reason { get; set; }
        public int? AnnualLeaveRequestId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
    }
}
