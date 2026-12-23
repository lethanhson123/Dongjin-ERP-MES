namespace Service.Model
{
    public class MembershipExternalRoleModel
    {
        public long RoleID { get; set; }
        public string? RoleCode { get; set; }
        public string? RoleName { get; set; }
        public bool Active { get; set; }
    }
}
