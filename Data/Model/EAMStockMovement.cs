using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Model
{
    public partial class EAMStockMovement : BaseModel
    {
        public long? SparePartID { get; set; }
        public string? SparePartName { get; set; }
        [NotMapped]
        public string? SparePartCode { get; set; }
        public string? MovementType { get; set; }
        public int? Quantity { get; set; }
        public long? FromLocationID { get; set; }
        public string? FromLocationName { get; set; }
        public long? ToLocationID { get; set; }
        public string? ToLocationName { get; set; }
        public long? RepairID { get; set; }
        public long? AssetID { get; set; }
        public string? AssetName { get; set; }
        public string? PerformedBy { get; set; }
        public DateTime? MovementDate { get; set; }
        public EAMStockMovement()
        {
            Active = true;
        }
    }
}
