namespace Data.Model
{
    public partial class BOMTaktTime : BaseModel
    {
        public string? Vehicle { get; set; }
        public string? Family { get; set; }
        public int? BOMCount { get; set; }
        public decimal? Quantity00 { get; set; }
        public decimal? Quantity01 { get; set; }
        public decimal? Quantity02 { get; set; }
        public decimal? Quantity03 { get; set; }

        public BOMTaktTime()
        {
        }
    }
}

