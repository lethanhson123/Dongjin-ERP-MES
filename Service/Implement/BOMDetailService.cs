namespace Service.Implement
{
    public class BOMDetailService : BaseService<BOMDetail, IBOMDetailRepository>
    , IBOMDetailService
    {
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMRepository _BOMRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly ICategoryUnitRepository _CategoryUnitRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly IMaterialConvertRepository _MaterialConvertRepository;
        private readonly ICategoryFamilyService _CategoryFamilyService;

        public BOMDetailService(IBOMDetailRepository BOMDetailRepository
            , IWebHostEnvironment webHostEnvironment
            , IBOMRepository BOMRepository
            , IMaterialRepository materialRepository
            , ICategoryUnitRepository categoryUnitRepository
            , ICategoryDepartmentRepository categoryDepartmentRepository
            , IMaterialConvertRepository materialConvertRepository
            , ICategoryFamilyService CategoryFamilyService
            ) : base(BOMDetailRepository)
        {
            _BOMDetailRepository = BOMDetailRepository;
            _WebHostEnvironment = webHostEnvironment;
            _BOMRepository = BOMRepository;
            _MaterialRepository = materialRepository;
            _CategoryUnitRepository = categoryUnitRepository;
            _CategoryDepartmentRepository = categoryDepartmentRepository;
            _MaterialConvertRepository = materialConvertRepository;
            _CategoryFamilyService = CategoryFamilyService;
        }
        public override void BaseInitialization(BOMDetail model)
        {
            string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, model.GetType().Name);
            bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
            if (!isFolderExists)
            {
                System.IO.Directory.CreateDirectory(folderPathRoot);
            }
            string fileName = model.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode + ".json";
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
        public override void InitializationSave(BOMDetail model)
        {
            BaseInitialization(model);
            if (model.ParentID > 0)
            {
                var Parent = _BOMRepository.GetByID(model.ParentID.Value);
                model.ParentName = Parent.Code;
                model.Version = Parent.Version;
                model.MaterialID01 = Parent.MaterialID;
                model.CompanyID = Parent.CompanyID;
                model.CompanyName = Parent.CompanyName;
                model.OriginalEquipmentManufacturer = Parent.OriginalEquipmentManufacturer;
            }
            if (string.IsNullOrEmpty(model.Code))
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(GlobalHelper.DepartmentIDCutting.Value);
                model.Code = CategoryDepartment.Code;
            }
            if (model.MaterialID01 > 0)
            {
            }
            else
            {
                var Material = _MaterialRepository.GetByDescription(model.MaterialCode01, model.CompanyID);
                model.MaterialID01 = Material.ID;
            }
            if (model.MaterialID01 > 0)
            {
                var Material = _MaterialRepository.GetByID(model.MaterialID01.Value);
                model.MaterialCode01 = Material.Code;
                model.MaterialName01 = Material.Name;
                model.CategoryMaterialID01 = Material.CategoryMaterialID;
                model.CategoryMaterialName01 = Material.CategoryMaterialName;

            }
            if (model.MaterialID02 > 0)
            {
            }
            else
            {
                var Material = _MaterialRepository.GetByDescription(model.MaterialCode02, model.CompanyID);
                model.MaterialID02 = Material.ID;
            }
            if (model.MaterialID02 > 0)
            {
                var Material = _MaterialRepository.GetByID(model.MaterialID02.Value);
                model.MaterialCode02 = Material.Code;
                model.MaterialName02 = Material.Name;
                model.CategoryMaterialID02 = Material.CategoryMaterialID;
                model.CategoryMaterialName02 = Material.CategoryMaterialName;
            }
            if (model.MaterialIDRoot > 0)
            {
            }
            else
            {
                var Material = _MaterialRepository.GetByDescription(model.MaterialCodeRoot, model.CompanyID);
                model.MaterialIDRoot = Material.ID;
            }
            if (model.MaterialIDRoot > 0)
            {
                var Material = _MaterialRepository.GetByID(model.MaterialIDRoot.Value);
                model.MaterialCodeRoot = Material.Code;
                model.MaterialNameRoot = Material.Name;

                if (Material.ID > 0)
                {
                    model.MaterialID02 = model.MaterialIDRoot;
                    model.MaterialCode02 = model.MaterialCodeRoot;
                    model.MaterialName02 = model.MaterialNameRoot;

                    var Material02 = _MaterialRepository.GetByID(model.MaterialID02.Value);
                    Material02.Active = false;
                    _MaterialRepository.Update(Material02);

                    var MaterialConvert = _MaterialConvertRepository.GetByCondition(o => o.ParentID == Material.ID && o.Code == Material02.Code).FirstOrDefault();
                    if (MaterialConvert == null)
                    {
                        MaterialConvert = new MaterialConvert();
                        MaterialConvert.ParentID = Material.ID;
                        MaterialConvert.Code = Material02.Code;
                        _MaterialConvertRepository.Add(MaterialConvert);
                    }
                }
            }
            if (model.CategoryUnitID01 > 0)
            {
                if (string.IsNullOrEmpty(model.CategoryUnitName01))
                {
                    var CategoryUnit = _CategoryUnitRepository.GetByID(model.CategoryUnitID01.Value);
                    model.CategoryUnitName01 = CategoryUnit.Name;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryUnitName01))
                {
                    model.CategoryUnitName01 = model.CategoryUnitName01.Trim();
                    var CategoryUnit = _CategoryUnitRepository.GetByName(model.CategoryUnitName01);
                    if (CategoryUnit.ID == 0)
                    {
                        CategoryUnit.Active = true;
                        CategoryUnit.Name = model.CategoryUnitName01;
                        _CategoryUnitRepository.Add(CategoryUnit);
                    }
                    model.CategoryUnitID01 = CategoryUnit.ID;
                }
            }
            if (model.CategoryUnitID02 > 0)
            {
                if (string.IsNullOrEmpty(model.CategoryUnitName02))
                {
                    var CategoryUnit = _CategoryUnitRepository.GetByID(model.CategoryUnitID02.Value);
                    model.CategoryUnitName02 = CategoryUnit.Name;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryUnitName02))
                {
                    model.CategoryUnitName02 = model.CategoryUnitName02.Trim();
                    var CategoryUnit = _CategoryUnitRepository.GetByName(model.CategoryUnitName02);
                    if (CategoryUnit.ID == 0)
                    {
                        CategoryUnit.Active = true;
                        CategoryUnit.Name = model.CategoryUnitName02;
                        _CategoryUnitRepository.Add(CategoryUnit);
                    }
                    model.CategoryUnitID02 = CategoryUnit.ID;
                }
            }
            model.Quantity01 = model.Quantity01 ?? 1;
            model.Quantity02 = model.Quantity02 ?? 1;
            model.QuantityActual = model.QuantityActual ?? model.Quantity02;
            model.QuantityCompare = model.QuantityActual - model.Quantity02;
            model.Percent = 0;
            if (model.Quantity02 > 0)
            {
                model.Percent = (model.QuantityCompare / model.Quantity02) * 100;
            }

            if (string.IsNullOrEmpty(model.Note))
            {
                if (!string.IsNullOrEmpty(model.Wire))
                {
                    model.Note = "WIRE";
                }
            }
            if (model.Note == GlobalHelper.WIRE)
            {
                if (model.Quantity03 == null)
                {
                    model.Quantity03 = model.Quantity02 * 1000;
                }
            }
        }
        public override BOMDetail SetModelByModelCheck(BOMDetail Model, BOMDetail ModelCheck)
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
                    Model.ParentID = Model.ParentID ?? ModelCheck.ParentID;
                    Model.MaterialID01 = Model.MaterialID01 ?? ModelCheck.MaterialID01;
                    Model.MaterialID02 = Model.MaterialID02 ?? ModelCheck.MaterialID02;
                }
            }
            return Model;
        }
        public override async Task<BaseResult<BOMDetail>> SaveAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            if (BaseParameter.BaseModel.ID == 0)
            {
                InitializationSave(BaseParameter.BaseModel);
                var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.MaterialID02 == BaseParameter.BaseModel.MaterialID02).FirstOrDefaultAsync();
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            }
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            if (result.BaseModel != null && result.BaseModel.ID > 0)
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
        public virtual async Task<BaseResult<BOMDetail>> SyncAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            //await SyncSQLAsync(BaseParameter);
            await SyncBOMDetailAsync(BaseParameter);
            //await SyncCategoryFamilyAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> SyncBOMDetailAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            try
            {
                if (BaseParameter.BaseModel != null)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        if (BaseParameter.BaseModel.ParentID > 0)
                        {
                            var ListBOMDetailRemove = await _BOMDetailRepository.GetByCondition(o => o.MaterialID02 == null || o.MaterialID02 <= 0).ToListAsync();
                            await _BOMDetailRepository.RemoveRangeAsync(ListBOMDetailRemove);

                            if (BaseParameter.BaseModel.MaterialID02 > 0)
                            {
                                var Material = await _MaterialRepository.GetByIDAsync(BaseParameter.BaseModel.MaterialID02.Value);
                                var BOM = await _BOMRepository.GetByIDAsync(BaseParameter.BaseModel.ParentID.Value);
                                if (BOM != null && BOM.ID > 0)
                                {
                                    var ListBOM = new List<BOM>();
                                    var BOMRoot = new BOM();
                                    if (BOM.ParentID > 0)
                                    {
                                        ListBOM = await _BOMRepository.GetByParentIDAndActiveToListAsync(BOM.ParentID.Value, true);
                                        BOMRoot = await _BOMRepository.GetByIDAsync(BOM.ParentID.Value);
                                    }
                                    else
                                    {
                                        ListBOM = await _BOMRepository.GetByParentIDAndActiveToListAsync(BOM.ID, true);
                                        BOMRoot = BOM;
                                    }
                                    if (ListBOM.Count > 0)
                                    {
                                        var ListBOMID = ListBOM.Select(o => o.ID).Distinct().ToList();
                                        var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => o.Active == true && ListBOMID.Contains(o.ParentID ?? 0) && o.MaterialID02 == BaseParameter.BaseModel.MaterialID02).ToListAsync();
                                        if (ListBOMDetail.Count > 0)
                                        {
                                            BaseParameter.BaseModel.QuantitySumActual = ListBOMDetail.Sum(o => o.Quantity02 ?? 0);
                                            if (Material.CategoryFamilyName == GlobalHelper.WIRE)
                                            {
                                                BaseParameter.BaseModel.QuantitySumActual = BaseParameter.BaseModel.QuantitySumActual / 1000;
                                            }
                                            BaseParameter.BaseModel.Quantity02 = BaseParameter.BaseModel.Quantity02 ?? 0;
                                            BaseParameter.BaseModel.QuantitySumActual = BaseParameter.BaseModel.QuantitySumActual ?? 0;
                                            BaseParameter.BaseModel.QuantitySumCompare = BaseParameter.BaseModel.QuantitySumActual - BaseParameter.BaseModel.Quantity02;
                                            BaseParameter.BaseModel.QuantitySumCompare = BaseParameter.BaseModel.QuantitySumCompare ?? 0;
                                            BaseParameter.BaseModel.PercentSum = 0;
                                            if (BaseParameter.BaseModel.QuantitySumActual > 0)
                                            {
                                                BaseParameter.BaseModel.PercentSum = BaseParameter.BaseModel.QuantitySumCompare / BaseParameter.BaseModel.QuantitySumActual * 100;
                                            }
                                            await _BOMDetailRepository.UpdateAsync(BaseParameter.BaseModel);

                                            var BOMDetailRoot = await _BOMDetailRepository.GetByCondition(o => o.Active == true && o.ParentID == BOMRoot.ID && o.MaterialID02 == BaseParameter.BaseModel.MaterialID02).FirstOrDefaultAsync();
                                            if (BOMDetailRoot == null)
                                            {
                                                BOMDetailRoot = new BOMDetail();
                                                BOMDetailRoot.ParentID = BOMRoot.ID;
                                            }
                                            BOMDetailRoot.QuantitySumActual = ListBOMDetail.Sum(o => o.Quantity02 ?? 0);
                                            if (Material.CategoryFamilyName == GlobalHelper.WIRE)
                                            {
                                                BOMDetailRoot.QuantitySumActual = BOMDetailRoot.QuantitySumActual / 1000;
                                            }
                                            BOMDetailRoot.Quantity02 = BOMDetailRoot.Quantity02 ?? 0;
                                            BOMDetailRoot.QuantitySumActual = BOMDetailRoot.QuantitySumActual ?? 0;
                                            BOMDetailRoot.QuantitySumCompare = BOMDetailRoot.QuantitySumActual - BOMDetailRoot.Quantity02;
                                            BOMDetailRoot.QuantitySumCompare = BOMDetailRoot.QuantitySumCompare ?? 0;
                                            BOMDetailRoot.PercentSum = 0;
                                            if (BOMDetailRoot.QuantitySumActual > 0)
                                            {
                                                BOMDetailRoot.PercentSum = BOMDetailRoot.QuantitySumCompare / BOMDetailRoot.QuantitySumActual * 100;
                                            }
                                            if (BOMDetailRoot.ID > 0)
                                            {
                                                await _BOMDetailRepository.UpdateAsync(BOMDetailRoot);
                                            }
                                            else
                                            {
                                                var BaseParameterRoot = new BaseParameter<BOMDetail>();
                                                BaseParameterRoot.BaseModel = BOMDetailRoot;
                                                await SaveAsync(BaseParameterRoot);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> SyncCategoryFamilyAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.MaterialID02 > 0)
                    {
                        if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Description))
                        {
                            string Description = BaseParameter.BaseModel.Description;
                            Description = Description.Trim();
                            Description = Description.ToUpper();
                            if (Description.Contains(GlobalHelper.WIRE))
                            {
                                Description = GlobalHelper.WIRE;
                            }
                            var CategoryFamily = await _CategoryFamilyService.GetByCondition(o => o.Name == Description).FirstOrDefaultAsync();
                            if (CategoryFamily == null)
                            {
                                CategoryFamily = new CategoryFamily();
                                CategoryFamily.Active = false;
                                CategoryFamily.Name = Description;
                                var BaseParameterCategoryFamily = new BaseParameter<CategoryFamily>();
                                BaseParameterCategoryFamily.BaseModel = CategoryFamily;
                                await _CategoryFamilyService.SaveAsync(BaseParameterCategoryFamily);
                                CategoryFamily = BaseParameterCategoryFamily.BaseModel;
                            }
                            if (CategoryFamily != null && CategoryFamily.ID > 0)
                            {
                                var Material = await _MaterialRepository.GetByIDAsync(BaseParameter.BaseModel.MaterialID02.Value);
                                if (Material != null && Material.ID > 0)
                                {
                                    Material.CategoryFamilyID = CategoryFamily.ID;
                                    Material.CategoryFamilyName = CategoryFamily.Name;
                                    await _MaterialRepository.UpdateAsync(Material);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> Update2026Async(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            if (BaseParameter.List != null && BaseParameter.List.Count > 0)
            {
                for (var i = 0; i < BaseParameter.List.Count; i++)
                {
                    BaseParameter.List[i].CompanyID = 0;
                    BaseParameter.List[i].Active = false;
                    BaseParameter.List[i].ParentID = -1;
                }
                result.Count = await _BOMDetailRepository.UpdateRangeAsync(BaseParameter.List);
            }
            return result;
        }
        public override async Task<BaseResult<BOMDetail>> GetBySearchStringToListAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            result.List = new List<BOMDetail>();
            if (BaseParameter.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await _BOMDetailRepository.GetByCondition(o => o.ParentID > 0 && o.MaterialCode02 == BaseParameter.SearchString).ToListAsync();
                if (result.List.Count == 0)
                {
                    result.List = await _BOMDetailRepository.GetByCondition(o => o.ParentID > 0 && o.MaterialCode01 == BaseParameter.SearchString).ToListAsync();
                }
            }
            if (BaseParameter.Active == true)
            {
                result.List = result.List.Where(o => o.Code == null).ToList();
            }
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> GetByCompanyID_SearchStringToListAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            result.List = new List<BOMDetail>();
            if (BaseParameter.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                var ListBOM = await _BOMRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true).ToListAsync();
                if (ListBOM.Count > 0)
                {
                    var ListBOMID = ListBOM.Select(o => o.ID).Distinct().ToList();
                    result.List = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && o.MaterialCode02 == BaseParameter.SearchString).ToListAsync();
                    if (result.List.Count == 0)
                    {
                        result.List = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.MaterialCode02) && o.MaterialCode02.Contains(BaseParameter.SearchString)).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && o.MaterialCode01 == BaseParameter.SearchString).ToListAsync();
                    }
                }
            }
            if (BaseParameter.Active == true)
            {
                result.List = result.List.Where(o => o.Code == null).ToList();
            }
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            result.List = new List<BOMDetail>();
            BaseParameter.Quantity = BaseParameter.Quantity ?? 0;
            if (BaseParameter.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.Name))
            {
                var ListBOMCompany = await _BOMRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true).ToListAsync();
                if (BaseParameter.Active == true)
                {
                    BaseParameter.Name = BaseParameter.Name.Trim();
                    var BOM = new BOM();
                    if (!string.IsNullOrEmpty(BaseParameter.Code))
                    {
                        BaseParameter.Code = BaseParameter.Code.Trim();
                        BOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.Code == BaseParameter.Code && o.MaterialCode == BaseParameter.Name).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                    }
                    else
                    {
                        BOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.MaterialCode == BaseParameter.Name).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                    }
                    if (BOM != null && BOM.ID > 0)
                    {
                        var ListBOM = await _BOMRepository.GetByParentIDAndActiveToListAsync(BOM.ID, true);
                        if (ListBOM.Count > 0)
                        {
                            var ListBOMMaterialCode = ListBOM.Where(o => !string.IsNullOrEmpty(o.MaterialCode)).Select(o => o.MaterialCode).Distinct().ToList();
                            var ListMaterialCode = string.Join(",", ListBOMMaterialCode);
                            ListMaterialCode = ListMaterialCode.Replace(",", "','");
                            ListMaterialCode = "'" + ListMaterialCode + "'";
                            string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                            string sql = @"select * from trackmtim where RACKCODE NOT IN ('OUTPUT') AND LEAD_NM IN (" + ListMaterialCode + ")";
                            DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                            var Listtrackmtim = new List<trackmtim>();
                            if (ds.Tables.Count > 0)
                            {
                                Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(ds.Tables[0]));
                            }
                            foreach (var MaterialCode in ListBOMMaterialCode)
                            {
                                BOMDetail BOMDetail = new BOMDetail();
                                BOMDetail.ParentID = BOM.ID;
                                BOMDetail.Active = true;
                                BOMDetail.RowVersion = 0;
                                var BOMSub = ListBOM.Where(o => o.MaterialCode == MaterialCode).FirstOrDefault();
                                if (BOMSub != null && BOMSub.ID > 0)
                                {
                                    if (BOMSub.IsSPST == true)
                                    {
                                        BOMDetail.Active = false;
                                    }
                                    if (BOMSub.IsLeadNo == true)
                                    {
                                        if (!string.IsNullOrEmpty(BOMSub.ParentName01))
                                        {
                                            var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == BOMSub.ParentName01).ToList();
                                            BOMDetail.RowVersion = BOMDetail.RowVersion + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                        }
                                        if (!string.IsNullOrEmpty(BOMSub.ParentName02))
                                        {
                                            var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == BOMSub.ParentName02).ToList();
                                            BOMDetail.RowVersion = BOMDetail.RowVersion + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                        }
                                        if (!string.IsNullOrEmpty(BOMSub.ParentName03))
                                        {
                                            var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == BOMSub.ParentName03).ToList();
                                            BOMDetail.RowVersion = BOMDetail.RowVersion + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                        }
                                        if (!string.IsNullOrEmpty(BOMSub.ParentName04))
                                        {
                                            var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == BOMSub.ParentName04).ToList();
                                            BOMDetail.RowVersion = BOMDetail.RowVersion + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                        }
                                    }
                                }
                                BOMDetail.CompanyID = BaseParameter.CompanyID;
                                BOMDetail.Code = BaseParameter.Code;
                                BOMDetail.Name = BaseParameter.Name;
                                BOMDetail.Display = MaterialCode;
                                var ListBOMSub = ListBOMCompany.Where(o => o.MaterialCode == MaterialCode).ToList();
                                BOMDetail.Description = string.Join(" | ", ListBOMSub.Select(o => o.ParentName).Distinct().ToList());
                                var ListtrackmtimSub = Listtrackmtim.Where(o => o.LEAD_NM == MaterialCode).ToList();
                                BOMDetail.SortOrder = ListtrackmtimSub.Sum(o => (int?)o.QTY);
                                BOMDetail.QuantityActual = BOMDetail.SortOrder + BOMDetail.RowVersion;
                                BOMDetail.Quantity01 = BaseParameter.Quantity;
                                BOMDetail.Quantity02 = BOMDetail.Quantity01 - BOMDetail.QuantityActual;
                                result.List.Add(BOMDetail);
                            }
                        }
                    }
                }
                else
                {
                    string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                    string sql = @"select * from trackmtim where RACKCODE NOT IN ('OUTPUT') AND LEAD_NM IN ('" + BaseParameter.Name + "')";
                    DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    var Listtrackmtim = new List<trackmtim>();
                    if (ds.Tables.Count > 0)
                    {
                        Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(ds.Tables[0]));
                    }
                    BOMDetail BOMDetail = new BOMDetail();
                    BOMDetail.CompanyID = BaseParameter.CompanyID;
                    BOMDetail.Code = BaseParameter.Code;
                    BOMDetail.Name = BaseParameter.Name;
                    BOMDetail.Display = string.Join(",", Listtrackmtim.Select(o => o.LEAD_NM).Distinct().ToList());
                    var ListBOMSub = ListBOMCompany.Where(o => o.MaterialCode == BOMDetail.Display).ToList();
                    BOMDetail.Description = string.Join(",", ListBOMSub.Select(o => o.ParentName).Distinct().ToList());
                    BOMDetail.QuantityActual = Listtrackmtim.Sum(o => (decimal?)o.QTY);
                    BOMDetail.Quantity01 = BaseParameter.Quantity;
                    BOMDetail.Quantity02 = BaseParameter.Quantity - BOMDetail.QuantityActual;
                    result.List.Add(BOMDetail);
                }

            }
            result.List = result.List.OrderByDescending(o => o.Active).ThenBy(o => o.Display).ToList();
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> SyncFinishGoodsListOftrackmtimAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            if (BaseParameter.CompanyID > 0)
            {
                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                string sql = @"select * from trackmtim where RACKCODE NOT IN ('OUTPUT') AND FinishGoodsList IS NULL";
                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                var Listtrackmtim = new List<trackmtim>();
                if (ds.Tables.Count > 0)
                {
                    Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(ds.Tables[0]));
                }
                if (Listtrackmtim.Count > 0)
                {
                    var ListBOM = await _BOMRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true).ToListAsync();
                    for (int i = 0; i < Listtrackmtim.Count; i++)
                    {
                        var ListBOMSub = ListBOM.Where(o => o.MaterialCode == Listtrackmtim[i].LEAD_NM).ToList();
                        if (ListBOMSub.Count > 0)
                        {
                            var ListBOMSubParentName = ListBOMSub.Select(o => o.ParentName).Distinct().ToList();
                            Listtrackmtim[i].FinishGoodsList = string.Join(",", ListBOMSubParentName);
                            sql = @"update trackmtim set FinishGoodsList='" + Listtrackmtim[i].FinishGoodsList + "' where TRACK_IDX=" + Listtrackmtim[i].TRACK_IDX;
                            await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> ExportByParentIDToExcelAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            if (BaseParameter.ParentID > 0)
            {
                var BOM = await _BOMRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                if (BOM != null && BOM.ID > 0)
                {
                    result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.Active == true).ToListAsync();
                    string fileName = BOM.ID + "-[" + BOM.MaterialCode + "]-[" + BOM.Code + "]-BOM-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                    var streamExport = new MemoryStream();
                    InitializationExcel(result.List, BOM, streamExport);
                    var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                    using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                    {
                        streamExport.CopyTo(stream);
                    }
                    result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
                }
            }
            return result;
        }
        private void InitializationExcel(List<BOMDetail> ListBOMDetail, BOM BOM, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Raw Material");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Vehicle";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Family";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PART NO (PARENT)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PART NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Description";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Actual";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Unit";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ID Code";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Process";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Root";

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


                foreach (BOMDetail item in ListBOMDetail)
                {
                    workSheet.Cells[row, 1].Value = BOM.Description;
                    workSheet.Cells[row, 2].Value = BOM.Note;
                    workSheet.Cells[row, 3].Value = BOM.MaterialCode;
                    workSheet.Cells[row, 4].Value = BOM.Code;
                    workSheet.Cells[row, 5].Value = item.MaterialCode02;
                    workSheet.Cells[row, 6].Value = item.Description;
                    try
                    {
                        workSheet.Cells[row, 7].Value = item.Quantity02;
                    }
                    catch (Exception ex)
                    {
                        workSheet.Cells[row, 7].Value = "0";
                    }
                    try
                    {
                        workSheet.Cells[row, 8].Value = item.QuantityActual;
                    }
                    catch (Exception ex)
                    {
                        workSheet.Cells[row, 8].Value = "0";
                    }
                    workSheet.Cells[row, 9].Value = item.CategoryUnitName02;
                    workSheet.Cells[row, 10].Value = item.Display;
                    workSheet.Cells[row, 11].Value = item.Code;
                    workSheet.Cells[row, 12].Value = item.MaterialCodeRoot;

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
        public virtual async Task<BaseResult<BOMDetail>> SyncSQLAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            StringBuilder ListSQL = new StringBuilder();
            ListSQL.AppendLine(@"UPDATE BOMDetail JOIN BOM ON BOMDetail.ParentID=BOM.ID SET BOMDetail.ParentName=BOM.Code;");
            ListSQL.AppendLine(@"UPDATE BOMDetail JOIN BOM ON BOMDetail.ParentID=BOM.ID SET BOMDetail.MaterialCode01=BOM.MaterialCode;");
            ListSQL.AppendLine(@"UPDATE BOMDetail JOIN BOM ON BOMDetail.ParentID=BOM.ID SET BOMDetail.TechInfoID=BOM.ParentID;");
            ListSQL.AppendLine(@"UPDATE BOMDetail JOIN BOM ON BOMDetail.ParentID=BOM.ID SET BOMDetail.TechInfoID=BOM.ID WHERE BOMDetail.TechInfoID IS NULL;");
            ListSQL.AppendLine(@"UPDATE BOMDetail JOIN BOM ON BOMDetail.TechInfoID=BOM.ID SET BOMDetail.MaterialCodeRoot=BOM.MaterialCode;");
            await HelperMySQL.MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, ListSQL.ToString());
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByCompanyIDToListAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            result.List = new List<BOMDetail>();
            if (BaseParameter.CompanyID > 0)
            {
                await SyncSQLAsync(BaseParameter);
                var ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.CompanyID == BaseParameter.CompanyID && !string.IsNullOrEmpty(o.Code) && !string.IsNullOrEmpty(o.MaterialCode)).ToListAsync();
                if (ListBOM.Count > 0)
                {
                    var ListBOMID = ListBOM.Select(o => o.ID).Distinct().ToList();
                    result.List = await GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && o.PercentSum > 0).ToListAsync();
                    if (result.List.Count > 0)
                    {
                        var ListBOMParentID = result.List.Select(o => o.ParentID).Distinct().ToList();
                        var ListBOMSub = await _BOMRepository.GetByCondition(o => o.Active == true && ListBOMParentID.Contains(o.ParentID ?? 0)).ToListAsync();
                        if (ListBOMSub.Count > 0)
                        {
                            var ListBOMSubID = ListBOMSub.Select(o => o.ID).Distinct().ToList();
                            var ListMaterialID02 = result.List.Select(o => o.MaterialID02).Distinct().ToList();
                            var ListBOMDetail = await GetByCondition(o => ListBOMSubID.Contains(o.ParentID ?? 0) && ListMaterialID02.Contains(o.MaterialID02 ?? 0)).ToListAsync();
                            result.List.AddRange(ListBOMDetail);
                        }
                    }
                }
            }
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                var List = result.List.Where(o => o.MaterialCode02 == BaseParameter.SearchString).ToList();
                if (List.Count == 0)
                {
                    List = result.List.Where(o => o.MaterialCodeRoot == BaseParameter.SearchString).ToList();
                }
                if (List.Count == 0)
                {
                    List = result.List.Where(o => o.ParentName == BaseParameter.SearchString).ToList();
                }
                if (List.Count == 0)
                {
                    List = result.List.Where(o => o.MaterialCode01 == BaseParameter.SearchString).ToList();
                }
                if (List.Count == 0)
                {
                    List = result.List.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.Contains(BaseParameter.SearchString)).ToList();
                }
                result.List = List;
            }
            result.List = result.List.OrderBy(o => o.TechInfoID).ThenBy(o => o.ParentName).ThenBy(o => o.MaterialCode02).ThenBy(o => o.MaterialCode01).ToList();
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByCompanyIDAndSearchStringToListAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            result.List = new List<BOMDetail>();
            if (BaseParameter.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchStringFilter))
                {
                    await SyncSQLAsync(BaseParameter);
                    BaseParameter.SearchStringFilter = BaseParameter.SearchStringFilter.Trim();
                    var ListBOM = new List<BOM>();
                    if (BaseParameter.Active == true)
                    {
                        ListBOM = await _BOMRepository.GetByCondition(o => o.IsFinishGoods == true && o.Active == true && o.CompanyID == BaseParameter.CompanyID && !string.IsNullOrEmpty(o.Code) && !string.IsNullOrEmpty(o.MaterialCode)).ToListAsync();
                    }
                    else
                    {
                        ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && !string.IsNullOrEmpty(o.Code) && !string.IsNullOrEmpty(o.MaterialCode)).ToListAsync();
                    }

                    if (ListBOM.Count > 0)
                    {
                        var ListBOMID = ListBOM.Select(o => o.ID).Distinct().ToList();
                        result.List = await GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.MaterialCode02) && o.MaterialCode02.ToLower().Contains(BaseParameter.SearchStringFilter.ToLower())).ToListAsync();
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.Vehicle) && o.Vehicle.ToLower().Contains(BaseParameter.SearchStringFilter.ToLower())).ToListAsync();
                        }
                    }
                }
            }
            result.List = result.List.OrderBy(o => o.TechInfoID).ThenBy(o => o.ParentName).ThenBy(o => o.MaterialCode02).ThenBy(o => o.MaterialCode01).ToList();
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByParentIDToListAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            result.List = new List<BOMDetail>();
            if (BaseParameter.ParentID > 0)
            {
                await SyncSQLAsync(BaseParameter);
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.PercentSum > 0).ToListAsync();
                if (result.List.Count > 0)
                {
                    var ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID).ToListAsync();
                    if (ListBOM.Count > 0)
                    {
                        var ListBOMID = ListBOM.Select(o => o.ID).Distinct().ToList();
                        var ListMaterialID02 = result.List.Select(o => o.MaterialID02).Distinct().ToList();
                        result.List.AddRange(await GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && ListMaterialID02.Contains(o.MaterialID02)).ToListAsync());
                    }
                }
            }
            result.List = result.List.OrderBy(o => o.TechInfoID).ThenBy(o => o.ParentName).ThenBy(o => o.MaterialCode02).ThenBy(o => o.MaterialCode01).ToList();
            return result;
        }
        public virtual async Task<BaseResult<BOMDetail>> GetCompareByParentIDAndSearchStringToListAsync(BaseParameter<BOMDetail> BaseParameter)
        {
            var result = new BaseResult<BOMDetail>();
            result.List = new List<BOMDetail>();
            if (BaseParameter.ParentID > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    await SyncSQLAsync(BaseParameter);
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = new List<BOMDetail>();
                    string sql = "SELECT * FROM BOMDetail WHERE MaterialCode02 LIKE '%" + BaseParameter.SearchString + "%' AND (ParentID=" + BaseParameter.ParentID + " OR ParentID IN (SELECT ID FROM BOM WHERE ParentID=" + BaseParameter.ParentID + ")) ORDER BY Quantity02 DESC;";
                    DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        result.List.AddRange(SQLHelper.ToList<BOMDetail>(dt));
                    }
                }
            }
            result.List = result.List.OrderBy(o => o.TechInfoID).ThenBy(o => o.ParentName).ThenBy(o => o.MaterialCode02).ThenBy(o => o.MaterialCode01).ToList();
            return result;
        }
    }
}

