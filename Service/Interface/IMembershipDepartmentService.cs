namespace Service.Interface
{
    public interface IMembershipDepartmentService : IBaseService<MembershipDepartment>
    {
        Task<BaseResult<MembershipDepartment>> CreateAutoAsync(BaseParameter<MembershipDepartment> BaseParameter);
    }
}

