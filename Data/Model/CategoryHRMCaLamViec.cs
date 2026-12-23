namespace Data.Model
{
    public partial class CategoryHRMCaLamViec : BaseModel
    {
        public int? Quantity01 { get; set; }
        public int? Quantity02 { get; set; }
        public int? Quantity03 { get; set; }
        public int? Quantity04 { get; set; }
        public bool? IsSync { get; set; }
        public bool? IsCaDem { get; set; }
        public bool? IsTangCa { get; set; }
        public bool? IsOffice { get; set; }
        public CategoryHRMCaLamViec()
        {
        }
    }
}

