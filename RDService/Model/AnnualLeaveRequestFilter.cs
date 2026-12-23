namespace RDService.Model
{
    public class AnnualLeaveRequestFilter
    {
        public long CompanyID { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string? SearchString { get; set; }
        public bool? IsOffice { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public List<string>? EmployeeCodes { get; set; }
        public List<long>? DepartmentIds { get; set; }
        public string? EmployeeSearchString { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }
    }

    public sealed class AnnualLeaveRequestEmployeeOptionDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string? EmployeeName { get; set; }
    }
}
