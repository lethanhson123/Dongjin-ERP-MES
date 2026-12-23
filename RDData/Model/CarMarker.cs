namespace RDData.Model
{
    public partial class CarMarker : BaseModel
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? ModelEvent { get; set; }
        public string? Note { get; set; }
        public int? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public CarMarker()
        {
        }
    }
}

