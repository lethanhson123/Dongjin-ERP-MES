namespace Service.Implement
{
    public class HRMChamCongNhatKyCountService : BaseService<HRMChamCongNhatKyCount, IHRMChamCongNhatKyCountRepository>
    , IHRMChamCongNhatKyCountService
    {
        private readonly IHRMChamCongNhatKyCountRepository _HRMChamCongNhatKyCountRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IHRMChamCongNhatKyRepository _HRMChamCongNhatKyRepository;
        public HRMChamCongNhatKyCountService(IHRMChamCongNhatKyCountRepository HRMChamCongNhatKyCountRepository
            , IWebHostEnvironment webHostEnvironment
            , IHRMChamCongNhatKyRepository HRMChamCongNhatKyRepository
            ) : base(HRMChamCongNhatKyCountRepository)
        {
            _HRMChamCongNhatKyCountRepository = HRMChamCongNhatKyCountRepository;
            _WebHostEnvironment = webHostEnvironment;
            _HRMChamCongNhatKyRepository = HRMChamCongNhatKyRepository;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKyCount>> GetByCompanyID_DateToListAsync(BaseParameter<HRMChamCongNhatKyCount> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKyCount>();
            result.List = new List<HRMChamCongNhatKyCount>();
            if (BaseParameter.Date == null)
            {
                BaseParameter.Date = GlobalHelper.InitializationDateTime;
            }
            if (BaseParameter.CompanyID > 0)
            {
                var ListHRMChamCongNhatKy = await _HRMChamCongNhatKyRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.DateBegin != null && o.DateBegin.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
                if (ListHRMChamCongNhatKy.Count > 0)
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
                    if (result.List.Count > 0)
                    {
                        await _HRMChamCongNhatKyCountRepository.RemoveRangeAsync(result.List);
                    }
                    var ListHRMChamCongNhatKyCategoryDepartmentIDBegin = ListHRMChamCongNhatKy.Select(o => o.CategoryDepartmentIDBegin).Distinct().ToList();
                    result.List = new List<HRMChamCongNhatKyCount>();
                    foreach (var CategoryDepartmentIDBegin in ListHRMChamCongNhatKyCategoryDepartmentIDBegin)
                    {
                        var ListHRMChamCongNhatKyCategoryProcessID = ListHRMChamCongNhatKy.Where(o => o.CategoryDepartmentIDBegin == CategoryDepartmentIDBegin).Select(o => o.CategoryProcessID).Distinct().ToList();
                        foreach (var CategoryProcessID in ListHRMChamCongNhatKyCategoryProcessID)
                        {
                            var Count = ListHRMChamCongNhatKy.Where(o => o.CategoryDepartmentIDBegin == CategoryDepartmentIDBegin && o.CategoryProcessID == CategoryProcessID).Count();
                            var HRMChamCongNhatKy = ListHRMChamCongNhatKy.Where(o => o.CategoryDepartmentIDBegin == CategoryDepartmentIDBegin && o.CategoryProcessID == CategoryProcessID).FirstOrDefault();
                            if (HRMChamCongNhatKy == null)
                            {
                                HRMChamCongNhatKy = new HRMChamCongNhatKy();
                            }
                            var HRMChamCongNhatKyCount = new HRMChamCongNhatKyCount()
                            {
                                CompanyID = BaseParameter.CompanyID,
                                CompanyName = HRMChamCongNhatKy.CompanyName,
                                Date = BaseParameter.Date,
                                CategoryDepartmentID = CategoryDepartmentIDBegin,
                                CategoryDepartmentName = HRMChamCongNhatKy.CategoryDepartmentNameBegin,
                                CategoryProcessID = CategoryProcessID,
                                CategoryProcessName = HRMChamCongNhatKy.CategoryProcessName,
                                Count = Count
                            };
                            result.List.Add(HRMChamCongNhatKyCount);
                        }
                    }
                    await _HRMChamCongNhatKyCountRepository.AddRangeAsync(result.List);
                }
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
            }
            return result;
        }
    }
}

