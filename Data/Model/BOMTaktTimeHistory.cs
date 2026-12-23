namespace Data.Model
{
    public partial class BOMTaktTimeHistory : BaseModel
    {
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public decimal? QuantityGAP { get; set; }
        public decimal? Quantity00 { get; set; }
        public decimal? Quantity01 { get; set; }
        public decimal? Quantity02 { get; set; }
        public decimal? Quantity03 { get; set; }
        public decimal? Quantity04 { get; set; }
        public decimal? Quantity05 { get; set; }
        public decimal? Quantity06 { get; set; }

        public BOMTaktTimeHistory()
        {
        }
    }
}

