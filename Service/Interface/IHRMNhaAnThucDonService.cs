namespace Service.Interface
{
    public interface IHRMNhaAnThucDonService : IBaseService<HRMNhaAnThucDon>
    {
        Task<BaseResult<HRMNhaAnThucDon>> GetOrderByDescendingUpdateDateAsync(BaseParameter<HRMNhaAnThucDon> parameter);
    }
}

