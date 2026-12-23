namespace Data.Model
{
    public partial class WarehouseInputDetailBarcodeMaterial : BaseModel
    {

        public long? WarehouseInputDetailBarcodeID { get; set; }
        public long? CategoryMaterialID { get; set; }
        public string? CategoryMaterialName { get; set; }
        public long? MaterialID01 { get; set; }
        public string? MaterialName01 { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialName { get; set; }
        public long? CategoryUnitID { get; set; }
        public string? CategoryUnitName { get; set; }
        public decimal? Quantity { get; set; }
        public long? BOMID { get; set; }
        public string? ECN { get; set; }
        public string? BOMECNVersion { get; set; }
        public DateTime? BOMDate { get; set; }
        public string? Barcode { get; set; }
        public long? MESID { get; set; }
        public long? ORDER_IDX { get; set; }
        public long? TORDER_BOM_IDX { get; set; }
        public long? InvoiceInputID { get; set; }
        public string? InvoiceInputName { get; set; }
        public DateTime? Date { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public long? WarehouseInputDetailBarcodeIDMaterial { get; set; }
        public WarehouseInputDetailBarcodeMaterial()
        {
        }
    }
}

