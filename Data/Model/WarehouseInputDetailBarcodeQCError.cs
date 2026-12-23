namespace Data.Model
{
    public partial class WarehouseInputDetailBarcodeQCError : BaseModel
    {
        public long? WarehouseInputDetailBarcodeID { get; set; }
        public long? CategoryQCErrorID { get; set; }
        public decimal? Quantity { get; set; }

        public WarehouseInputDetailBarcodeQCError()
        {
            Quantity = GlobalHelper.InitializationNumber;
        }
    }
}

