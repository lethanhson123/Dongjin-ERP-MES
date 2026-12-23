namespace Service.Implement
{
    public class HRMKhaoSatPhanHoiService : BaseService<HRMKhaoSatPhanHoi, IHRMKhaoSatPhanHoiRepository>
    , IHRMKhaoSatPhanHoiService
    {
        private readonly IHRMKhaoSatPhanHoiRepository _HRMKhaoSatPhanHoiRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IHRMCauHoiRepository _HRMCauHoiRepository;
        private readonly IHRMCauHoiDapAnRepository _HRMCauHoiDapAnRepository;
        private readonly IHRMKhaoSatThongKeService _HRMKhaoSatThongKeService;
        private readonly IMembershipRepository _MembershipRepository;

        public HRMKhaoSatPhanHoiService(IHRMKhaoSatPhanHoiRepository HRMKhaoSatPhanHoiRepository
            , IWebHostEnvironment WebHostEnvironment
            , IHRMCauHoiRepository HRMCauHoiRepository
            , IHRMCauHoiDapAnRepository HRMCauHoiDapAnRepository
            , IHRMKhaoSatThongKeService HRMKhaoSatThongKeService
            , IMembershipRepository MembershipRepository

            ) : base(HRMKhaoSatPhanHoiRepository)
        {
            _HRMKhaoSatPhanHoiRepository = HRMKhaoSatPhanHoiRepository;
            _WebHostEnvironment = WebHostEnvironment;
            _HRMCauHoiRepository = HRMCauHoiRepository;
            _HRMCauHoiDapAnRepository = HRMCauHoiDapAnRepository;
            _HRMKhaoSatThongKeService = HRMKhaoSatThongKeService;
            _MembershipRepository = MembershipRepository;
        }
        public override void InitializationSave(HRMKhaoSatPhanHoi model)
        {
            BaseInitialization(model);
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            model.Active = model.Active ?? true;
            model.Code = model.Code ?? "0000";
            var Membership = _MembershipRepository.GetByCondition(o => o.UserName == model.Code).FirstOrDefault();
            if (Membership != null && Membership.ID > 0)
            {
                model.CreateUserID = Membership.ID;
                model.CreateUserCode = Membership.UserName;
                model.CreateUserName = Membership.Name;
                model.UpdateUserID = Membership.ID;
                model.UpdateUserCode = Membership.UserName;
                model.UpdateUserName = Membership.Name;
            }

            if (model.HRMCauHoiID > 0)
            {
                var HRMCauHoi = _HRMCauHoiRepository.GetByID(model.HRMCauHoiID.Value);
                if (HRMCauHoi.ID > 0)
                {
                    model.Name = HRMCauHoi.Name;
                    model.Display = HRMCauHoi.Display;
                }
            }
            if (model.HRMCauHoiDapAnID > 0)
            {
                var HRMCauHoiDapAn = _HRMCauHoiDapAnRepository.GetByID(model.HRMCauHoiDapAnID.Value);
                if (HRMCauHoiDapAn.ID > 0)
                {
                    model.Description = HRMCauHoiDapAn.Name;
                    model.Note = HRMCauHoiDapAn.Display;
                }
            }
        }
        public override async Task<BaseResult<HRMKhaoSatPhanHoi>> SaveAsync(BaseParameter<HRMKhaoSatPhanHoi> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSatPhanHoi>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.Date != null && BaseParameter.BaseModel.Date != null && o.Date.Value.Date == BaseParameter.BaseModel.Date.Value.Date && o.Date.Value.Hour == BaseParameter.BaseModel.Date.Value.Hour && o.ParentID == BaseParameter.BaseModel.ParentID && o.Code == BaseParameter.BaseModel.Code && o.HRMCauHoiID == BaseParameter.BaseModel.HRMCauHoiID).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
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
        public virtual async Task<BaseResult<HRMKhaoSatPhanHoi>> SyncAsync(BaseParameter<HRMKhaoSatPhanHoi> BaseParameter)
        {
            var result = new BaseResult<HRMKhaoSatPhanHoi>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.Active == true)
                    {
                        if (BaseParameter.BaseModel.ParentID > 0)
                        {
                            var HRMKhaoSatThongKe = new HRMKhaoSatThongKe();
                            HRMKhaoSatThongKe.Active = true;
                            HRMKhaoSatThongKe.ParentID = BaseParameter.BaseModel.ParentID;
                            HRMKhaoSatThongKe.HRMCauHoiID = BaseParameter.BaseModel.HRMCauHoiID;
                            HRMKhaoSatThongKe.HRMCauHoiDapAnID = BaseParameter.BaseModel.HRMCauHoiDapAnID;
                            HRMKhaoSatThongKe.Name = BaseParameter.BaseModel.Name;
                            HRMKhaoSatThongKe.Display = BaseParameter.BaseModel.Display;
                            HRMKhaoSatThongKe.Description = BaseParameter.BaseModel.Description;
                            HRMKhaoSatThongKe.Note = BaseParameter.BaseModel.Note;
                            var List = await GetByCondition(o => o.Active == true && o.ParentID == HRMKhaoSatThongKe.ParentID && o.HRMCauHoiID == HRMKhaoSatThongKe.HRMCauHoiID && o.HRMCauHoiDapAnID == HRMKhaoSatThongKe.HRMCauHoiDapAnID).ToListAsync();
                            HRMKhaoSatThongKe.Count = List.Count;
                            HRMKhaoSatThongKe.Code = string.Join(",", List.OrderBy(o => o.Code).Select(o => o.Code).ToList());
                            HRMKhaoSatThongKe.FileName = string.Join(",", List.OrderBy(o => o.Code).Select(o => o.FileName).ToList());
                            BaseParameter<HRMKhaoSatThongKe> BaseParameterHRMKhaoSatThongKe = new BaseParameter<HRMKhaoSatThongKe>();
                            BaseParameterHRMKhaoSatThongKe.BaseModel = HRMKhaoSatThongKe;
                            await _HRMKhaoSatThongKeService.SaveAsync(BaseParameterHRMKhaoSatThongKe);
                        }
                    }
                }
            }
            return result;
        }

    }
}

