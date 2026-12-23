namespace Service.Model
{
    public class MembershipMenuGroupSaveParameter : BaseParameter<MembershipMenuGroup>
    {
        public List<MembershipMenuGroupDetail>? ExternalRolePermissions { get; set; }
    }
}
