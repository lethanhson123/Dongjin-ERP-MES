namespace Service.Implement
{
    public class torder_lead_bomService : BaseService<BOM, IBOMRepository>
    , Itorder_lead_bomService
    {
        private readonly IBOMRepository _BOMRepository;
        private readonly Itorder_lead_bomRepository _torder_lead_bomRepository;

        public torder_lead_bomService(IBOMRepository bOMRepository, Itorder_lead_bomRepository torder_lead_bomRepository) : base(bOMRepository)
        {
            _BOMRepository = bOMRepository;
            _torder_lead_bomRepository = torder_lead_bomRepository;
        }
        public virtual async Task<BaseResult<torder_lead_bom>> GetBySearchStringToListAsync(BaseParameter<torder_lead_bom> BaseParameter)
        {
            var result = new BaseResult<torder_lead_bom>();
            result.List = new List<torder_lead_bom>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await _torder_lead_bomRepository.GetByCondition(o => o.LEAD_PN == BaseParameter.SearchString).ToListAsync();
            }
            return result;
        }
    }
}

