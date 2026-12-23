using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Model
{
    public partial class EAMAssetRepair : BaseModel
    {
        public long? AssetID { get; set; }
        public string? AssetName { get; set; }
        public string? SerialNumber { get; set; }
        public string? Model { get; set; }
        public string? RepairType { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? RequestedBy { get; set; }
        public string? RequestDepartment { get; set; }
        public string? RequestLocation { get; set; }
        public string? ProblemDescription { get; set; }
        public string? Priority { get; set; }
        public string? ImpactLevel { get; set; }
        public string? RepairStatus { get; set; }
        public string? AssignedTo { get; set; }
        public string? RepairTeam { get; set; }
        public string? VendorName { get; set; }
        public DateTime? StartRepairDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public decimal? DowntimeHours { get; set; }
        public string? RootCause { get; set; }
        public string? RepairAction { get; set; }
        public string? PartsUsed { get; set; }
        public decimal? PartsCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? VendorCost { get; set; }
        public decimal? TotalRepairCost { get; set; }
        public string? WarrantyStatus { get; set; }
        public string? RepairResult { get; set; }
        public string? ConditionAfterRepair { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public string? PreviousAssetStatus { get; set; }
        public long? SparePartID { get; set; }
        public string? SparePartName { get; set; }
        public bool? AutoStockDeduct { get; set; }
        public string? RepairCategory { get; set; }
        public string? TargetID { get; set; }
        public string? TargetName { get; set; }
        public bool? ProposeDisposal { get; set; }
        [NotMapped] public int? Quantity { get; set; }
        public EAMAssetRepair()
        {
            Active = true;
        }
    }
}
