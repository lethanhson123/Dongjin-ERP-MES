namespace Data.Model
{
    /// <summary>ERP-owned master SEQ for an Applicator/tool.</summary>
    public partial class EAMToolSeq : BaseModel
    {
        public string? Applicator { get; set; }
        public string? Seq { get; set; }
        public long? ToolID { get; set; }
        public int? SourceToolIdx { get; set; }
        public int? SourceToolMasterIdx { get; set; }
        public string? SourceSeq { get; set; }
        public string? Status { get; set; }
        public long? WkCnt { get; set; }
        public long? TotWkCnt { get; set; }
        public DateTime? LastSyncDate { get; set; }

        public EAMToolSeq()
        {
            Active = true;
        }
    }
}
