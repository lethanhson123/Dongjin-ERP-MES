namespace Service.Implement
{
    public class HRMKhaoSatThongKeService : BaseService<HRMKhaoSatThongKe, IHRMKhaoSatThongKeRepository>
    , IHRMKhaoSatThongKeService
    {
        private readonly IHRMKhaoSatThongKeRepository _HRMKhaoSatThongKeRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IHRMCauHoiRepository _HRMCauHoiRepository;
        private readonly IHRMCauHoiDapAnRepository _HRMCauHoiDapAnRepository;

        public HRMKhaoSatThongKeService(IHRMKhaoSatThongKeRepository HRMKhaoSatThongKeRepository
            , IWebHostEnvironment WebHostEnvironment
            , IHRMCauHoiRepository HRMCauHoiRepository
            , IHRMCauHoiDapAnRepository HRMCauHoiDapAnRepository

            ) : base(HRMKhaoSatThongKeRepository)
        {
            _HRMKhaoSatThongKeRepository = HRMKhaoSatThongKeRepository;
            _WebHostEnvironment = WebHostEnvironment;
            _HRMCauHoiRepository = HRMCauHoiRepository;
            _HRMCauHoiDapAnRepository = HRMCauHoiDapAnRepository;
        }
        public override async Task<BaseResult<HRMKhaoSatThongKe>> SaveAsync(BaseParameter<HRMKhaoSatThongKe> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSatThongKe>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.HRMCauHoiID == BaseParameter.BaseModel.HRMCauHoiID && o.HRMCauHoiDapAnID == BaseParameter.BaseModel.HRMCauHoiDapAnID).FirstOrDefaultAsync();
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
        public override async Task<BaseResult<HRMKhaoSatThongKe>> GetByParentIDToListAsync(BaseParameter<HRMKhaoSatThongKe> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSatThongKe>();
            result.List = new List<HRMKhaoSatThongKe>();
            if (BaseParameter.ParentID > 0)
            {
                result.List = await _HRMKhaoSatThongKeRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
            }
            result.List = result.List.OrderBy(o => o.HRMCauHoiID).ThenBy(o => o.HRMCauHoiDapAnID).ToList();
            return result;
        }
    }
}

