namespace Service.Implement
{
    public class HRMNhanSuKeHoachCaLamViecService : BaseService<HRMNhanSuKeHoachCaLamViec, IHRMNhanSuKeHoachCaLamViecRepository>
    , IHRMNhanSuKeHoachCaLamViecService
    {
        private readonly IHRMNhanSuKeHoachCaLamViecRepository _HRMNhanSuKeHoachCaLamViecRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryProcessRepository _CategoryProcessRepository;
        private readonly ICategoryMachineRepository _CategoryMachineRepository;
        private readonly ICategorySUBRepository _CategorySUBRepository;
        private readonly ICompanyRepository _CompanyRepository;
        private readonly ICategoryChuyenLapRapRepository _CategoryChuyenLapRapRepository;
        private readonly IHRMChamCongNhatKyRepository _HRMChamCongNhatKyRepository;
        public HRMNhanSuKeHoachCaLamViecService(IHRMNhanSuKeHoachCaLamViecRepository HRMNhanSuKeHoachCaLamViecRepository
                , IWebHostEnvironment WebHostEnvironment
                , ICategoryDepartmentRepository CategoryDepartmentRepository
                , ICategoryProcessRepository CategoryProcessRepository
                , ICategoryMachineRepository CategoryMachineRepository
                , ICategorySUBRepository CategorySubRepository
                , ICompanyRepository CompanyRepository
                , ICategoryChuyenLapRapRepository CategoryChuyenLapRapRepository
                , IHRMChamCongNhatKyRepository HRMChamCongNhatKyRepository

            ) : base(HRMNhanSuKeHoachCaLamViecRepository)
        {
            _HRMNhanSuKeHoachCaLamViecRepository = HRMNhanSuKeHoachCaLamViecRepository;
            _WebHostEnvironment = WebHostEnvironment;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _CategoryProcessRepository = CategoryProcessRepository;
            _CategoryMachineRepository = CategoryMachineRepository;
            _CategorySUBRepository = CategorySubRepository;
            _CompanyRepository = CompanyRepository;
            _CategoryChuyenLapRapRepository = CategoryChuyenLapRapRepository;
            _HRMChamCongNhatKyRepository = HRMChamCongNhatKyRepository;
        }
        public override void InitializationSave(HRMNhanSuKeHoachCaLamViec model)
        {
            model.SortOrder = null;
            if (model.CategoryChuyenLapRapID > 0)
            {
                var CategoryChuyenLapRap = _CategoryChuyenLapRapRepository.GetByID(model.CategoryChuyenLapRapID.Value);
                model.CategoryChuyenLapRapName = CategoryChuyenLapRap.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryChuyenLapRapName))
                {
                    model.CategoryChuyenLapRapName = model.CategoryChuyenLapRapName.Trim();
                    var CategoryChuyenLapRap = _CategoryChuyenLapRapRepository.GetByName(model.CategoryChuyenLapRapName);
                    if (CategoryChuyenLapRap.ID == 0)
                    {
                        CategoryChuyenLapRap.Active = true;
                        CategoryChuyenLapRap.CompanyID = model.CompanyID;
                        CategoryChuyenLapRap.Name = model.CategoryChuyenLapRapName;
                        _CategoryChuyenLapRapRepository.Add(CategoryChuyenLapRap);
                    }
                    model.CategoryChuyenLapRapID = CategoryChuyenLapRap.ID;
                }
            }
            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                model.CategoryDepartmentName = CategoryDepartment.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryDepartmentName))
                {
                    model.CategoryDepartmentName = model.CategoryDepartmentName.Trim();
                    var CategoryDepartment = _CategoryDepartmentRepository.GetByName(model.CategoryDepartmentName);
                    if (CategoryDepartment.ID == 0)
                    {
                        CategoryDepartment.Active = true;
                        CategoryDepartment.CompanyID = model.CompanyID;
                        CategoryDepartment.Name = model.CategoryDepartmentName;
                        _CategoryDepartmentRepository.Add(CategoryDepartment);
                    }
                    model.CategoryDepartmentID = CategoryDepartment.ID;
                }
            }
            if (model.CategoryProcessID > 0)
            {
                var CategoryProcess = _CategoryProcessRepository.GetByID(model.CategoryProcessID.Value);
                model.CategoryProcessName = CategoryProcess.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryProcessName))
                {
                    model.CategoryProcessName = model.CategoryProcessName.Trim();
                    var CategoryProcess = _CategoryProcessRepository.GetByName(model.CategoryProcessName);
                    if (CategoryProcess.ID == 0)
                    {
                        CategoryProcess.Active = true;
                        CategoryProcess.Name = model.CategoryProcessName;
                        _CategoryProcessRepository.Add(CategoryProcess);
                    }
                    model.CategoryProcessID = CategoryProcess.ID;
                }
            }


            switch (model.Action)
            {
                case 1:
                case 2:
                case 3:
                    model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
                    model.Quantity02 = model.Quantity02 ?? 0;
                    model.Quantity07 = model.Quantity07 ?? 0;
                    model.Quantity08 = model.Quantity08 ?? 0;
                    //var ListHRMChamCongNhatKy = _HRMChamCongNhatKyRepository.GetByCondition(o => o.CategoryDepartmentIDBegin == model.CategoryDepartmentID && o.CategoryProcessID == model.CategoryProcessID && o.DateBegin != null && o.DateBegin.Value.Date == model.Date.Value.Date).ToList();
                    //if (ListHRMChamCongNhatKy.Count > 0)
                    //{
                    //    model.Quantity04 = ListHRMChamCongNhatKy.Where(o => o.IsSync != true).ToList().Count;
                    //    model.Quantity05 = ListHRMChamCongNhatKy.Where(o => o.IsSync == true).ToList().Count;
                    //}
                    model.Quantity04 = model.Quantity04 ?? 0;
                    model.Quantity05 = model.Quantity05 ?? 0;
                    model.Quantity09 = model.Quantity09 ?? 0;
                    model.Quantity10 = model.Quantity02 * (1 + model.Quantity09 / 100);
                    model.Quantity03 = model.Quantity04 + model.Quantity05;
                    model.Quantity06 = model.Quantity03 - model.Quantity02;
                    break;
            }
        }
        public override HRMNhanSuKeHoachCaLamViec SetModelByModelCheck(HRMNhanSuKeHoachCaLamViec Model, HRMNhanSuKeHoachCaLamViec ModelCheck)
        {
            if (ModelCheck != null)
            {
                if (ModelCheck.ID > 0)
                {
                    Model.ID = ModelCheck.ID;
                    Model.CreateUserID = ModelCheck.CreateUserID;
                    Model.CreateUserName = ModelCheck.CreateUserName;
                    Model.CreateUserCode = ModelCheck.CreateUserCode;
                    Model.CreateDate = ModelCheck.CreateDate;
                    Model.Active = Model.Active ?? ModelCheck.Active;
                    Model.SortOrder = Model.SortOrder ?? ModelCheck.SortOrder;
                    Model.CompanyID = Model.CompanyID ?? ModelCheck.CompanyID;
                    Model.Date = Model.Date ?? ModelCheck.Date;
                    Model.Action = Model.Action ?? ModelCheck.Action;
                    Model.CategoryChuyenLapRapID = Model.CategoryChuyenLapRapID ?? ModelCheck.CategoryChuyenLapRapID;
                    Model.CategoryDepartmentID = Model.CategoryDepartmentID ?? ModelCheck.CategoryDepartmentID;
                    Model.CategoryProcessID = Model.CategoryProcessID ?? ModelCheck.CategoryProcessID;
                    Model.CategoryMachineID = Model.CategoryMachineID ?? ModelCheck.CategoryMachineID;
                    Model.CategorySUBID = Model.CategorySUBID ?? ModelCheck.CategorySUBID;
                    Model.CategoryChuyenLapRapName = Model.CategoryChuyenLapRapName ?? ModelCheck.CategoryChuyenLapRapName;
                    Model.CategoryDepartmentName = Model.CategoryDepartmentName ?? ModelCheck.CategoryDepartmentName;
                    Model.CategoryProcessName = Model.CategoryProcessName ?? ModelCheck.CategoryProcessName;
                    Model.CategoryMachineName = Model.CategoryMachineName ?? ModelCheck.CategoryMachineName;
                    Model.CategorySUBName = Model.CategorySUBName ?? ModelCheck.CategorySUBName;
                    Model.Quantity01 = Model.Quantity01 ?? ModelCheck.Quantity01;
                    Model.Quantity02 = Model.Quantity02 ?? ModelCheck.Quantity02;
                    Model.Quantity03 = Model.Quantity03 ?? ModelCheck.Quantity03;
                    Model.Quantity04 = Model.Quantity04 ?? ModelCheck.Quantity04;
                    Model.Quantity05 = Model.Quantity05 ?? ModelCheck.Quantity05;
                    Model.Quantity06 = Model.Quantity06 ?? ModelCheck.Quantity06;
                    Model.Quantity07 = Model.Quantity07 ?? ModelCheck.Quantity07;
                    Model.Quantity08 = Model.Quantity08 ?? ModelCheck.Quantity08;
                    Model.Quantity09 = Model.Quantity09 ?? ModelCheck.Quantity09;
                    Model.Quantity11 = Model.Quantity11 ?? ModelCheck.Quantity11;
                    Model.Quantity12 = Model.Quantity12 ?? ModelCheck.Quantity12;
                    Model.Quantity13 = Model.Quantity13 ?? ModelCheck.Quantity13;
                }
            }
            return Model;
        }
        public override async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> SaveAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            if (BaseParameter != null && BaseParameter.BaseModel != null && BaseParameter.BaseModel.CompanyID > 0)
            {
                InitializationSave(BaseParameter.BaseModel);
                var ModelCheck = new HRMNhanSuKeHoachCaLamViec();
                if (BaseParameter.BaseModel.Date == null)
                {
                    ModelCheck = await GetByCondition(o => o.Action == BaseParameter.BaseModel.Action && o.CompanyID == BaseParameter.BaseModel.CompanyID && o.CategoryChuyenLapRapID == BaseParameter.BaseModel.CategoryChuyenLapRapID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.CategoryProcessID == BaseParameter.BaseModel.CategoryProcessID && o.CategoryMachineID == BaseParameter.BaseModel.CategoryMachineID && o.CategorySUBID == BaseParameter.BaseModel.CategorySUBID).FirstOrDefaultAsync();

                }
                else
                {
                    ModelCheck = await GetByCondition(o => o.Date != null && o.Date.Value.Date == BaseParameter.BaseModel.Date.Value.Date && o.Action == BaseParameter.BaseModel.Action && o.CompanyID == BaseParameter.BaseModel.CompanyID && o.CategoryChuyenLapRapID == BaseParameter.BaseModel.CategoryChuyenLapRapID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.CategoryProcessID == BaseParameter.BaseModel.CategoryProcessID && o.CategoryMachineID == BaseParameter.BaseModel.CategoryMachineID && o.CategorySUBID == BaseParameter.BaseModel.CategorySUBID).FirstOrDefaultAsync();
                }
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    result = await AddAsync(BaseParameter);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> SaveListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            if (BaseParameter != null && BaseParameter.List != null && BaseParameter.List.Count > 0)
            {
                BaseParameter.List = BaseParameter.List.OrderByDescending(o => o.SortOrder).ToList();
                foreach (var HRMNhanSuKeHoachCaLamViec in BaseParameter.List)
                {
                    var BaseParameterSave = new BaseParameter<HRMNhanSuKeHoachCaLamViec>();
                    BaseParameterSave.BaseModel = HRMNhanSuKeHoachCaLamViec;
                    await SaveAsync(BaseParameterSave);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCompanyID_DateToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            //BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            //if (BaseParameter.CompanyID < 1)
            //{
            //    BaseParameter.CompanyID = GlobalHelper.CompanyID;
            //}
            //BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            //BaseParameter.Action = BaseParameter.Action ?? 0;

            //var ListHRMChamCongNhatKy = await _HRMChamCongNhatKyRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.DateBegin != null && o.DateBegin.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
            //var HRMNhanSuKeHoachCaLamViecCheck = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date > BaseParameter.Date.Value.Date).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
            //if (HRMNhanSuKeHoachCaLamViecCheck == null)
            //{
            //    var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && (o.ParentID == 26 || o.ParentID == 196)).ToListAsync();
            //    var ListCategoryProcess = await _CategoryProcessRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();
            //    foreach (var categoryDepartment in ListCategoryDepartment)
            //    {
            //        foreach (var categoryProcess in ListCategoryProcess)
            //        {
            //            var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
            //            HRMNhanSuKeHoachCaLamViec.CompanyID = BaseParameter.CompanyID;
            //            HRMNhanSuKeHoachCaLamViec.Date = BaseParameter.Date;
            //            HRMNhanSuKeHoachCaLamViec.CategoryDepartmentID = categoryDepartment.ID;
            //            HRMNhanSuKeHoachCaLamViec.CategoryDepartmentName = categoryDepartment.Name;
            //            HRMNhanSuKeHoachCaLamViec.CategoryProcessID = categoryProcess.ID;
            //            HRMNhanSuKeHoachCaLamViec.CategoryProcessName = categoryProcess.Name;
            //            HRMNhanSuKeHoachCaLamViec.Display = categoryProcess.ParentName;
            //            HRMNhanSuKeHoachCaLamViec.Action = BaseParameter.Action;
            //            var ListHRMChamCongNhatKyQuantity05 = ListHRMChamCongNhatKy.Where(o => o.CategoryDepartmentIDBegin == categoryDepartment.ID && o.CategoryProcessID == categoryProcess.ID && o.IsSync != true).ToList();
            //            HRMNhanSuKeHoachCaLamViec.Quantity05 = ListHRMChamCongNhatKyQuantity05.Count;
            //            var ListHRMChamCongNhatKyQuantity06 = ListHRMChamCongNhatKy.Where(o => o.CategoryDepartmentIDBegin == categoryDepartment.ID && o.CategoryProcessID == categoryProcess.ID && o.IsSync == true).ToList();
            //            HRMNhanSuKeHoachCaLamViec.Quantity06 = ListHRMChamCongNhatKyQuantity06.Count;
            //            var BaseParameterSave = new BaseParameter<HRMNhanSuKeHoachCaLamViec>();
            //            BaseParameterSave.BaseModel = HRMNhanSuKeHoachCaLamViec;
            //            await SaveAsync(BaseParameterSave);
            //        }
            //    }
            //}
            //else
            //{
            //    if (HRMNhanSuKeHoachCaLamViecCheck != null && HRMNhanSuKeHoachCaLamViecCheck.ID > 0 && HRMNhanSuKeHoachCaLamViecCheck.Date != null)
            //    {
            //        var ListHRMNhanSuKeHoachCaLamViec = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date == HRMNhanSuKeHoachCaLamViecCheck.Date.Value.Date).ToListAsync();
            //        for (var i = 0; i < ListHRMNhanSuKeHoachCaLamViec.Count; i++)
            //        {
            //            ListHRMNhanSuKeHoachCaLamViec[i].ID = 0;
            //            ListHRMNhanSuKeHoachCaLamViec[i].Date = BaseParameter.Date;
            //            ListHRMNhanSuKeHoachCaLamViec[i].Quantity02 = ListHRMNhanSuKeHoachCaLamViec[i].Quantity01 * (1 + BaseParameter.Action / 100);

            //            var ListHRMChamCongNhatKyQuantity05 = ListHRMChamCongNhatKy.Where(o => o.CategoryDepartmentIDBegin == ListHRMNhanSuKeHoachCaLamViec[i].CategoryDepartmentID && o.CategoryProcessID == ListHRMNhanSuKeHoachCaLamViec[i].CategoryProcessID && o.IsSync != true).ToList();
            //            ListHRMNhanSuKeHoachCaLamViec[i].Quantity05 = ListHRMChamCongNhatKyQuantity05.Count;
            //            var ListHRMChamCongNhatKyQuantity06 = ListHRMChamCongNhatKy.Where(o => o.CategoryDepartmentIDBegin == ListHRMNhanSuKeHoachCaLamViec[i].CategoryProcessID && o.CategoryProcessID == ListHRMNhanSuKeHoachCaLamViec[i].CategoryProcessID && o.IsSync == true).ToList();
            //            ListHRMNhanSuKeHoachCaLamViec[i].Quantity06 = ListHRMChamCongNhatKyQuantity06.Count;

            //        }
            //        await _HRMNhanSuKeHoachCaLamViecRepository.AddRangeAsync(ListHRMNhanSuKeHoachCaLamViec);
            //    }
            //}
            //result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).OrderByDescending(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCategoryDepartmentID_ActionToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.Action > 0)
            {
                result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Action == BaseParameter.Action).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCompanyID_ActionToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            if (BaseParameter.CompanyID > 0 && BaseParameter.Action > 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Action == BaseParameter.Action).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByID_ActionToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            if (BaseParameter.ID > 0 && BaseParameter.Action > 0)
            {

                switch (BaseParameter.Action)
                {
                    case 1:
                    case 2:
                        result.List = await GetByCondition(o => o.CategoryChuyenLapRapID == BaseParameter.ID && o.Action == BaseParameter.Action).ToListAsync();
                        break;
                    case 3:
                        result.List = await GetByCondition(o => o.CategorySUBID == BaseParameter.ID && o.Action == BaseParameter.Action).ToListAsync();
                        break;
                }
            }
            return result;
        }

        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST01ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            //BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            //BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            //if (BaseParameter.CategoryDepartmentID > 0)
            //{
            //    var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.ID == BaseParameter.CategoryDepartmentID).ToListAsync();
            //    var ListCategoryProcess = await _CategoryProcessRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();
            //    foreach (var categoryDepartment in ListCategoryDepartment)
            //    {
            //        foreach (var categoryProcess in ListCategoryProcess)
            //        {
            //            var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
            //            HRMNhanSuKeHoachCaLamViec.CompanyID = 1;
            //            HRMNhanSuKeHoachCaLamViec.Date = BaseParameter.Date;
            //            HRMNhanSuKeHoachCaLamViec.CategoryDepartmentID = categoryDepartment.ID;
            //            HRMNhanSuKeHoachCaLamViec.CategoryDepartmentName = categoryDepartment.Name;
            //            HRMNhanSuKeHoachCaLamViec.CategoryProcessID = categoryProcess.ID;
            //            HRMNhanSuKeHoachCaLamViec.CategoryProcessName = categoryProcess.Name;
            //            HRMNhanSuKeHoachCaLamViec.Display = categoryProcess.ParentName;
            //            HRMNhanSuKeHoachCaLamViec.Quantity01 = Random.Shared.Next(50, 100);
            //            HRMNhanSuKeHoachCaLamViec.Quantity02 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity03 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity04 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity05 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity06 = Random.Shared.Next(-30, 10);
            //            var BaseParameterSave = new BaseParameter<HRMNhanSuKeHoachCaLamViec>();
            //            BaseParameterSave.Action = BaseParameter.Action;
            //            BaseParameterSave.BaseModel = HRMNhanSuKeHoachCaLamViec;
            //            await SaveAsync(BaseParameterSave);
            //        }
            //    }
            //    result.List = await GetByCondition(o => o.CompanyID == 1 && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).OrderByDescending(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            //}
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST02ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            //BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            //var ListCategoryMachine = await _CategoryMachineRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();
            //foreach (var CategoryMachine in ListCategoryMachine)
            //{
            //    var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
            //    HRMNhanSuKeHoachCaLamViec.CompanyID = 2;
            //    HRMNhanSuKeHoachCaLamViec.Date = BaseParameter.Date;
            //    HRMNhanSuKeHoachCaLamViec.CategoryDepartmentID = 0;
            //    HRMNhanSuKeHoachCaLamViec.CategoryDepartmentName = GlobalHelper.InitializationString;
            //    HRMNhanSuKeHoachCaLamViec.CategoryProcessID = CategoryMachine.ID;
            //    HRMNhanSuKeHoachCaLamViec.CategoryProcessName = CategoryMachine.Name;
            //    HRMNhanSuKeHoachCaLamViec.Display = CategoryMachine.ParentName;
            //    HRMNhanSuKeHoachCaLamViec.Quantity01 = Random.Shared.Next(1, 20);
            //    HRMNhanSuKeHoachCaLamViec.Quantity02 = Random.Shared.Next(300, 400);
            //    HRMNhanSuKeHoachCaLamViec.Quantity03 = Random.Shared.Next(300, 400);
            //    HRMNhanSuKeHoachCaLamViec.Quantity04 = Random.Shared.Next(10, 30);
            //    HRMNhanSuKeHoachCaLamViec.Quantity05 = Random.Shared.Next(10, 30);
            //    HRMNhanSuKeHoachCaLamViec.Quantity06 = Random.Shared.Next(10, 30);
            //    HRMNhanSuKeHoachCaLamViec.Quantity07 = Random.Shared.Next(10, 30);
            //    HRMNhanSuKeHoachCaLamViec.Quantity08 = Random.Shared.Next(-30, 10);
            //    var BaseParameterSave = new BaseParameter<HRMNhanSuKeHoachCaLamViec>();
            //    BaseParameterSave.Action = BaseParameter.Action;
            //    BaseParameterSave.BaseModel = HRMNhanSuKeHoachCaLamViec;
            //    await SaveAsync(BaseParameterSave);
            //}
            //result.List = await GetByCondition(o => o.CompanyID == 2 && o.CategoryDepartmentID == 0).OrderByDescending(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST03ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            //BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            //BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            //if (BaseParameter.ID > 0)
            //{
            //    var ListCategorySUB = await _CategorySUBRepository.GetByCondition(o => o.ID == BaseParameter.ID).ToListAsync();
            //    var ListCategoryProcess = await _CategoryProcessRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();
            //    foreach (var CategorySUB in ListCategorySUB)
            //    {
            //        foreach (var categoryProcess in ListCategoryProcess)
            //        {
            //            var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
            //            HRMNhanSuKeHoachCaLamViec.CompanyID = 3;
            //            HRMNhanSuKeHoachCaLamViec.Date = BaseParameter.Date;
            //            HRMNhanSuKeHoachCaLamViec.CategoryDepartmentID = CategorySUB.ID;
            //            HRMNhanSuKeHoachCaLamViec.CategoryDepartmentName = CategorySUB.Name;
            //            HRMNhanSuKeHoachCaLamViec.CategoryProcessID = categoryProcess.ID;
            //            HRMNhanSuKeHoachCaLamViec.CategoryProcessName = categoryProcess.Name;
            //            HRMNhanSuKeHoachCaLamViec.Display = categoryProcess.ParentName;
            //            HRMNhanSuKeHoachCaLamViec.Quantity01 = Random.Shared.Next(50, 100);
            //            HRMNhanSuKeHoachCaLamViec.Quantity02 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity03 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity04 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity05 = Random.Shared.Next(10, 30);
            //            HRMNhanSuKeHoachCaLamViec.Quantity06 = Random.Shared.Next(-30, 10);
            //            var BaseParameterSave = new BaseParameter<HRMNhanSuKeHoachCaLamViec>();
            //            BaseParameterSave.Action = BaseParameter.Action;
            //            BaseParameterSave.BaseModel = HRMNhanSuKeHoachCaLamViec;
            //            await SaveAsync(BaseParameterSave);
            //        }
            //    }
            //    result.List = await GetByCondition(o => o.CompanyID == 3 && o.CategoryDepartmentID == BaseParameter.ID).OrderByDescending(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            //}
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST04ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            //var ListCompany = await _CompanyRepository.GetByCondition(o => o.Active == true && o.ParentID == 11).ToListAsync();
            //foreach (var Company in ListCompany)
            //{
            //    var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
            //    HRMNhanSuKeHoachCaLamViec.CompanyID = 4;
            //    HRMNhanSuKeHoachCaLamViec.Date = BaseParameter.Date;
            //    HRMNhanSuKeHoachCaLamViec.CategoryDepartmentID = Company.ID;
            //    HRMNhanSuKeHoachCaLamViec.CategoryDepartmentName = Company.Code;
            //    HRMNhanSuKeHoachCaLamViec.Quantity01 = Random.Shared.Next(50, 500);
            //    HRMNhanSuKeHoachCaLamViec.Quantity02 = Random.Shared.Next(50, 500);
            //    HRMNhanSuKeHoachCaLamViec.Quantity03 = Random.Shared.Next(50, 500);
            //    HRMNhanSuKeHoachCaLamViec.Quantity04 = Random.Shared.Next(50, 500);
            //    HRMNhanSuKeHoachCaLamViec.Quantity05 = Random.Shared.Next(-500, 500);
            //    var BaseParameterSave = new BaseParameter<HRMNhanSuKeHoachCaLamViec>();
            //    BaseParameterSave.Action = BaseParameter.Action;
            //    BaseParameterSave.BaseModel = HRMNhanSuKeHoachCaLamViec;
            //    await SaveAsync(BaseParameterSave);
            //}
            //result.List = await GetByCondition(o => o.CompanyID == 4).OrderByDescending(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST05ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            result.List = new List<HRMNhanSuKeHoachCaLamViec>();
            //var ListCompany = await _CompanyRepository.GetByCondition(o => o.Active == true && o.ParentID == 11).ToListAsync();
            //foreach (var Company in ListCompany)
            //{
            //    var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
            //    HRMNhanSuKeHoachCaLamViec.CompanyID = 5;
            //    HRMNhanSuKeHoachCaLamViec.Date = BaseParameter.Date;
            //    HRMNhanSuKeHoachCaLamViec.CategoryDepartmentID = Company.ID;
            //    HRMNhanSuKeHoachCaLamViec.CategoryDepartmentName = Company.Code;
            //    HRMNhanSuKeHoachCaLamViec.Quantity01 = Random.Shared.Next(1, 50);
            //    HRMNhanSuKeHoachCaLamViec.Quantity02 = Random.Shared.Next(1, 50);
            //    HRMNhanSuKeHoachCaLamViec.Quantity03 = Random.Shared.Next(1, 50);
            //    var BaseParameterSave = new BaseParameter<HRMNhanSuKeHoachCaLamViec>();
            //    BaseParameterSave.Action = BaseParameter.Action;
            //    BaseParameterSave.BaseModel = HRMNhanSuKeHoachCaLamViec;
            //    await SaveAsync(BaseParameterSave);
            //}
            //result.List = await GetByCondition(o => o.CompanyID == 5).OrderByDescending(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByID_ActionToExcelAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            BaseParameter.Action = BaseParameter.Action ?? 1;
            result = await GetByID_ActionToListAsync(BaseParameter);
            string fileName = "ERP_Performance_" + BaseParameter.Action + "_" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
            var streamExport = new MemoryStream();
            switch (BaseParameter.Action)
            {
                case 1:
                    InitializationExcel01(result.List, streamExport);
                    break;
                case 2:
                    InitializationExcel02(result.List, streamExport);
                    break;
                case 3:
                    InitializationExcel03(result.List, streamExport);
                    break;
            }
            var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
            using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
            {
                streamExport.CopyTo(stream);
            }
            result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
            return result;
        }

        private void InitializationExcel01(List<HRMNhanSuKeHoachCaLamViec> list, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Sheet01");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Quy trình lắp ráp";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phân loại công đoạn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tên công đoạn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CT/Giây";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự mục tiêu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự được chọn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự ca ngày";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự ca đêm";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Thừa / thiếu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Hour";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;


                foreach (HRMNhanSuKeHoachCaLamViec item in list)
                {
                    workSheet.Cells[row, 1].Value = item.CategoryChuyenLapRapName;
                    workSheet.Cells[row, 2].Value = item.Display;
                    workSheet.Cells[row, 3].Value = item.CategoryProcessName;
                    workSheet.Cells[row, 4].Value = item.Quantity01;
                    workSheet.Cells[row, 5].Value = item.Quantity02;
                    workSheet.Cells[row, 6].Value = item.Quantity03;
                    workSheet.Cells[row, 7].Value = item.Quantity04;
                    workSheet.Cells[row, 8].Value = item.Quantity05;
                    workSheet.Cells[row, 9].Value = item.Quantity06;
                    workSheet.Cells[row, 10].Value = item.Quantity14;
                    workSheet.Cells[row, 11].Value = item.Quantity15;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        private void InitializationExcel02(List<HRMNhanSuKeHoachCaLamViec> list, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Sheet01");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Quy trình lắp ráp";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phân loại công đoạn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tên công đoạn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Thiết bị hiện có";
                column = column + 1;
                workSheet.Cells[row, column].Value = "UPH mục tiêu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "UPH Trung bình";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự mục tiêu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự được chọn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự ca ngày";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự ca đêm";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Thừa / thiếu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Hour";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;


                foreach (HRMNhanSuKeHoachCaLamViec item in list)
                {
                    workSheet.Cells[row, 1].Value = item.CategoryChuyenLapRapName;
                    workSheet.Cells[row, 2].Value = item.Display;
                    workSheet.Cells[row, 3].Value = item.CategoryProcessName;
                    workSheet.Cells[row, 4].Value = item.Quantity11;
                    workSheet.Cells[row, 5].Value = item.Quantity12;
                    workSheet.Cells[row, 6].Value = item.Quantity13;
                    workSheet.Cells[row, 7].Value = item.Quantity02;
                    workSheet.Cells[row, 8].Value = item.Quantity03;
                    workSheet.Cells[row, 9].Value = item.Quantity04;
                    workSheet.Cells[row, 10].Value = item.Quantity05;
                    workSheet.Cells[row, 11].Value = item.Quantity06;
                    workSheet.Cells[row, 12].Value = item.Quantity14;
                    workSheet.Cells[row, 13].Value = item.Quantity15;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        private void InitializationExcel03(List<HRMNhanSuKeHoachCaLamViec> list, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Sheet01");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Quy trình SUB";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phân loại công đoạn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tên công đoạn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CT/Giây";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự mục tiêu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự được chọn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự ca ngày";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân sự ca đêm";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Thừa / thiếu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Hour";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;


                foreach (HRMNhanSuKeHoachCaLamViec item in list)
                {
                    workSheet.Cells[row, 1].Value = item.CategorySUBName;
                    workSheet.Cells[row, 2].Value = item.Display;
                    workSheet.Cells[row, 3].Value = item.CategoryProcessName;
                    workSheet.Cells[row, 4].Value = item.Quantity01;
                    workSheet.Cells[row, 5].Value = item.Quantity02;
                    workSheet.Cells[row, 6].Value = item.Quantity03;
                    workSheet.Cells[row, 7].Value = item.Quantity04;
                    workSheet.Cells[row, 8].Value = item.Quantity05;
                    workSheet.Cells[row, 9].Value = item.Quantity06;
                    workSheet.Cells[row, 10].Value = item.Quantity14;
                    workSheet.Cells[row, 11].Value = item.Quantity15;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }

    }
}

