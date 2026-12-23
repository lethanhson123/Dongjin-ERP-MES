namespace Data.Model
{
    public partial class TraceabilityHistory : BaseModel
    {
        public long? MaterialID { get; set; }
        public string? MaterialCode { get; set; }
        public string? Barcode { get; set; }
        public DateTime? Date { get; set; }
        public long? MESID { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public long? WarehouseOutputDetailBarcodeID { get; set; }
        public long? WarehouseOutputID { get; set; }
        public long? POID { get; set; }
        public string? POCode { get; set; }
        public long? BOMID { get; set; }
        public string? BOMECN { get; set; }
        public string? BOMCode { get; set; }
        public long? ProductionOrderOutputScheduleID { get; set; }
        public string? WorkOrder { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Quantity01 { get; set; }
        public decimal? Quantity02 { get; set; }
        public decimal? QuantityActual { get; set; }
        public decimal? Quantity03 { get; set; }
        public decimal? Quantity04 { get; set; }
        public decimal? Quantity05 { get; set; }
        public decimal? QuantityGAP { get; set; }
        public TraceabilityHistory()
        {
        }
    }
}

