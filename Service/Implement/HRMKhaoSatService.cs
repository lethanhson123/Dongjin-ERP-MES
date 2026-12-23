using Data.Model;

namespace Service.Implement
{
    public class HRMKhaoSatService : BaseService<HRMKhaoSat, IHRMKhaoSatRepository>
    , IHRMKhaoSatService
    {
        private readonly IHRMKhaoSatRepository _HRMKhaoSatRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IHRMCauHoiRepository _HRMCauHoiRepository;
        private readonly IHRMKhaoSatCauHoiService _HRMKhaoSatCauHoiService;
        public HRMKhaoSatService(IHRMKhaoSatRepository HRMKhaoSatRepository
            , IWebHostEnvironment webHostEnvironment
            , IHRMCauHoiRepository hRMCauHoiRepository
            , IHRMKhaoSatCauHoiService hRMKhaoSatCauHoiService
            ) : base(HRMKhaoSatRepository)
        {
            _HRMKhaoSatRepository = HRMKhaoSatRepository;
            _WebHostEnvironment = webHostEnvironment;
            _HRMCauHoiRepository = hRMCauHoiRepository;
            _HRMKhaoSatCauHoiService = hRMKhaoSatCauHoiService;
        }
        public override async Task<BaseResult<HRMKhaoSat>> SaveAsync(BaseParameter<HRMKhaoSat> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSat>();
            InitializationSave(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            if (result.BaseModel.ID > 0)
            {
                try
                {
                    BaseParameter.BaseModel = result.BaseModel;
                    await SyncAsync(BaseParameter);
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMKhaoSat>> SyncAsync(BaseParameter<HRMKhaoSat> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSat>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.Active == true)
                    {
                        var ListHRMKhaoSat = await GetByCondition(o => o.Active == true && o.ID != BaseParameter.BaseModel.ID).ToListAsync();
                        for (var i = 0; i < ListHRMKhaoSat.Count; i++)
                        {
                            ListHRMKhaoSat[i].Active = false;
                        }
                        await _HRMKhaoSatRepository.UpdateRangeAsync(ListHRMKhaoSat);

                        var ListHRMKhaoSatCauHoi = await _HRMKhaoSatCauHoiService.GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ID).ToListAsync();

                        var ListHRMKhaoSatCauHoiHRMCauHoiID = ListHRMKhaoSatCauHoi.Select(o => o.HRMCauHoiID).Distinct().ToList();

                        var ListHRMCauHoi = await _HRMCauHoiRepository.GetByCondition(o => ListHRMKhaoSatCauHoiHRMCauHoiID.Contains(o.ID)).ToListAsync();

                        for (var i = 0; i < ListHRMKhaoSatCauHoi.Count; i++)
                        {
                            var HRMCauHoi = ListHRMCauHoi.Where(o => o.ID == ListHRMKhaoSatCauHoi[i].HRMCauHoiID).FirstOrDefault();
                            if (HRMCauHoi != null && HRMCauHoi.ID > 0)
                            {
                                ListHRMKhaoSatCauHoi[i].Name = HRMCauHoi.Name;
                                ListHRMKhaoSatCauHoi[i].Display = HRMCauHoi.Display;
                            }
                        }
                        var BaseParameterHRMKhaoSatCauHoiUpdate = new BaseParameter<HRMKhaoSatCauHoi>();
                        BaseParameterHRMKhaoSatCauHoiUpdate.List = ListHRMKhaoSatCauHoi;
                        await _HRMKhaoSatCauHoiService.UpdateRangeAsync(BaseParameterHRMKhaoSatCauHoiUpdate);

                        ListHRMCauHoi = await _HRMCauHoiRepository.GetByCondition(o => o.Active == true && !ListHRMKhaoSatCauHoiHRMCauHoiID.Contains(o.ID)).OrderBy(o => o.SortOrder).ToListAsync();
                        foreach (var HRMCauHoi in ListHRMCauHoi)
                        {
                            HRMKhaoSatCauHoi HRMKhaoSatCauHoi = new HRMKhaoSatCauHoi();
                            HRMKhaoSatCauHoi.ParentID = BaseParameter.BaseModel.ID;
                            HRMKhaoSatCauHoi.HRMCauHoiID = HRMCauHoi.ID;
                            HRMKhaoSatCauHoi.Name = HRMCauHoi.Name;
                            HRMKhaoSatCauHoi.Display = HRMCauHoi.Display;
                            BaseParameter<HRMKhaoSatCauHoi> BaseParameterHRMKhaoSatCauHoi = new BaseParameter<HRMKhaoSatCauHoi>();
                            BaseParameterHRMKhaoSatCauHoi.BaseModel = HRMKhaoSatCauHoi;
                            await _HRMKhaoSatCauHoiService.SaveAsync(BaseParameterHRMKhaoSatCauHoi);
                        }


                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<HRMKhaoSat>> GetByIDAsync(BaseParameter<HRMKhaoSat> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSat>();
            if (BaseParameter.ID > 0)
            {
                result.BaseModel = await _HRMKhaoSatRepository.GetByIDAsync(BaseParameter.ID);
            }
            else
            {
                result.BaseModel = await GetByCondition(o => o.Active == true).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
            }
            if (result.BaseModel == null)
            {
                result.BaseModel = new HRMKhaoSat();
            }
            return result;
        }
    }
}

