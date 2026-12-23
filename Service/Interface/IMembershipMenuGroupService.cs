namespace Service.Interface
{
    public interface IMembershipMenuGroupService : IBaseService<MembershipMenuGroup>
    {
        Task<BaseResult<MembershipMenuGroup>> SaveWithPermissionsAsync(MembershipMenuGroupSaveParameter? Request);
        Task<BaseResult<MembershipMenuGroup>> CopyGroupAsync(
            long sourceGroupID,
            long? currentUserID,
            string? currentUserCode,
            string? currentUserName);

        Task<BaseResult<Membership>> SyncPermissionsToMembershipAsync(
            long membershipID,
            long? membershipMenuGroupID,
            long? updateUserID = null,
            string? updateUserCode = null,
            string? updateUserName = null,
            Membership? existingMembership = null);

        Task SyncExternalRolePermissionsToMembershipAsync(
            long membershipID,
            long? membershipMenuGroupID,
            string? updateUserCode = null,
            Membership? existingMembership = null);

        Task<BaseResult<MembershipMenuGroup>> SyncPermissionsToAssignedMembersAsync(
            long membershipMenuGroupID,
            long? updateUserID = null,
            string? updateUserCode = null,
            string? updateUserName = null);
    }
}
