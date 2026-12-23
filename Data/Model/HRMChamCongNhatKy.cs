namespace Data.Model
{
    public partial class HRMChamCongNhatKy : BaseModel
    {
        public long? CategoryDepartmentIDBegin { get; set; }
        public string? CategoryDepartmentNameBegin { get; set; }
        public long? CategoryDepartmentIDEnd { get; set; }
        public string? CategoryDepartmentNameEnd { get; set; }
        public string? LongitudeBegin { get; set; }
        public string? LatitudeBegin { get; set; }
        public string? LongitudeEnd { get; set; }
        public string? LatitudeEnd { get; set; }

        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? Hour { get; set; }
        public int? Minute { get; set; }
        public int? Second { get; set; }
        public long? MembershipID { get; set; }
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public string? MembershipFileName { get; set; }
        public string? MembershipPhone { get; set; }
        public string? MembershipCCCD { get; set; }
        public long? CategoryHRMSuatAnID { get; set; }
        public string? CategoryHRMSuatAnName { get; set; }
        public string? FileNameBegin { get; set; }
        public string? FileNameEnd { get; set; }
        public bool? IsSyncBegin { get; set; }
        public bool? IsCompleteBegin { get; set; }
        public bool? IsSyncEnd { get; set; }
        public bool? IsCompleteEnd { get; set; }
        public string? NoteBegin { get; set; }
        public string? NoteEnd { get; set; }
        public double? SimilarityBegin { get; set; }
        public double? SimilarityEnd { get; set; }
        public bool? IsFA { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public long? CategoryHRMCaLamViecID { get; set; }
        public string? CategoryHRMCaLamViecName { get; set; }
        public bool? IsSync { get; set; }
        public HRMChamCongNhatKy()
        {
            Active = true;
            DateBegin = GlobalHelper.InitializationDateTime;
        }
    }
}

