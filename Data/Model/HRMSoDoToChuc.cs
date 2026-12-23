namespace Data.Model
{
    public partial class HRMSoDoToChuc : BaseModel
    {
        public long? MembershipID { get; set; }
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public string? MembershipFileName { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public int? CategoryDepartmentSortOrder { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public string? CategoryDepartmentName01 { get; set; }
        public string? CategoryDepartmentName02 { get; set; }
        public string? CategoryDepartmentName03 { get; set; }
        public long? CategoryPositionID { get; set; }
        public int? CategoryPositionSortOrder { get; set; }
        public string? CategoryPositionName { get; set; }
        public string? CategoryPositionName01 { get; set; }
        public string? CategoryPositionName02 { get; set; }
        public string? CategoryPositionName03 { get; set; }
        public long? CategoryHRMPhongBanID { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public string? CategoryHRMPhongBanName01 { get; set; }
        public string? CategoryHRMPhongBanName02 { get; set; }
        public string? CategoryHRMPhongBanName03 { get; set; }

        public string? Mission { get; set; }
        public string? Mission01 { get; set; }
        public string? Mission02 { get; set; }
        public string? Mission03 { get; set; }
        public HRMSoDoToChuc()
        {
            Active = true;
            Note = "grey";
        }
    }
}
