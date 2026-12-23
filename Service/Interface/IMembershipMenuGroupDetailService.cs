namespace Service.Interface
{
    public interface IMembershipMenuGroupDetailService : IBaseService<MembershipMenuGroupDetail>
    {
        Task<BaseResult<MembershipMenuGroupDetail>> GetCompanyPermissionByParentIDToListAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> GetDepartmentPermissionByParentIDToListAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> GetApplicationPermissionByParentIDToListAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> GetMenuPermissionByParentIDToListAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> GetExternalRolePermissionByParentIDToListAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> SyncCompanyPermissionsAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> SyncDepartmentPermissionsAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> SyncApplicationPermissionsAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> SyncMenuPermissionsAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
        Task<BaseResult<MembershipMenuGroupDetail>> SyncExternalRolePermissionsAsync(BaseParameter<MembershipMenuGroupDetail> BaseParameter);
    }
}
