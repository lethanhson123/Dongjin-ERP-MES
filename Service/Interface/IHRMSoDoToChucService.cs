namespace Service.Interface
{
    public interface IHRMSoDoToChucService : IBaseService<HRMSoDoToChuc>
    {
        Task<BaseResult<HRMSoDoToChuc>> GetByCompanyIDAndActiveToListAsync20261214(BaseParameter<HRMSoDoToChuc> BaseParameter);
    }
}
