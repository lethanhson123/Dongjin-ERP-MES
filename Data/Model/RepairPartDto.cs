namespace Data.Model
{
    public class RepairPartDto
    {
        public int SparePartId { get; set; }
        public string? SparePartCode { get; set; }
        public string? SparePartName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }
}