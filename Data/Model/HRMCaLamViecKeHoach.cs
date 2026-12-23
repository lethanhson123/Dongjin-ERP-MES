namespace Data.Model
{
    public partial class HRMCaLamViecKeHoach : BaseModel
    {
        public DateTime? Date { get; set; }
        [NotMapped]
        public DateTime? DateEnd { get; set; }
        [NotMapped]
        public string? ValidationMessage { get; set; }
        [NotMapped]
        public string? MembershipValidationMessage { get; set; }
        [NotMapped]
        public string? ShiftValidationMessage { get; set; }
        [NotMapped]
        public string? DateValidationMessage { get; set; }
        [NotMapped]
        public string? DateEndValidationMessage { get; set; }
        public int? Quantity01 { get; set; }
        public int? Quantity02 { get; set; }
        public int? Quantity03 { get; set; }
        public int? Quantity04 { get; set; }
        public int? MembershipID { get; set; }
        public string? MembershipName { get; set; }
        public string? MembershipCode { get; set; }
        public int? CategoryHRMCaLamViecID { get; set; }
        public string? CategoryHRMCaLamViecName { get; set; }

        public int? CategoryHRMPhongBanId { get; set; }

        public string? CategoryHRMPhongBanName { get; set; }


        public int? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public HRMCaLamViecKeHoach()
        {
        }
    }
}

