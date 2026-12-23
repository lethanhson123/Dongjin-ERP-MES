namespace Service.Interface
{
    public interface ItorderlistService : IBaseService<BOM>
    {
        Task<BaseResult<torderlist>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<torderlist> BaseParameter);
        Task<BaseResult<torderlist>> GetByCompanyID_IDToListAsync(BaseParameter<torderlist> BaseParameter);
    }
}

