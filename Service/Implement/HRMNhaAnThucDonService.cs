namespace Service.Implement
{
    public class HRMNhaAnThucDonService : BaseService<HRMNhaAnThucDon, IHRMNhaAnThucDonRepository>
    , IHRMNhaAnThucDonService
    {
        private readonly IHRMNhaAnThucDonRepository _HRMNhaAnThucDonRepository;
        public HRMNhaAnThucDonService(IHRMNhaAnThucDonRepository HRMNhaAnThucDonRepository) : base(HRMNhaAnThucDonRepository)
        {
            _HRMNhaAnThucDonRepository = HRMNhaAnThucDonRepository;
        }
        public override async Task<BaseResult<HRMNhaAnThucDon>> GetSortOrderAsync(BaseParameter<HRMNhaAnThucDon> parameter)
        {
            var result = new BaseResult<HRMNhaAnThucDon>();
            result.BaseModel = await GetByCondition(o => 1 == 1)
                .OrderByDescending(o => o.SortOrder)
                .ThenByDescending(o => o.ID)
                .FirstOrDefaultAsync();
            return result;
        }
        public async Task<BaseResult<HRMNhaAnThucDon>> GetOrderByDescendingUpdateDateAsync(BaseParameter<HRMNhaAnThucDon> parameter)
        {
            var result = new BaseResult<HRMNhaAnThucDon>();
            result.BaseModel = await GetByCondition(o => o.UpdateDate != null).OrderByDescending(o => o.UpdateDate).FirstOrDefaultAsync();
            return result;
        }
    }
}

