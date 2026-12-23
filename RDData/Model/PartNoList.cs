namespace RDData.Model
{
    public partial class PartNoList : BaseModel
    {
        public int? ParentId { get; set; }
        public long? CompanyId { get; set; }
        public int? VehicleRegistrationId { get; set; }
        public int? OEMId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Spec { get; set; }
        public int? SortOrder { get; set; }
        public int? CircuitSpecCount { get; set; }
        public string? Note { get; set; }
        public string? SelectedOption { get; set; }
        public int? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public int? DevelopmentStageId { get; set; }
        public int? SubModelId { get; set; }
        public int? ItemTypeId { get; set; }

        public PartNoList()
        {
        }
    }
}

