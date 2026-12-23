namespace RDService.Model
{
    public class AnnualLeaveBalanceSyncFilter
    {
        public int Year { get; set; }
        public long CompanyID { get; set; }
        public string? EmployeeCode { get; set; }
    }
}
