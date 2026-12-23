namespace Data.Model
{
    public partial class BOMConvertToMaterial : BaseModel
    {
        public DateTime? Date { get; set; }
        public long? BOMID { get; set; }
        public string? BOMECN { get; set; }
        public string? BOMVersion { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialCode { get; set; }
        public string? MaterialName { get; set; }
        public int? Quantity { get; set; }

        public BOMConvertToMaterial()
        {
        }
    }
}

