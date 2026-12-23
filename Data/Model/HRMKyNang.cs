namespace Data.Model
{
    public partial class HRMKyNang : BaseModel
    {

        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public decimal? Quantity01 { get; set; }
        public decimal? Quantity02 { get; set; }
        public decimal? Quantity03 { get; set; }
        public decimal? Quantity04 { get; set; }
        public decimal? Quantity05 { get; set; }
        public decimal? Quantity06 { get; set; }
        public decimal? Quantity07 { get; set; }
        public decimal? Quantity08 { get; set; }
        public bool? IsSync { get; set; }
        public HRMKyNang()
        {
        }
    }
}

