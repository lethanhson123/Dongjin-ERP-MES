using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Model
{
    public partial class EAMSparePart : BaseModel
    {
        public string? Category { get; set; }
        public string? StampCode { get; set; }
        public long? GroupID { get; set; }
        public string? AssetTypeCode { get; set; }
        public string? TechnicalSpecs { get; set; }
        public string? Model { get; set; }
        public int? CurrentStock { get; set; }
        public int? MinStock { get; set; }
        public int? MaxStock { get; set; }
        public string? Unit { get; set; }
        public string? Supplier { get; set; }
        public decimal? UnitPrice { get; set; }
        public long? LocationID { get; set; }
        public string? LocationName { get; set; }
        public long? AssetID { get; set; }
        public string? AssetName { get; set; }
        public DateTime? InstalledAt { get; set; }
        public long? ParentID { get; set; }
        [NotMapped] public string? ParentName { get; set; }
        [NotMapped] public int TotalDemand { get; set; }
        [NotMapped] public int AssetCount { get; set; }
        [NotMapped] public List<LinkedAssetInfo>? LinkedAssets { get; set; }
        public EAMSparePart()
        {
            Active = true;
        }
    }
    public class LinkedAssetInfo
    {
        public long BomId { get; set; }
        public long AssetID { get; set; }
        public string? AssetName { get; set; }
        public string? AssetCode { get; set; }
        public string? AssetStatus { get; set; }
        public int Quantity { get; set; }
        public bool IsPrimary { get; set; }
    }
}
