namespace Service.Model
{
    // Model riêng cho màn hình WarehouseStockByValue, không map DB.
    public sealed class WarehouseStockByValue
    {
        // Field cho bảng chính ngoài màn hình.
        public long ID { get; set; }
        public long? ParentID { get; set; }
        public long? CompanyID { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public int? Action { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public long? CategoryFamilyID { get; set; }
        public string? CategoryFamilyName { get; set; }
        public decimal? QuantitySNP { get; set; }
        public long? SupplierID { get; set; }
        public string? SupplierName { get; set; }
        public long? InvoiceInputID { get; set; }
        public string? InvoiceInputIDList { get; set; }
        public string? InvoiceInputCodeList { get; set; }
        public long? CategoryUnitID { get; set; }
        public string? CategoryUnitName { get; set; }
        public decimal? QuantityInput00 { get; set; }
        public decimal? QuantityOutput00 { get; set; }
        public decimal? Quantity00 { get; set; }
        public string? FileName { get; set; }

        // Field cho modal Total Price detail theo từng dòng barcode.
        public string? InvoiceInputCode { get; set; }
        public DateTime? UpdateDate { get; set; }
        public DateTime? DateScan { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialName { get; set; }
        public long? BarcodeID { get; set; }
        public string? Barcode { get; set; }
        public string? ProductionCode { get; set; }
        public long? ProductID { get; set; }
        public decimal? QuantityInventory { get; set; }
        public decimal? QuantityOutput { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalFinal { get; set; }
        public decimal? TotalPrice { get; set; }
    }
}
