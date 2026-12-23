namespace RDData.Model
{
    public partial class DrawingECN : BaseModel
    {
        public int? PartNoListId { get; set; }
        public string? Version { get; set; }
        public string? DJECN { get; set; }
        public string? CustomerECN { get; set; }
        public string? Status { get; set; }
        public string? Note { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public DrawingECN()
        {
        }
    }
}

