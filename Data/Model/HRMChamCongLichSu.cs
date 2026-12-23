namespace Data.Model
{
    public partial class HRMChamCongLichSu : BaseModel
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
        public long? CategoryHRMPhongBanID { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public long? CategoryHRMCaLamViecID { get; set; }
        public string? CategoryHRMCaLamViecName { get; set; }
        public bool? IsCaDem { get; set; }
        public bool? IsTangCa { get; set; }

        public HRMChamCongLichSu()
        {
            Date = GlobalHelper.InitializationDateTime;
            //CategoryDepartmentID = 14;
            //CategoryHRMCaLamViecID = 15;
        }
    }
}

