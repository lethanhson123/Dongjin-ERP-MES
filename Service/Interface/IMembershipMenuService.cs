namespace Service.Interface
{
    public interface IMembershipMenuService : IBaseService<MembershipMenu>
    {
        Task<BaseResult<MembershipMenu>> CreateAutoAsync(BaseParameter<MembershipMenu> BaseParameter);
        Task<BaseResult<MembershipMenu>> GetByParentID_ApplicationIDToListAsync(BaseParameter<MembershipMenu> BaseParameter);
        Task<BaseResult<MembershipMenu>> CopyBySearchStringAsync(BaseParameter<MembershipMenu> BaseParameter);
        Task<BaseResult<MembershipExternalRoleModel>> GetExternalRolesAsync(long applicationID, string? userName);
        Task<BaseResult<MembershipExternalRoleModel>> UpdateExternalRoleAsync(long applicationID, string? userName, long roleID, string? updateUser, string? fullName = null);
    }
}

