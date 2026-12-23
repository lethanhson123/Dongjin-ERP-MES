namespace Service.Implement
{
    public class BOMTermService : BaseService<BOMTerm, IBOMTermRepository>
    , IBOMTermService
    {
        private readonly IBOMTermRepository _BOMTermRepository;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMDetailService _BOMDetailService;
        private readonly IBOMDetailRepository _BOMDetailRepository;

        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMTermService(IBOMTermRepository BOMTermRepository
            , IBOMRepository BOMRepository
            , IBOMDetailService BOMDetailService
            , IBOMDetailRepository BOMDetailRepository
            , IWebHostEnvironment webHostEnvironment
            ) : base(BOMTermRepository)
        {
            _BOMTermRepository = BOMTermRepository;
            _BOMRepository = BOMRepository;
            _BOMDetailService = BOMDetailService;
            _BOMDetailRepository = BOMDetailRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
        public override void BaseInitialization(BOMTerm model)
        {
            string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, model.GetType().Name);
            bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
            if (!isFolderExists)
            {
                System.IO.Directory.CreateDirectory(folderPathRoot);
            }
            string fileName = model.GetType().Name + ".json";
            string path = Path.Combine(folderPathRoot, fileName);
            bool isFileExists = System.IO.File.Exists(path);
            if (!isFileExists)
            {
                var List = GetAllToList();
                string json = JsonConvert.SerializeObject(List);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                    {
                        w.WriteLine(json);
                    }
                }
            }
        }
        public override void Initialization(BOMTerm model)
        {
            BaseInitialization(model);
            if (model.ParentID > 0)
            {
                var Parent = _BOMRepository.GetByID(model.ParentID.Value);
                model.ParentName = Parent.Code;
                model.CompanyID = Parent.CompanyID;
                model.CompanyName = Parent.CompanyName;
            }
            model.CCH1 = model.CCH1 ?? 0;
            model.CCW1 = model.CCW1 ?? 0;
            model.ICH1 = model.ICH1 ?? 0;
            model.ICW1 = model.ICW1 ?? 0;
        }
        public override async Task<BaseResult<BOMTerm>> SaveAsync(BaseParameter<BOMTerm> BaseParameter)
        {
            var result = new BaseResult<BOMTerm>();
            if (BaseParameter != null && BaseParameter.BaseModel != null && !string.IsNullOrEmpty(BaseParameter.BaseModel.Code))
            {
                var ModelCheck = await GetByCondition(o => o.CompanyID == BaseParameter.BaseModel.CompanyID && o.ParentID == BaseParameter.BaseModel.ParentID && o.Code == BaseParameter.BaseModel.Code).FirstOrDefaultAsync();
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    result = await AddAsync(BaseParameter);
                }
                try
                {
                    await SyncAsync(BaseParameter);
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }            
            return result;
        }
        public virtual async Task<BaseResult<BOMTerm>> SyncAsync(BaseParameter<BOMTerm> BaseParameter)
        {
            var result = new BaseResult<BOMTerm>();
            await SyncBOMDetailAsync(BaseParameter);
            await SyncBOMTermAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<BOMTerm>> SyncBOMDetailAsync(BaseParameter<BOMTerm> BaseParameter)
        {
            var result = new BaseResult<BOMTerm>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.Active == true)
                    {
                        if (BaseParameter.BaseModel.ParentID > 0)
                        {
                            BOMDetail BOMDetail = new BOMDetail();
                            BOMDetail.Active = BaseParameter.BaseModel.Active;
                            BOMDetail.ParentID = BaseParameter.BaseModel.ParentID;
                            BOMDetail.Note = "Term";
                            BOMDetail.FileName = BaseParameter.BaseModel.Note;
                            BOMDetail.MaterialCode02 = BaseParameter.BaseModel.Code;
                            BaseParameter<BOMDetail> BaseParameterBOMDetail = new BaseParameter<BOMDetail>();
                            BaseParameterBOMDetail.BaseModel = BOMDetail;
                            await _BOMDetailService.SaveAsync(BaseParameterBOMDetail);
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOMTerm>> SyncBOMTermAsync(BaseParameter<BOMTerm> BaseParameter)
        {
            var result = new BaseResult<BOMTerm>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.Active == true)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Code))
                            {
                                if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Name))
                                {
                                    if (BaseParameter.BaseModel.ParentID == null)
                                    {
                                        var ListBOMTerm = await GetByCondition(o => o.CompanyID == BaseParameter.BaseModel.CompanyID && o.Code == BaseParameter.BaseModel.Code && o.Name == BaseParameter.BaseModel.Name && o.SQ == BaseParameter.BaseModel.SQ && o.ParentID > 0).ToListAsync();
                                        var ListBOMTermParentID = ListBOMTerm.Select(o => o.ParentID).Distinct().ToList();
                                        var ListBOM = await _BOMRepository.GetByCondition(o => ListBOMTermParentID.Contains(o.ID)).ToListAsync();
                                        var ListBOMUpdate = new List<BOM>();
                                        for (var i = 0; i < ListBOMTerm.Count; i++)
                                        {
                                            var BOM = ListBOM.Where(o => o.ID == ListBOMTerm[i].ParentID).FirstOrDefault();
                                            if (BOM != null && BOM.ID > 0)
                                            {
                                                switch (ListBOMTerm[i].Note)
                                                {
                                                    case "1":
                                                        BOM.Strip1 = BaseParameter.BaseModel.Strip;

                                                        ListBOMTerm[i].CCH1 = BaseParameter.BaseModel.CCH1;
                                                        ListBOMTerm[i].CCW1 = BaseParameter.BaseModel.CCW1;
                                                        ListBOMTerm[i].ICH1 = BaseParameter.BaseModel.ICH1;
                                                        ListBOMTerm[i].ICW1 = BaseParameter.BaseModel.ICW1;

                                                        break;
                                                    case "2":
                                                        BOM.Strip2 = BaseParameter.BaseModel.Strip;

                                                        ListBOMTerm[i].CCH2 = BaseParameter.BaseModel.CCH1;
                                                        ListBOMTerm[i].CCW2 = BaseParameter.BaseModel.CCW1;
                                                        ListBOMTerm[i].ICH2 = BaseParameter.BaseModel.ICH1;
                                                        ListBOMTerm[i].ICW2 = BaseParameter.BaseModel.ICW1;
                                                        break;
                                                }
                                                ListBOMUpdate.Add(BOM);
                                            }

                                        }
                                        await _BOMTermRepository.UpdateRangeAsync(ListBOMTerm);
                                        await _BOMRepository.UpdateRangeAsync(ListBOMUpdate);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<BOMTerm>> GetByCompanyIDToListAsync(BaseParameter<BOMTerm> BaseParameter)
        {
            var result = new BaseResult<BOMTerm>();
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.ParentID == null).ToListAsync();
            }
            return result;
        }
    }
}

