namespace RDService.Model
{
    public sealed class AnnualLeaveOverviewEmployeeOptionsFilter
    {
        public long CompanyID { get; set; }
        public long? DepartmentID { get; set; }
        public List<long>? DepartmentIds { get; set; }
        public bool? IsOffice { get; set; }
        public string? SearchString { get; set; }
        public string? EmployeeSearchString { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; } = 20;
    }
}
