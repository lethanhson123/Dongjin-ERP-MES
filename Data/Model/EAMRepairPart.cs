namespace Data.Model
{
    public partial class EAMRepairPart : BaseModel
    {
        public long? RepairID { get; set; }
        public long? SparePartID { get; set; }
        public string? SparePartName { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public EAMRepairPart()
        {
            Active = true;
        }
    }
}
