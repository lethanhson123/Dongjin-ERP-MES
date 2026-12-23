namespace RDData.Model
{
    public partial class ApprovalPartNoL1 : BaseModel
    {

        public string? RequestCode { get; set; }
        public int? L1Id { get; set; }
        public int? EcnId { get; set; }
        public long? BomId { get; set; }
        public string? Status { get; set; }
        public int? RoundNo { get; set; }
        public int? CurrentStepNo { get; set; }
        public string? ApproverUserIds { get; set; }
        public int? CurrentApprovalPartNoL1HistoryId { get; set; }
        public DateTime? ReleasedAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public ApprovalPartNoL1()
        {
        }
    }
}

