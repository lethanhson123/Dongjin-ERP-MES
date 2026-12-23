namespace RDService.Model
{
    public class AnnualLeaveBalanceHistoryDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public long? DepartmentId { get; set; }
        public string LocalizedDepartmentName { get; set; } = string.Empty;
        public string? ChangeType { get; set; }
        public decimal OldBalance { get; set; }
        public decimal ChangeAmount { get; set; }
        public decimal NewBalance { get; set; }
        public string? Reason { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
    }
}
