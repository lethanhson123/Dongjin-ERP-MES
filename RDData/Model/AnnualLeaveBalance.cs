namespace RDData.Model
{
    public class AnnualLeaveBalance
    {
        public int Id { get; set; }
        public string? EmployeeCode { get; set; }
        public long? CompanyId { get; set; }
        public int Year { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateTime? OpeningDate { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
