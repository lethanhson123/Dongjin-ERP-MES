namespace Service.Interface
{
    public interface IChatHistoryService : IBaseService<ChatHistory>
    {
        Task<BaseResult<ChatHistory>> CreateAutoAsync(BaseParameter<ChatHistory> BaseParameter);
        Task<BaseResult<ChatHistory>> GetByMembershipIDToListAsync(BaseParameter<ChatHistory> BaseParameter);
    }
}

