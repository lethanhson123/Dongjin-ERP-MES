namespace Data.Model
{
    public partial class MaterialConvertQuantityBarcode : BaseModel
    {
        public long? WarehouseInputDetailBarcodeID { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialCode { get; set; }
        public decimal? Quantity { get; set; }
        public string? Barcode { get; set; }
        public long? MaterialID01 { get; set; }
        public string? MaterialCode01 { get; set; }
        public decimal? Quantity01 { get; set; }
        public MaterialConvertQuantityBarcode()
        {
            Active = true;
        }
    }
}

