namespace Data.Model
{
    public partial class HRMChamCongNhatKyCount : BaseModel
    {
        public DateTime? Date { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public decimal? Count { get; set; }

        public HRMChamCongNhatKyCount()
        {
        }
    }
}

