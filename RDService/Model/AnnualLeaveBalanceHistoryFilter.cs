namespace RDService.Model
{
    public class AnnualLeaveBalanceHistoryFilter
    {
        public long CompanyID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public long? DepartmentID { get; set; }
        public List<long>? DepartmentIds { get; set; }
        public List<string>? EmployeeCodes { get; set; }
        public List<string>? ChangeTypes { get; set; }
        public bool? IsOffice { get; set; }
        public string? SearchString { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; } = 20;
        public string Language { get; set; } = "en";

        public const int MaximumEmployeeCodeCount = 500;

        public List<string> GetNormalizedEmployeeCodes()
        {
            if (EmployeeCodes?.Count > MaximumEmployeeCodeCount)
            {
                throw new ArgumentException($"Chỉ được lọc tối đa {MaximumEmployeeCodeCount} mã nhân viên.");
            }
            return (EmployeeCodes ?? new List<string>())
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Select(code => code.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public List<long> GetEffectiveDepartmentIds()
        {
            if (DepartmentIds != null)
            {
                return DepartmentIds.Where(id => id > 0).Distinct().ToList();
            }
            return DepartmentID.HasValue && DepartmentID.Value > 0
                ? new List<long> { DepartmentID.Value }
                : new List<long>();
        }
    }
}
