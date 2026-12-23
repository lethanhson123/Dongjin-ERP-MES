namespace Service.Model
{
    public class SalaryImportRow
    {
        public int ExcelRow { get; set; }
        public string? MembershipCode { get; set; }
        public string? CompanyName { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public Dictionary<string, decimal?> Values { get; set; } = new();
    }
}
