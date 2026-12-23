namespace Service.Model
{
    public sealed class SalaryImportPreviewResult
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public List<SalaryImportRow> List { get; set; } = new();
    }
}
