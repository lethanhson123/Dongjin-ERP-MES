namespace Service.Interface
{
    public interface IMembershipCompanyService : IBaseService<MembershipCompany>
    {
        Task<BaseResult<MembershipCompany>> CreateAutoAsync(BaseParameter<MembershipCompany> BaseParameter);
    }
    }

