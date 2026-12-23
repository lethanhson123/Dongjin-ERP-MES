namespace Service.Model
{
    // Model riêng cho màn hình WarehouseStockByMaterial, không map DB.
    public sealed class WarehouseStockByMaterial
    {
        public long ID { get; set; }
        public long? ParentID { get; set; }
        public long? CompanyID { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public int? Action { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public long? CategoryFamilyID { get; set; }
        public string? CategoryFamilyName { get; set; }
        public decimal? QuantitySNP { get; set; }
        public long? SupplierID { get; set; }
        public string? SupplierName { get; set; }
        public decimal? QuantityInput00 { get; set; }
        public decimal? QuantityOutput00 { get; set; }
        public decimal? Quantity00 { get; set; }
        public string? FileName { get; set; }
        public string? Description { get; set; }
        public DateTime? DateScan { get; set; }
    }
}
