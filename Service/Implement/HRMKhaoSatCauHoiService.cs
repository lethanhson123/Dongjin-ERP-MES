namespace Service.Implement
{
    public class HRMKhaoSatCauHoiService : BaseService<HRMKhaoSatCauHoi, IHRMKhaoSatCauHoiRepository>
    , IHRMKhaoSatCauHoiService
    {
        private readonly IHRMKhaoSatCauHoiRepository _HRMKhaoSatCauHoiRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IHRMCauHoiRepository _HRMCauHoiRepository;
        public HRMKhaoSatCauHoiService(IHRMKhaoSatCauHoiRepository HRMKhaoSatCauHoiRepository
            , IWebHostEnvironment webHostEnvironment
            , IHRMCauHoiRepository HRMCauHoiRepository
            ) : base(HRMKhaoSatCauHoiRepository)
        {
            _HRMKhaoSatCauHoiRepository = HRMKhaoSatCauHoiRepository;
            _WebHostEnvironment = webHostEnvironment;
            _HRMCauHoiRepository = HRMCauHoiRepository;
        }
        public override async Task<BaseResult<HRMKhaoSatCauHoi>> SaveAsync(BaseParameter<HRMKhaoSatCauHoi> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSatCauHoi>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.HRMCauHoiID == BaseParameter.BaseModel.HRMCauHoiID).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMKhaoSatCauHoi>> SyncAsync(BaseParameter<HRMKhaoSatCauHoi> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSatCauHoi>();
            if (BaseParameter.ParentID > 0)
            {
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID).ToListAsync();

                var ListHRMKhaoSatCauHoiHRMCauHoiID = result.List.Select(o => o.HRMCauHoiID).ToList();
                var ListHRMCauHoi = await _HRMCauHoiRepository.GetByCondition(o => !ListHRMKhaoSatCauHoiHRMCauHoiID.Contains(o.ID)).ToListAsync();
                result.ListFilter = new List<HRMKhaoSatCauHoi>();
                foreach (var HRMCauHoi in ListHRMCauHoi)
                {
                    HRMKhaoSatCauHoi HRMKhaoSatCauHoi = new HRMKhaoSatCauHoi();
                    HRMKhaoSatCauHoi.ParentID = BaseParameter.ParentID;
                    HRMKhaoSatCauHoi.HRMCauHoiID = HRMCauHoi.ID;
                    HRMKhaoSatCauHoi.Name = HRMCauHoi.Name;
                    HRMKhaoSatCauHoi.Display = HRMCauHoi.Display;
                    result.ListFilter.Add(HRMKhaoSatCauHoi);
                }
                await _HRMKhaoSatCauHoiRepository.AddRangeAsync(result.ListFilter);

                ListHRMCauHoi = await _HRMCauHoiRepository.GetByCondition(o => ListHRMKhaoSatCauHoiHRMCauHoiID.Contains(o.ID)).ToListAsync();
                result.ListFilter = new List<HRMKhaoSatCauHoi>();
                foreach (var HRMKhaoSatCauHoi in result.List)
                {
                    var HRMCauHoi = ListHRMCauHoi.Where(o => o.ID == HRMKhaoSatCauHoi.HRMCauHoiID).FirstOrDefault();
                    if (HRMCauHoi != null && HRMCauHoi.ID > 0)
                    {
                        HRMKhaoSatCauHoi.ParentID = BaseParameter.ParentID;
                        HRMKhaoSatCauHoi.HRMCauHoiID = HRMCauHoi.ID;
                        HRMKhaoSatCauHoi.Name = HRMCauHoi.Name;
                        HRMKhaoSatCauHoi.Display = HRMCauHoi.Display;
                        result.ListFilter.Add(HRMKhaoSatCauHoi);
                    }
                }
                await _HRMKhaoSatCauHoiRepository.UpdateRangeAsync(result.ListFilter);
            }
            return result;
        }
    }
}

