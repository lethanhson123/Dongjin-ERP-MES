namespace Service.Interface
{
    public interface IMembershipService : IBaseService<Membership>
    {
        Task<BaseResult<Membership>> Save2026Async(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> Save20260928Async(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> Save20260811Async(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> Save20260818Async(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> AuthenticationAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> CreateAutoAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> CreateAuto2026Async(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCategoryDepartmentID_ActiveToListAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByMembershipID_CategoryPositionID_ActiveToListAsync(BaseParameter<Membership> BaseParameter);    
        Task<BaseResult<Membership>> IsPasswordValidWithRegex(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByUserNameAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> PrintAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> PrintByListAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCompanyID_SearchStringToListAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCompanyID_SearchString_DateToListAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCompanyIDToExcelAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCompanyIDToExcel20260905Async(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCompanyIDToList20260915Async(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByParentIDCategoryPhongBanIDAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> SyncFileName(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetByCategoryHRMPhongBanIdAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<OrganizationChartMemberDto>> GetOrganizationMembersPagedAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<OrganizationChartNodeDto>> GetOrganizationChartNodesAsync(BaseParameter<Membership> BaseParameter);
        Task<List<OrganizationChartDepartmentOptionDto>> GetOrganizationDepartmentOptionsAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetOrganizationManagerCandidatesAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> GetOrganizationDirectManagerIDsAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> UpdateOrganizationAssignmentAsync(BaseParameter<Membership> BaseParameter);


        Task<BaseResult<Membership>> TranslateKoreanAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> ReadNghiViecExcelToListAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> SaveNghiViecListAsync(BaseParameter<Membership> BaseParameter);
        Task<BaseResult<Membership>> ChangePasswordAsync(long membershipID, MembershipChangePasswordModel model);
        Task<BaseResult<Membership>> GetByListUserNameToListAsync(BaseParameter<Membership> BaseParameter);
    }
}

