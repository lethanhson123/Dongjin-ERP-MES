namespace Service.Interface
{
    public interface IApplicationService : IBaseService<Application>
    {
        Task<BaseResult<Application>> GetByMembershipID_ActiveToListAsync(BaseParameter<Application> BaseParameter);
    }
}

