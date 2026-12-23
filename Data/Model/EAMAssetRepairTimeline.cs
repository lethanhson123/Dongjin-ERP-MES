namespace Data.Model
{
    public partial class EAMAssetRepairTimeline : BaseModel
    {
        public long? RepairID { get; set; }
        public string? Step { get; set; }
        public DateTime? Date { get; set; }
        public string? ByUser { get; set; }
        public string? Note { get; set; }
        public EAMAssetRepairTimeline()
        {
            Active = true;
        }
    }
}
