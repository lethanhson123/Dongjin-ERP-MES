namespace Data.Model
{
    public partial class HRMChamCongNhaAn : BaseModel
    {
        public string? Barcode { get; set; }
        public DateTime? Date { get; set; }        
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public string? MembershipFileName { get; set; }
        public string? MembershipPhone { get; set; }
        public string? MembershipCCCD { get; set; }
        public long? CategoryHRMSuatAnID { get; set; }
        public string? CategoryHRMSuatAnName { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public long? CategoryHRMCaLamViecID { get; set; }
        public string? CategoryHRMCaLamViecName { get; set; }

        public HRMChamCongNhaAn()
        {
            Date = GlobalHelper.InitializationDateTime;            
        }
    }
}

