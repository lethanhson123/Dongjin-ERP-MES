namespace RDService.Model
{
    public class AnnualLeaveBalanceDto
    {
        public long MembershipId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public long? DepartmentId { get; set; }
        public string LocalizedDepartmentName { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
        public DateTime? OpeningDate { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
