namespace Service.Implement
{
    public class ZaloPhoneService : BaseService<ZaloPhone, IZaloPhoneRepository>
    , IZaloPhoneService
    {
        private readonly IZaloPhoneRepository _ZaloPhoneRepository;
        private readonly IZaloTokenService _ZaloTokenService;
        public ZaloPhoneService(IZaloPhoneRepository ZaloPhoneRepository, IZaloTokenService zaloTokenService) : base(ZaloPhoneRepository)
        {
            _ZaloPhoneRepository = ZaloPhoneRepository;
            _ZaloTokenService = zaloTokenService;
        }

        public override void Initialization(ZaloPhone model)
        {
            BaseInitialization(model);

            model.DateBegin = model.DateBegin ?? GlobalHelper.InitializationDateTime;
        }
        public virtual async Task<BaseResult<ZaloPhone>> GetByCompanyID_DateBegin_DateEndToListAsync(BaseParameter<ZaloPhone> BaseParameter)
        {
            var result = new BaseResult<ZaloPhone>();
            result.List = new List<ZaloPhone>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
            }
            var ZaloPhone = new ZaloPhone();
            result.List.Add(ZaloPhone);
            return result;
        }
    }
}

