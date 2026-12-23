namespace RDService.Model
{
    public class AnnualLeaveBalanceAdjustDto
    {
        public long CompanyID { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public int Year { get; set; }
        public string AdjustmentType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
    }
}
