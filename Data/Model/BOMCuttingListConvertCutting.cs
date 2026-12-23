namespace Data.Model
{
    public partial class BOMCuttingListConvertCutting : BaseModel
    {
        public long? BOMCuttingListConvertFileID { get; set; }

        public string? Project { get; set; }
        public string? Item { get; set; }
        public string? Group { get; set; }
        public string? Step1 { get; set; }
        public string? Step2 { get; set; }
        public string? Step3 { get; set; }
        public string? Step4 { get; set; }
        public decimal? Quantity { get; set; }
        public int? BundleSize { get; set; }
        public string? LeadNo { get; set; }
        public string? CombinationLeadNo { get; set; }
        public string? T1Dir { get; set; }
        public string? T1No { get; set; }
        public string? T1Auto { get; set; }
        public string? T2Dir { get; set; }
        public string? T2No { get; set; }
        public string? T2Auto { get; set; }
        public string? WLink { get; set; }
        public string? Term1 { get; set; }
        public string? REF1 { get; set; }
        public decimal? CCH1 { get; set; }
        public decimal? CCW1 { get; set; }
        public decimal? ICH1 { get; set; }
        public decimal? ICW1 { get; set; }
        public string? SS1 { get; set; }
        public string? Tube1 { get; set; }
        public decimal? Strip1 { get; set; }
        public string? WPartNo { get; set; }
        public string? WRNo { get; set; }
        public string? Wire { get; set; }
        public decimal? Diameter { get; set; }
        public string? Color { get; set; }
        public decimal? Length { get; set; }
        public string? Term2 { get; set; }
        public string? REF2 { get; set; }
        public decimal? CCH2 { get; set; }
        public decimal? CCW2 { get; set; }
        public decimal? ICH2 { get; set; }
        public decimal? ICW2 { get; set; }
        public string? SS2 { get; set; }
        public string? Tube2 { get; set; }
        public string? Tape { get; set; }
        public decimal? Strip2 { get; set; }

        public BOMCuttingListConvertCutting()
        {
        }
    }
}
