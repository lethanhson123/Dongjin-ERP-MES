namespace Data.Model
{
    public partial class HRMNhanSuKeHoachCaLamViecDetail : BaseModel
    {
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public long? CategoryHRMCaLamViecID { get; set; }
        public string? CategoryHRMCaLamViecName { get; set; }
        public long? MembershipID { get; set; }
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }

        public HRMNhanSuKeHoachCaLamViecDetail()
        {
            CategoryHRMCaLamViecID = 16;
        }
    }
}

