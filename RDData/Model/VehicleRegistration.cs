namespace RDData.Model
{
    public partial class VehicleRegistration : BaseModel
    {
        public int? CarMarkerId { get; set; }
        public string? VehicleCode { get; set; }
        public string? VehicleName { get; set; }
        public string? SubModel { get; set; }
        public string? Note { get; set; }
        public int? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public VehicleRegistration()
        {
        }
    }
}

