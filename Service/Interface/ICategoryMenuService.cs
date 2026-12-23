namespace Service.Interface
{
    public interface ICategoryMenuService : IBaseService<CategoryMenu>
    {
        Task<BaseResult<CategoryMenu>> GetByMembershipID_ActiveToListAsync(BaseParameter<CategoryMenu> BaseParameter);
        Task<BaseResult<CategoryMenu>> GetByMembershipID_ApplicationIDToListAsync(BaseParameter<CategoryMenu> BaseParameter);
        Task<BaseResult<CategoryMenu>> GetByMembershipID_ApplicationID_ActiveToListAsync(BaseParameter<CategoryMenu> BaseParameter);
        Task<BaseResult<CategoryMenu>> GetByApplicationIDToListAsync(BaseParameter<CategoryMenu> BaseParameter);
        Task<BaseResult<CategoryMenu>> GetByApplicationIDAndEmptyToListAsync(BaseParameter<CategoryMenu> BaseParameter);
    }
}

