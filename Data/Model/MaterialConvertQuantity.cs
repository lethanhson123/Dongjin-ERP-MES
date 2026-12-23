namespace Data.Model
{
    public partial class MaterialConvertQuantity : BaseModel
    {
        public DateTime? Date { get; set; }
        public long? MaterialID { get; set; }        
        public string? MaterialCode { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityInventory { get; set; }
        public decimal? QuantityGAP { get; set; }
        public MaterialConvertQuantity()
        {
            Active = true;
        }
    }
}

