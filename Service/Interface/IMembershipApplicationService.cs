namespace Service.Interface
{
    public interface IMembershipApplicationService : IBaseService<MembershipApplication>
    {
        Task<BaseResult<MembershipApplication>> CreateAutoAsync(BaseParameter<MembershipApplication> BaseParameter);
    }
}

