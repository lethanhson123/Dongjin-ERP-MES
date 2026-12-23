namespace Data.Model
{
    public partial class BOMConvertToMaterialDetail : BaseModel
    {
        public bool? IsSync { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialCode { get; set; }
        public string? MaterialName { get; set; }
        public decimal? Quantity { get; set; }
        public int? Quantity01 { get; set; }
        public BOMConvertToMaterialDetail()
        {
        }
    }
}

