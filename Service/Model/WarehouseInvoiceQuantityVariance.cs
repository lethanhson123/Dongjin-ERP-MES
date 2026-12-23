namespace Service.Model
{
    // Model riêng cho màn hình chênh lệch số lượng theo phiếu nhập và vật liệu.
    public sealed class WarehouseInvoiceQuantityVariance
    {
        public long ID { get; set; }
        public long? WarehouseInputID { get; set; }
        public string? WarehouseInputCode { get; set; }
        public long? MaterialID { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public long? CategoryFamilyID { get; set; }
        public string? CategoryFamilyName { get; set; }
        public string? FileName { get; set; }
        public string? OriginalEquipmentManufacturer { get; set; }
        public long? SupplierID { get; set; }
        public string? SupplierName { get; set; }
        public long? InvoiceInputID { get; set; }
        public string? InvoiceInputCode { get; set; }
        public decimal? QuantitySNP { get; set; }
        public decimal? Quantity00 { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? QuantityActual { get; set; }
        public decimal? QuantityInvoice { get; set; }
        public long? CategoryDepartmentID { get; set; }
    }
}
