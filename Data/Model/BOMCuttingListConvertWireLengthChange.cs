namespace Data.Model
{
    public partial class BOMCuttingListConvertWireLengthChange : BaseModel
    {
        public string LeadNo { get; set; } = string.Empty;
        public string Cir_no { get; set; } = string.Empty;
        public decimal OriginalLength { get; set; }
        public decimal ChangedLength { get; set; }
    }
}
