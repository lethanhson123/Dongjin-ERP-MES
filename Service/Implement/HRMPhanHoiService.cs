namespace Service.Implement
{
    public class HRMPhanHoiService : BaseService<HRMPhanHoi, IHRMPhanHoiRepository>
    , IHRMPhanHoiService
    {
        private readonly IHRMPhanHoiRepository _HRMPhanHoiRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMPhanHoiService(IHRMPhanHoiRepository HRMPhanHoiRepository, IWebHostEnvironment webHostEnvironment) : base(HRMPhanHoiRepository)
        {
            _HRMPhanHoiRepository = HRMPhanHoiRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
        public virtual async Task<BaseResult<HRMPhanHoi>> GetByCompanyID_Begin_EndToListAsync(BaseParameter<HRMPhanHoi> BaseParameter)
        {
            var result = new BaseResult<HRMPhanHoi>();
            result.List = new List<HRMPhanHoi>();
            if (BaseParameter.CompanyID > 0)
            {
                if (BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.UpdateDate != null && o.UpdateDate.Value.Date >= BaseParameter.DateBegin.Value.Date && o.UpdateDate.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMPhanHoi>> GetByMembershipID_DateBegin_DateEndToListAsync(BaseParameter<HRMPhanHoi> BaseParameter)
        {
            var result = new BaseResult<HRMPhanHoi>();
            result.List = new List<HRMPhanHoi>();
            if (BaseParameter.DateBegin == null)
            {
                BaseParameter.DateBegin = GlobalHelper.InitializationDateTime;
            }
            if (BaseParameter.DateEnd == null)
            {
                BaseParameter.DateEnd = GlobalHelper.InitializationDateTime;
            }
            BaseParameter.DateBegin = new DateTime(BaseParameter.DateBegin.Value.Year, BaseParameter.DateBegin.Value.Month, BaseParameter.DateBegin.Value.Day, 0, 0, 0);
            BaseParameter.DateEnd = new DateTime(BaseParameter.DateEnd.Value.Year, BaseParameter.DateEnd.Value.Month, BaseParameter.DateEnd.Value.Day, 23, 59, 59);
            if (BaseParameter.MembershipID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                result.List = await GetByCondition(o => o.UpdateUserID == BaseParameter.MembershipID && o.UpdateDate != null && o.UpdateDate.Value.Date >= BaseParameter.DateBegin.Value.Date && o.UpdateDate.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
            }
            result.List = result.List.OrderByDescending(o => o.UpdateDate).ThenBy(o => o.Name).ToList();
            return result;
        }
    }
}

