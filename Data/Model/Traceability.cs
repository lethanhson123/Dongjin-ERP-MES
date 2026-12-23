namespace Data.Model
{
    public partial class Traceability : BaseModel
    {
        public long? BOMID { get; set; }
        public string? BOMECN { get; set; }
        public string? BOMECNVersion { get; set; }
        public DateTime? Date { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialCode { get; set; }
        public string? Barcode { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? BundleSize { get; set; }
        public long? MESID { get; set; }
        public bool? IsLeadNo { get; set; }
        public bool? IsSPST { get; set; }
        public bool? IsFinishGoods { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? POID { get; set; }
        public string? POCode { get; set; }
        public string? WorkOrder { get; set; }
        public string? Code01 { get; set; }
        public string? Code02 { get; set; }
        public string? Code03 { get; set; }
        public string? Code04 { get; set; }
        public string? Code05 { get; set; }
        public string? Code06 { get; set; }
        public string? Code07 { get; set; }
        public string? Code08 { get; set; }
        public string? Code09 { get; set; }
        public Traceability()
        {
            IsLeadNo = false;
            IsSPST = false;
            IsFinishGoods = false;
        }
    }
}

