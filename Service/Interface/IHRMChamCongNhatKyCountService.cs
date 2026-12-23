namespace Service.Interface
{
    public interface IHRMChamCongNhatKyCountService : IBaseService<HRMChamCongNhatKyCount>
    {
        Task<BaseResult<HRMChamCongNhatKyCount>> GetByCompanyID_DateToListAsync(BaseParameter<HRMChamCongNhatKyCount> BaseParameter);
    }
}

