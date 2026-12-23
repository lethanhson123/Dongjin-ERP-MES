namespace Data.Model
{
    public partial class MembershipMenuGroupDetail : BaseModel
    {
        public long? CompanyID { get; set; }
        public string? CompanyName { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? ApplicationID { get; set; }
        public string? ApplicationName { get; set; }
        public long? CategoryMenuID { get; set; }
        public string? CategoryMenuName { get; set; }
        public long? RoleID { get; set; }
        public string? RoleName { get; set; }

        public MembershipMenuGroupDetail()
        {
        }
    }
}
