namespace Service.Implement
{
    public class ProductionOrderSPSTOrderService : BaseService<ProductionOrderSPSTOrder, IProductionOrderSPSTOrderRepository>
    , IProductionOrderSPSTOrderService
    {
        private readonly IProductionOrderSPSTOrderRepository _ProductionOrderSPSTOrderRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        private readonly IProductionOrderRepository _ProductionOrderRepository;
        private readonly IProductionOrderProductionPlanSemiRepository _ProductionOrderProductionPlanSemiRepository;
        private readonly IProductionOrderOutputScheduleRepository _ProductionOrderOutputScheduleRepository;
        private readonly IProductionOrderProductionPlanRepository _ProductionOrderProductionPlanRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly IBOMTermRepository _BOMTermRepository;
        private readonly ICategoryToleranceRepository _CategoryToleranceRepository;
        private readonly ICategoryParentheseRepository _CategoryParentheseRepository;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IProductionOrderFileService _ProductionOrderFileService;

        public ProductionOrderSPSTOrderService(IProductionOrderSPSTOrderRepository ProductionOrderSPSTOrderRepository

            , IWebHostEnvironment webHostEnvironment
            , IProductionOrderRepository ProductionOrderRepository
            , IProductionOrderProductionPlanSemiRepository ProductionOrderProductionPlanSemiRepository
            , IProductionOrderOutputScheduleRepository ProductionOrderOutputScheduleRepository
            , IProductionOrderProductionPlanRepository ProductionOrderProductionPlanRepository
            , IMaterialRepository MaterialRepository
            , IBOMRepository BomRepository
            , IBOMDetailRepository BOMDetailRepository
            , IBOMTermRepository bOMTermRepository
            , ICategoryToleranceRepository CategoryToleranceRepository
            , ICategoryParentheseRepository CategoryParentheseRepository
            , IMembershipRepository MembershipRepository
            , IProductionOrderFileService ProductionOrderFileService

            ) : base(ProductionOrderSPSTOrderRepository)
        {
            _ProductionOrderSPSTOrderRepository = ProductionOrderSPSTOrderRepository;
            _WebHostEnvironment = webHostEnvironment;
            _ProductionOrderRepository = ProductionOrderRepository;
            _ProductionOrderProductionPlanSemiRepository = ProductionOrderProductionPlanSemiRepository;
            _ProductionOrderOutputScheduleRepository = ProductionOrderOutputScheduleRepository;
            _ProductionOrderProductionPlanRepository = ProductionOrderProductionPlanRepository;
            _MaterialRepository = MaterialRepository;
            _BOMRepository = BomRepository;
            _BOMDetailRepository = BOMDetailRepository;
            _BOMTermRepository = bOMTermRepository;
            _CategoryToleranceRepository = CategoryToleranceRepository;
            _CategoryParentheseRepository = CategoryParentheseRepository;
            _MembershipRepository = MembershipRepository;
            _ProductionOrderFileService = ProductionOrderFileService;
        }
        public override void Initialization(ProductionOrderSPSTOrder model)
        {
            BaseInitialization(model);
            if (model.MaterialID > 0)
            {
                var Material = _MaterialRepository.GetByID(model.MaterialID.Value);
                model.MaterialCode = Material.Code;
                model.MaterialName = Material.Name;
                model.HookRack = model.HookRack ?? Material.CategoryLocationName;
                if (!string.IsNullOrEmpty(model.MaterialCode))
                {
                    model.Machine = model.MaterialCode.Split('.')[model.MaterialCode.Split('.').Length - 1];
                    try
                    {
                        if (model.MaterialCode.Split('.').Length > 1)
                        {
                            model.Machine = model.MaterialCode.Split('.')[model.MaterialCode.Split('.').Length - 2] + "." + model.MaterialCode.Split('.')[model.MaterialCode.Split('.').Length - 1];
                        }
                    }
                    catch (Exception ex)
                    {
                        string msg = ex.Message;
                    }
                }
            }
            if (model.BOMID01 > 0)
            {
                var BOM = _BOMRepository.GetByID(model.BOMID01.Value);
                model.BOMECN01 = BOM.Code;
                model.BOMECNVersion01 = BOM.Version;
                model.BOMDate01 = BOM.Date;
            }
            if (model.BOMID > 0)
            {
                var BOM = _BOMRepository.GetByID(model.BOMID.Value);
                model.BOMECN = BOM.Code;
                model.BOMECNVersion = BOM.Version;
                model.BOMDate = BOM.Date;
                model.BundleSize = BOM.BundleSize;
            }
            model.WorkOrder = GlobalHelper.ProductionOrderWorkOrder(model.ParentID.Value, model.MaterialCode01, model.BOMECN01, model.BOMECNVersion01, "01", model.Date);
            var ProductionOrderOutputSchedule = _ProductionOrderOutputScheduleRepository.GetByCondition(o => o.ParentID == model.ParentID && o.Code == model.WorkOrder).FirstOrDefault();
            if (ProductionOrderOutputSchedule != null && ProductionOrderOutputSchedule.ID > 0)
            {
                model.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            }
        }
        public virtual void InitializationSaveList(ProductionOrderSPSTOrder model, List<Material> ListMaterial, List<BOM> ListBOM)
        {
            BaseInitialization(model);

            if (model.MaterialID > 0)
            {
                var Material = ListMaterial.Where(o => o.ID == model.MaterialID.Value).FirstOrDefault();
                if (Material != null && Material.ID > 0)
                {
                    model.MaterialCode = Material.Code;
                    model.MaterialName = Material.Name;
                    model.HookRack = model.HookRack ?? Material.CategoryLocationName;
                    if (!string.IsNullOrEmpty(model.MaterialCode))
                    {
                        model.Machine = model.MaterialCode.Split('.')[model.MaterialCode.Split('.').Length - 1];
                        try
                        {
                            if (model.MaterialCode.Split('.').Length > 1)
                            {
                                model.Machine = model.MaterialCode.Split('.')[model.MaterialCode.Split('.').Length - 2] + "." + model.MaterialCode.Split('.')[model.MaterialCode.Split('.').Length - 1];
                            }
                        }
                        catch (Exception ex)
                        {
                            string msg = ex.Message;
                        }
                    }
                }
            }
            if (model.BOMID01 > 0)
            {
                var BOM = ListBOM.Where(o => o.ID == model.BOMID01.Value).FirstOrDefault();
                if (BOM != null && BOM.ID > 0)
                {
                    model.BOMECN01 = BOM.Code;
                    model.BOMECNVersion01 = BOM.Version;
                    model.BOMDate01 = BOM.Date;
                }
            }
            if (model.BOMID > 0)
            {
                var BOM = ListBOM.Where(o => o.ID == model.BOMID.Value).FirstOrDefault();
                if (BOM != null && BOM.ID > 0)
                {
                    model.BOMECN = BOM.Code;
                    model.BOMECNVersion = BOM.Version;
                    model.BOMDate = BOM.Date;
                    model.BundleSize = BOM.BundleSize;
                }
            }
            model.WorkOrder = GlobalHelper.ProductionOrderWorkOrder(model.ParentID.Value, model.MaterialCode01, model.BOMECN01, model.BOMECNVersion01, "01", model.Date);
            var ProductionOrderOutputSchedule = _ProductionOrderOutputScheduleRepository.GetByCondition(o => o.ParentID == model.ParentID && o.Code == model.WorkOrder).FirstOrDefault();
            if (ProductionOrderOutputSchedule != null && ProductionOrderOutputSchedule.ID > 0)
            {
                model.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            }
        }
        public virtual void InitializationSaveList20261215(ProductionOrderSPSTOrder model, List<Material> ListMaterial, List<BOM> ListBOM)
        {
            BaseInitialization(model);

            if (model.MaterialID > 0)
            {
                var Material = ListMaterial.Where(o => o.ID == model.MaterialID.Value).FirstOrDefault();
                if (Material != null && Material.ID > 0)
                {
                    model.MaterialCode = Material.Code;
                    model.MaterialName = Material.Name;
                    model.HookRack = model.HookRack ?? Material.CategoryLocationName;
                }
            }
            model.Machine = model.MaterialCode01;
            if (model.BOMID01 > 0)
            {
                var BOM = ListBOM.Where(o => o.ID == model.BOMID01.Value).FirstOrDefault();
                if (BOM != null && BOM.ID > 0)
                {
                    model.BOMECN01 = BOM.Code;
                    model.BOMECNVersion01 = BOM.Version;
                    model.BOMDate01 = BOM.Date;
                }
            }
            if (model.BOMID > 0)
            {
                var BOM = ListBOM.Where(o => o.ID == model.BOMID.Value).FirstOrDefault();
                if (BOM != null && BOM.ID > 0)
                {
                    model.BOMECN = BOM.Code;
                    model.BOMECNVersion = BOM.Version;
                    model.BOMDate = BOM.Date;
                    model.BundleSize = BOM.BundleSize;
                }
            }
            model.WorkOrder = GlobalHelper.ProductionOrderWorkOrder(model.ParentID.Value, model.MaterialCode01, model.BOMECN01, model.BOMECNVersion01, "01", model.Date);
            var ProductionOrderOutputSchedule = _ProductionOrderOutputScheduleRepository.GetByCondition(o => o.ParentID == model.ParentID && o.Code == model.WorkOrder).FirstOrDefault();
            if (ProductionOrderOutputSchedule != null && ProductionOrderOutputSchedule.ID > 0)
            {
                model.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            }
        }
        public override async Task<BaseResult<ProductionOrderSPSTOrder>> SaveAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.MaterialID01 == BaseParameter.BaseModel.MaterialID01 && o.MaterialID == BaseParameter.BaseModel.MaterialID && o.Date != null && BaseParameter.BaseModel.Date != null && o.Date.Value.Date == BaseParameter.BaseModel.Date.Value.Date).FirstOrDefaultAsync();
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
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> GetByParentID_DateToListAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            if (BaseParameter.ParentID > 0 && BaseParameter.Date != null)
            {
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.Date != null && BaseParameter.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).OrderBy(o => o.MaterialCode01).ThenBy(o => o.MaterialCode).ToListAsync();
            }
            return result;
        }

        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> SyncByParentID_DateToListAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            if (BaseParameter.ParentID > 0 && BaseParameter.Date != null)
            {
                var ProductionOrder = await _ProductionOrderRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                if (ProductionOrder.ID > 0)
                {
                    long? CompanyID = 16;
                    var ListProductionOrderSPSTOrder = GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.Date != null && BaseParameter.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToList();
                    if (ListProductionOrderSPSTOrder.Count > 0)
                    {
                        await _ProductionOrderSPSTOrderRepository.RemoveRangeAsync(ListProductionOrderSPSTOrder);
                    }
                    var ListProductionOrderSPSTOrderAdd = new List<ProductionOrderSPSTOrder>();
                    var ListProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID).OrderBy(o => o.MaterialCode).ToListAsync();

                    List<Material> ListMaterial = await _MaterialRepository.GetByCondition(o => o.Active == true && o.CompanyID == CompanyID).ToListAsync();
                    List<BOM> ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == CompanyID).ToListAsync();

                    foreach (var ProductionOrderProductionPlan in ListProductionOrderProductionPlan)
                    {
                        var Index = 1;
                        foreach (PropertyInfo proDate in ProductionOrderProductionPlan.GetType().GetProperties())
                        {
                            var IndexName = Index.ToString();
                            if (Index < 10)
                            {
                                IndexName = "0" + IndexName;
                            }
                            var DateName = "Date" + IndexName;
                            var QuantityGAPName = "QuantityGAP" + IndexName;
                            if (proDate.Name == DateName)
                            {
                                if (proDate.GetValue(ProductionOrderProductionPlan) != null)
                                {
                                    var DateValue = (DateTime?)proDate.GetValue(ProductionOrderProductionPlan);
                                    if (DateValue != null && DateValue.Value.Date == BaseParameter.Date.Value.Date)
                                    {
                                        foreach (PropertyInfo proQuantityGAP in ProductionOrderProductionPlan.GetType().GetProperties())
                                        {
                                            if (proQuantityGAP.Name == QuantityGAPName)
                                            {
                                                if (proQuantityGAP.GetValue(ProductionOrderProductionPlan) != null)
                                                {
                                                    var QuantityGAP = (int?)proQuantityGAP.GetValue(ProductionOrderProductionPlan);
                                                    if (QuantityGAP > 0)
                                                    {
                                                        var ListBOMSub = ListBOM.Where(o => o.ParentID == ProductionOrderProductionPlan.BOMID && o.IsSPST == true).ToList();
                                                        foreach (var BOM in ListBOMSub)
                                                        {
                                                            var ProductionOrderSPSTOrder = new ProductionOrderSPSTOrder();
                                                            ProductionOrderSPSTOrder.Project = ProductionOrder.SupplierName;
                                                            ProductionOrderSPSTOrder.SortOrder = 10;
                                                            ProductionOrderSPSTOrder.ParentID = BaseParameter.ParentID;
                                                            ProductionOrderSPSTOrder.Code = ProductionOrderProductionPlan.Code;
                                                            ProductionOrderSPSTOrder.CompanyID = ProductionOrderProductionPlan.CompanyID;
                                                            ProductionOrderSPSTOrder.CompanyName = ProductionOrderProductionPlan.CompanyName;
                                                            ProductionOrderSPSTOrder.ProductionOrderProductionPlanSemiID = ProductionOrderProductionPlan.ID;


                                                            ProductionOrderSPSTOrder.BOMID01 = ProductionOrderProductionPlan.BOMID;
                                                            ProductionOrderSPSTOrder.MaterialID01 = ProductionOrderProductionPlan.MaterialID;
                                                            ProductionOrderSPSTOrder.MaterialCode01 = ProductionOrderProductionPlan.MaterialCode;
                                                            ProductionOrderSPSTOrder.MaterialName01 = ProductionOrderProductionPlan.MaterialName;

                                                            ProductionOrderSPSTOrder.BOMID = BOM.ID;
                                                            ProductionOrderSPSTOrder.MaterialID = BOM.MaterialID;
                                                            ProductionOrderSPSTOrder.MaterialCode = BOM.MaterialCode;
                                                            ProductionOrderSPSTOrder.MaterialName = BOM.MaterialName;
                                                            ProductionOrderSPSTOrder.Date = BaseParameter.Date;
                                                            ProductionOrderSPSTOrder.QuantityTotal = QuantityGAP;
                                                            InitializationSaveList(ProductionOrderSPSTOrder, ListMaterial, ListBOM);
                                                            ListProductionOrderSPSTOrderAdd.Add(ProductionOrderSPSTOrder);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                Index = Index + 1;
                            }
                        }
                    }
                    ListProductionOrderSPSTOrderAdd = ListProductionOrderSPSTOrderAdd.OrderBy(o => o.MaterialCode).ToList();
                    await _ProductionOrderSPSTOrderRepository.AddRangeAsync(ListProductionOrderSPSTOrderAdd);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> SyncByParentID_Date20261205ToListAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            if (BaseParameter.ParentID > 0 && BaseParameter.Date != null)
            {
                var ProductionOrder = await _ProductionOrderRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                if (ProductionOrder.ID > 0)
                {
                    long? CompanyID = 16;
                    var ListProductionOrderSPSTOrder = GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.Date != null && BaseParameter.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToList();
                    if (ListProductionOrderSPSTOrder.Count > 0)
                    {
                        await _ProductionOrderSPSTOrderRepository.RemoveRangeAsync(ListProductionOrderSPSTOrder);
                    }
                    var ListProductionOrderSPSTOrderAdd = new List<ProductionOrderSPSTOrder>();
                    var ListProductionOrderProductionPlanSemi = await _ProductionOrderProductionPlanSemiRepository.GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID && o.MaterialID01 > 0 && o.MaterialID > 0 && o.IsSPST == true).OrderBy(o => o.MaterialCode).ToListAsync();
                    if (ListProductionOrderProductionPlanSemi.Count > 0)
                    {
                        CompanyID = ListProductionOrderProductionPlanSemi[0].CompanyID;
                    }
                    List<Material> ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == CompanyID).ToListAsync();
                    List<BOM> ListBOM = await _BOMRepository.GetByCondition(o => o.CompanyID == CompanyID).ToListAsync();

                    foreach (var ProductionOrderProductionPlanSemi in ListProductionOrderProductionPlanSemi)
                    {
                        var Index = 1;
                        foreach (PropertyInfo proDate in ProductionOrderProductionPlanSemi.GetType().GetProperties())
                        {
                            var IndexName = Index.ToString();
                            if (Index < 10)
                            {
                                IndexName = "0" + IndexName;
                            }
                            var DateName = "Date" + IndexName;
                            var QuantityGAPName = "QuantityGAP" + IndexName;
                            if (proDate.Name == DateName)
                            {
                                if (proDate.GetValue(ProductionOrderProductionPlanSemi) != null)
                                {
                                    var DateValue = (DateTime?)proDate.GetValue(ProductionOrderProductionPlanSemi);
                                    if (DateValue != null && DateValue.Value.Date == BaseParameter.Date.Value.Date)
                                    {
                                        foreach (PropertyInfo proQuantityGAP in ProductionOrderProductionPlanSemi.GetType().GetProperties())
                                        {
                                            if (proQuantityGAP.Name == QuantityGAPName)
                                            {
                                                if (proQuantityGAP.GetValue(ProductionOrderProductionPlanSemi) != null)
                                                {
                                                    var QuantityGAP = (int?)proQuantityGAP.GetValue(ProductionOrderProductionPlanSemi);
                                                    if (QuantityGAP > 0)
                                                    {
                                                        var ProductionOrderSPSTOrder = new ProductionOrderSPSTOrder();
                                                        ProductionOrderSPSTOrder.Project = ProductionOrder.SupplierName;
                                                        ProductionOrderSPSTOrder.SortOrder = 10;
                                                        ProductionOrderSPSTOrder.ParentID = BaseParameter.ParentID;
                                                        ProductionOrderSPSTOrder.Code = ProductionOrderProductionPlanSemi.Code;
                                                        ProductionOrderSPSTOrder.CompanyID = ProductionOrderProductionPlanSemi.CompanyID;
                                                        ProductionOrderSPSTOrder.CompanyName = ProductionOrderProductionPlanSemi.CompanyName;
                                                        ProductionOrderSPSTOrder.ProductionOrderProductionPlanSemiID = ProductionOrderProductionPlanSemi.ID;
                                                        ProductionOrderSPSTOrder.BOMID01 = ProductionOrderProductionPlanSemi.BOMID01;
                                                        ProductionOrderSPSTOrder.BOMID = ProductionOrderProductionPlanSemi.BOMID;
                                                        ProductionOrderSPSTOrder.MaterialID01 = ProductionOrderProductionPlanSemi.MaterialID01;
                                                        ProductionOrderSPSTOrder.MaterialCode01 = ProductionOrderProductionPlanSemi.MaterialCode01;
                                                        ProductionOrderSPSTOrder.MaterialName01 = ProductionOrderProductionPlanSemi.MaterialName01;
                                                        ProductionOrderSPSTOrder.MaterialID = ProductionOrderProductionPlanSemi.MaterialID;
                                                        ProductionOrderSPSTOrder.MaterialCode = ProductionOrderProductionPlanSemi.MaterialCode;
                                                        ProductionOrderSPSTOrder.MaterialName = ProductionOrderProductionPlanSemi.MaterialName;
                                                        ProductionOrderSPSTOrder.Date = BaseParameter.Date;
                                                        ProductionOrderSPSTOrder.QuantityTotal = QuantityGAP;
                                                        InitializationSaveList(ProductionOrderSPSTOrder, ListMaterial, ListBOM);
                                                        ListProductionOrderSPSTOrderAdd.Add(ProductionOrderSPSTOrder);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                Index = Index + 1;
                            }
                        }
                    }
                    ListProductionOrderSPSTOrderAdd = ListProductionOrderSPSTOrderAdd.OrderBy(o => o.MaterialCode).ToList();
                    await _ProductionOrderSPSTOrderRepository.AddRangeAsync(ListProductionOrderSPSTOrderAdd);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> PreviewByParentID_DateToListAsync20261215(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            var ListID = BaseParameter?.ListID ?? new List<long>();
            if (BaseParameter != null && BaseParameter.ParentID > 0 && BaseParameter.Date != null && ListID.Count > 0)
            {
                var ProductionOrder = await _ProductionOrderRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                if (ProductionOrder.ID > 0)
                {
                    var ListProductionOrderSPSTOrderAdd = new List<ProductionOrderSPSTOrder>();
                    var ListDateSPST = new List<DateTime>();
                    var ListProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID && ListID.Contains(o.ID)).OrderBy(o => o.MaterialCode).ToListAsync();
                    var ListPlanBOMID = ListProductionOrderProductionPlan
                        .Select(o => o.BOMID).Where(o => o > 0).Distinct().ToList();
                    if (ListPlanBOMID.Count > 0 && ProductionOrder.CompanyID > 0)
                    {
                        var CompanyID = ProductionOrder.CompanyID;
                        var ListPlanBOM = await _BOMRepository.GetByCondition(o => o.CompanyID == CompanyID
                            && ListPlanBOMID.Contains(o.ID)).ToListAsync();
                        var ListBOMID = ListPlanBOM.Select(o => (long?)o.ID).ToList();
                        var ListSPSTBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == CompanyID
                            && o.IsSPST == true && ListBOMID.Contains(o.ParentID)).ToListAsync();
                        var ListBOM = ListPlanBOM.Concat(ListSPSTBOM).DistinctBy(o => o.ID).ToList();
                        var ListMaterialID = ListProductionOrderProductionPlan.Where(o => o.MaterialID.HasValue).Select(o => o.MaterialID.Value)
                            .Concat(ListBOM.Where(o => o.MaterialID.HasValue).Select(o => o.MaterialID.Value)).Distinct().ToList();
                        var ListMaterial = await _MaterialRepository.GetByCondition(o => o.Active == true && o.CompanyID == CompanyID && ListMaterialID.Contains(o.ID)).ToListAsync();
                        foreach (var ProductionOrderProductionPlan in ListProductionOrderProductionPlan)
                        {
                            var PlanBOM = ListPlanBOM.FirstOrDefault(o => o.ID == ProductionOrderProductionPlan.BOMID);
                            if (PlanBOM == null)
                            {
                                continue;
                            }
                            var ListBOMSub = ListSPSTBOM.Where(o => o.ParentID == PlanBOM.ID).ToList();
                            Console.WriteLine($"[SPSTPreviewTrace] POID={ProductionOrder.ID}, PlanID={ProductionOrderProductionPlan.ID}, Date={BaseParameter.Date:yyyy-MM-dd}, BOMID01={PlanBOM.ID}, Version={PlanBOM.Version}, SPSTBOMIDs={string.Join(",", ListBOMSub.Select(o => o.ID))}");
                            if (ListBOMSub.Count > 0)
                            {
                                for (var DateIndex = 1; DateIndex <= 105; DateIndex++)
                                {
                                    var DateIndexName = DateIndex < 10 ? "0" + DateIndex : DateIndex.ToString();
                                    var DateValue = (DateTime?)ProductionOrderProductionPlan.GetType().GetProperty("Date" + DateIndexName)?.GetValue(ProductionOrderProductionPlan);
                                    var QuantityGAP = (int?)ProductionOrderProductionPlan.GetType().GetProperty("QuantityGAP" + DateIndexName)?.GetValue(ProductionOrderProductionPlan);
                                    if (DateValue != null && QuantityGAP > 0 && !ListDateSPST.Any(o => o.Date == DateValue.Value.Date))
                                    {
                                        ListDateSPST.Add(DateValue.Value.Date);
                                    }
                                }
                            }
                            var Index = 1;
                            foreach (PropertyInfo proDate in ProductionOrderProductionPlan.GetType().GetProperties())
                            {
                                var IndexName = Index.ToString();
                                if (Index < 10)
                                {
                                    IndexName = "0" + IndexName;
                                }
                                var DateName = "Date" + IndexName;
                                var QuantityGAPName = "QuantityGAP" + IndexName;
                                if (proDate.Name == DateName)
                                {
                                    if (proDate.GetValue(ProductionOrderProductionPlan) != null)
                                    {
                                        var DateValue = (DateTime?)proDate.GetValue(ProductionOrderProductionPlan);
                                        if (DateValue != null && DateValue.Value.Date == BaseParameter.Date.Value.Date)
                                        {
                                            foreach (PropertyInfo proQuantityGAP in ProductionOrderProductionPlan.GetType().GetProperties())
                                            {
                                                if (proQuantityGAP.Name == QuantityGAPName)
                                                {
                                                    if (proQuantityGAP.GetValue(ProductionOrderProductionPlan) != null)
                                                    {
                                                        var QuantityGAP = (int?)proQuantityGAP.GetValue(ProductionOrderProductionPlan);
                                                        if (QuantityGAP > 0)
                                                        {
                                                            foreach (var BOM in ListBOMSub)
                                                            {
                                                                var ProductionOrderSPSTOrder = new ProductionOrderSPSTOrder();
                                                                ProductionOrderSPSTOrder.Project = ProductionOrder.SupplierName;
                                                                ProductionOrderSPSTOrder.SortOrder = 10;
                                                                ProductionOrderSPSTOrder.ParentID = BaseParameter.ParentID;
                                                                ProductionOrderSPSTOrder.Code = ProductionOrderProductionPlan.Code;
                                                                ProductionOrderSPSTOrder.CompanyID = ProductionOrderProductionPlan.CompanyID;
                                                                ProductionOrderSPSTOrder.CompanyName = ProductionOrderProductionPlan.CompanyName;
                                                                ProductionOrderSPSTOrder.ProductionOrderProductionPlanSemiID = ProductionOrderProductionPlan.ID;
                                                                ProductionOrderSPSTOrder.BOMID01 = PlanBOM.ID;
                                                                ProductionOrderSPSTOrder.MaterialID01 = ProductionOrderProductionPlan.MaterialID;
                                                                ProductionOrderSPSTOrder.MaterialCode01 = ProductionOrderProductionPlan.MaterialCode;
                                                                ProductionOrderSPSTOrder.MaterialName01 = ProductionOrderProductionPlan.MaterialName;
                                                                ProductionOrderSPSTOrder.BOMID = BOM.ID;
                                                                ProductionOrderSPSTOrder.MaterialID = BOM.MaterialID;
                                                                ProductionOrderSPSTOrder.MaterialCode = BOM.MaterialCode;
                                                                ProductionOrderSPSTOrder.MaterialName = BOM.MaterialName;
                                                                ProductionOrderSPSTOrder.Date = BaseParameter.Date;
                                                                ProductionOrderSPSTOrder.QuantityTotal = QuantityGAP;
                                                                InitializationSaveList20261215(ProductionOrderSPSTOrder, ListMaterial, ListBOM);
                                                                ListProductionOrderSPSTOrderAdd.Add(ProductionOrderSPSTOrder);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    Index = Index + 1;
                                }
                            }
                        }
                    }
                    result.List = ListProductionOrderSPSTOrderAdd.OrderBy(o => o.MaterialCode).ToList();
                    result.List01 = ListDateSPST.OrderBy(o => o).Select(o => new ProductionOrderSPSTOrder { Date = o }).ToList();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> SyncMESByParentID_DateToListAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            if (BaseParameter.ParentID > 0 && BaseParameter.Date != null)
            {
                Membership Membership = new Membership();
                string? UserName = "";
                if (BaseParameter.UpdateUserID > 0)
                {
                    Membership = await _MembershipRepository.GetByIDAsync(BaseParameter.UpdateUserID.Value);
                    UserName = Membership.UserName;
                }
                var ProductionOrder = _ProductionOrderRepository.GetByID(BaseParameter.ParentID.Value);
                if (ProductionOrder.ID > 0 && ProductionOrder.CompanyID > 0)
                {
                    result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.Date != null && BaseParameter.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
                    if (result.List.Count > 0)
                    {
                        string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(ProductionOrder.CompanyID.Value);
                        string FACTORY_NM = "Factory 1";
                        switch (ProductionOrder.CompanyID)
                        {
                            case 17:
                                FACTORY_NM = "Factory 2";
                                break;
                        }
                        string sql = @"INSERT INTO `TORDERLIST_SPST` (`OR_NO`, `WORK_WEEK`, `PO_DT`, `LEAD_NO`, `PO_QTY`, `SAFTY_QTY`, `MC`, `BUNDLE_SIZE`, `PERFORMN`, `CONDITION`, `LEAD_COUNT`, `PO_YN`, `DSCN_YN`, `ERROR_YN`, `CREATE_DTM`, `CREATE_USER`, `FCTRY_NM`, `REP`, `TORDER_FG`, `TOEXCEL_QTY`, `POID`, `POCode`, `ProductionOrderOutputScheduleID`, `WorkOrder`) VALUES ";
                        string VALUESSUM = "";
                        foreach (var item in result.List)
                        {
                            if (item.Date == null)
                            {
                                item.Date = GlobalHelper.InitializationDateTime;
                            }
                            string Date = item.Date.Value.ToString("yyyy-MM-dd");
                            int Week = GlobalHelper.GetWeekByDateTime(item.Date.Value);
                            item.MaterialCode = item.MaterialCode ?? "";
                            item.QuantityTotal = item.QuantityTotal ?? 0;
                            item.Quantity = item.Quantity ?? 0;
                            item.Machine = item.Machine ?? "";
                            item.BundleSize = item.BundleSize ?? 0;
                            item.SPST = item.SPST ?? "";
                            item.MaterialCode01 = item.MaterialCode01 ?? "";
                            var outputScheduleIdSql = item.ProductionOrderOutputScheduleID.HasValue &&
                                item.ProductionOrderOutputScheduleID.Value > 0
                                ? item.ProductionOrderOutputScheduleID.Value.ToString()
                                : "NULL";
                            item.WorkOrder = item.WorkOrder ?? "";

                            string VALUES = "('EVENT'," + Week + ",'" + Date + "','" + item.MaterialCode + "'," + item.QuantityTotal + "," + item.Quantity + ",'" + item.Machine + "'," + item.BundleSize + " , '0', 'Stay', '0', 'N', 'N', 'N', NOW(),'" + UserName + "','" + FACTORY_NM + "','" + item.SPST + "','" + item.MaterialCode01 + "'," + item.QuantityTotal + ", " + ProductionOrder.ID + ",'" + ProductionOrder.Code + "', " + outputScheduleIdSql + ",'" + item.WorkOrder + "')";
                            if (VALUESSUM == "")
                            {
                                VALUESSUM = VALUES;
                            }
                            else
                            {
                                VALUESSUM = VALUESSUM + ", " + VALUES;
                            }
                        }
                        sql = sql + VALUESSUM;
                        string sqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> ExportToExcelAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            if (BaseParameter.ParentID > 0 && BaseParameter.Date != null)
            {
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.Date != null && BaseParameter.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).OrderBy(o => o.MaterialCode01).ThenBy(o => o.MaterialCode).ToListAsync();
                if (result.List.Count > 0)
                {
                    var ProductionOrderSPSTOrder = result.List[0];
                    string fileName = ProductionOrderSPSTOrder.Code + "-SPSTOrder-" + BaseParameter.Date.Value.Date.ToString("yyyyMMdd") + ".xlsx";
                    var streamExport = new MemoryStream();
                    InitializationExcel(result.List, streamExport);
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
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> ExportPreviewToExcelAsync(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            result.List = BaseParameter?.List ?? new List<ProductionOrderSPSTOrder>();
            if (result.List.Count > 0)
            {
                var ProductionOrderSPSTOrder = result.List[0];
                var Code = string.IsNullOrEmpty(ProductionOrderSPSTOrder.Code) ? (BaseParameter.ParentID ?? ProductionOrderSPSTOrder.ParentID ?? 0).ToString() : ProductionOrderSPSTOrder.Code;
                var ParentID = BaseParameter.ParentID ?? ProductionOrderSPSTOrder.ParentID ?? 0;
                string fileName = ParentID + "-" + Code + "-SPSTOrder-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
                var streamExport = new MemoryStream();
                InitializationExcel(result.List, streamExport);
                Directory.CreateDirectory(Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download));
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    await streamExport.CopyToAsync(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
            }
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> SyncPreviewToMESC06Async(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            result.List = BaseParameter?.List ?? new List<ProductionOrderSPSTOrder>();
            if (BaseParameter == null || !BaseParameter.ParentID.HasValue || BaseParameter.ParentID.Value <= 0 || result.List.Count == 0)
            {
                result.StatusCode = 400;
                result.Message = "Không có dữ liệu preview hoặc ParentID không hợp lệ.";
                return result;
            }
            if (!BaseParameter.UpdateUserID.HasValue || BaseParameter.UpdateUserID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Không xác định được người dùng đồng bộ.";
                return result;
            }
            var Membership = await _MembershipRepository.GetByIDAsync(BaseParameter.UpdateUserID.Value);
            if (Membership == null || string.IsNullOrWhiteSpace(Membership.UserName))
            {
                result.StatusCode = 400;
                result.Message = "Không tìm thấy Membership của người dùng đồng bộ.";
                return result;
            }
            var ProductionOrder = await _ProductionOrderRepository.GetByIDAsync(BaseParameter.ParentID.Value);
            if (ProductionOrder.ID <= 0 || ProductionOrder.CompanyID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Không tìm thấy Production Order hoặc CompanyID không hợp lệ.";
                return result;
            }

            var InvalidRows = new List<int>();
            for (var Index = 0; Index < result.List.Count; Index++)
            {
                var Item = result.List[Index];
                if (string.IsNullOrWhiteSpace(Item.MaterialCode) || Item.MaterialCode.Trim().Length <= 5 || !Item.QuantityTotal.HasValue || Item.QuantityTotal.Value <= 0)
                {
                    InvalidRows.Add(Index + 1);
                }
            }
            if (InvalidRows.Count > 0)
            {
                result.StatusCode = 400;
                result.Message = "Có dòng preview không hợp lệ theo quy tắc C06 (SP/ST trống hoặc dài không quá 5 ký tự, hoặc Total Quantity không lớn hơn 0). Dòng: " + string.Join(", ", InvalidRows);
                return result;
            }

            var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(ProductionOrder.CompanyID.Value);
            var FactoryName = ProductionOrder.CompanyID == 17 ? "Factory 2" : "Factory 1";
            var UserName = Membership.UserName.Replace("'", "''");
            var SqlValues = new List<string>();
            foreach (var Item in result.List)
            {
                var DateValue = Item.Date ?? BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
                var WorkWeek = GlobalHelper.GetWeekByDateTime(DateValue);
                var ProductionDate = DateValue.ToString("yyyy-MM-dd");
                var LeadNo = Item.MaterialCode!.Trim().Replace("'", "''");
                var WorkOrder = (Item.WorkOrder ?? string.Empty).Replace("'", "''");
                var POCode = (Item.Code ?? string.Empty).Replace("'", "''");
                var ECN = (Item.BOMECN01 ?? string.Empty).Replace("'", "''");
                var FinishGood = (Item.MaterialCode01 ?? string.Empty).Replace("'", "''");
                var Machine = (Item.Machine ?? string.Empty).Replace("'", "''");
                var REP = (Item.SPST ?? string.Empty).Replace("'", "''");
                var BOMVersion = (Item.BOMECNVersion01 ?? string.Empty).Replace("'", "''");
                var BOMID = Item.BOMID01.HasValue ? Item.BOMID01.Value.ToString() : "NULL";
                var outputScheduleIdSql = Item.ProductionOrderOutputScheduleID.HasValue &&
                    Item.ProductionOrderOutputScheduleID.Value > 0
                    ? Item.ProductionOrderOutputScheduleID.Value.ToString()
                    : "NULL";
                var QuantityTotal = Item.QuantityTotal.Value;
                var SafetyQuantity = Item.Quantity ?? 0;
                var BundleSize = Item.BundleSize ?? 0;
                SqlValues.Add("('EVENT'," + WorkWeek + ", '" + ProductionDate + "', '" + LeadNo + "', '" + QuantityTotal + "', '" + SafetyQuantity + "', '" + Machine + "', '" + BundleSize + "', '0', 'Stay', '0', 'N', 'N', 'N', NOW(), '" + UserName + "', '" + FactoryName + "', '" + REP + "', '" + FinishGood + "', '" + QuantityTotal + "', '" + WorkOrder + "', '" + POCode + "', '" + ECN + "', " + ProductionOrder.ID + ", " + BOMID + ", '" + BOMVersion + "', " + outputScheduleIdSql + ")");
            }

            var Sql = "INSERT INTO `TORDERLIST_SPST` (`OR_NO`, `WORK_WEEK`, `PO_DT`, `LEAD_NO`, `PO_QTY`, `SAFTY_QTY`, `MC`, `BUNDLE_SIZE`, `PERFORMN`, `CONDITION`, `LEAD_COUNT`, `PO_YN`, `DSCN_YN`, `ERROR_YN`, `CREATE_DTM`, `CREATE_USER`, `FCTRY_NM`, `REP`, `TORDER_FG`, `TOEXCEL_QTY`, `WorkOrder`, `POCode`, `BOMECN`, `POID`, `BOMID`, `BOMVerrion`, `ProductionOrderOutputScheduleID`) VALUES " + string.Join(", ", SqlValues);
            var SqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, Sql);
            if (!int.TryParse(SqlResult, out var SavedRowCount))
            {
                result.StatusCode = 500;
                result.Message = SqlResult;
            }
            else if (SavedRowCount != result.List.Count)
            {
                result.StatusCode = 500;
                result.Message = "Số dòng MES C06 ghi được (" + SavedRowCount + ") không khớp với số dòng preview (" + result.List.Count + ").";
            }
            else
            {
                result.Message = "Đã đồng bộ " + SavedRowCount + " dòng sang MES C06.";
            }
            await UpdateC06SyncFileNoteAsync(BaseParameter.GeneralID, result.StatusCode ?? 500);
            return result;
        }
        private async Task UpdateC06SyncFileNoteAsync(long? ProductionOrderFileID, int StatusCode)
        {
            if (!ProductionOrderFileID.HasValue || ProductionOrderFileID.Value <= 0)
            {
                return;
            }

            var ProductionOrderFileResult = await _ProductionOrderFileService.GetByIDAsync(new BaseParameter<ProductionOrderFile>
            {
                ID = ProductionOrderFileID.Value
            });
            var ProductionOrderFile = ProductionOrderFileResult.BaseModel;
            if (ProductionOrderFile == null)
            {
                return;
            }

            ProductionOrderFile.Note = StatusCode == 200 ? "Sync C06 Success" : "Sync C06 Fail";
            await _ProductionOrderFileService.UpdateAsync(new BaseParameter<ProductionOrderFile>
            {
                BaseModel = ProductionOrderFile
            });
        }
        public virtual async Task<BaseResult<ProductionOrderSPSTOrder>> ExportPreviewToExcelAndSaveFileForC06Async(BaseParameter<ProductionOrderSPSTOrder> BaseParameter)
        {
            BaseParameter ??= new BaseParameter<ProductionOrderSPSTOrder>();
            var result = new BaseResult<ProductionOrderSPSTOrder>();
            result.List = BaseParameter.List ?? new List<ProductionOrderSPSTOrder>();
            if (!BaseParameter.ParentID.HasValue || BaseParameter.ParentID.Value <= 0 || result.List.Count == 0)
            {
                result.StatusCode = 400;
                result.Message = "Không có dữ liệu preview hoặc ParentID không hợp lệ.";
                return result;
            }

            var ProductionOrder = await _ProductionOrderRepository.GetByIDAsync(BaseParameter.ParentID.Value);
            if (ProductionOrder.ID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Không tìm thấy Production Order.";
                return result;
            }

            var FirstItem = result.List[0];
            var DateValue = FirstItem.Date ?? BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
            var Code = string.IsNullOrWhiteSpace(FirstItem.Code) ? ProductionOrder.Code ?? string.Empty : FirstItem.Code;
            var SafeCode = string.Concat(Code.Where(character => !Path.GetInvalidFileNameChars().Contains(character)));
            var FileName = BaseParameter.ParentID.Value + "-" + SafeCode + "-SyncC06-" + DateValue.Date.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            var SafeFileName = string.Concat(FileName.Where(character => !Path.GetInvalidFileNameChars().Contains(character)));
            var FolderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, "ProductionOrderInfo");
            Directory.CreateDirectory(FolderPath);

            var StreamExport = new MemoryStream();
            InitializationExcel(result.List, StreamExport);
            var PhysicalPath = Path.Combine(FolderPath, SafeFileName);
            using (var Stream = new FileStream(PhysicalPath, FileMode.Create))
            {
                await StreamExport.CopyToAsync(Stream);
            }

            var ProductionOrderFile = new ProductionOrderFile
            {
                ParentID = ProductionOrder.ID,
                Code = ProductionOrder.Code,
                UpdateUserID = BaseParameter.UpdateUserID,
                Name = SafeFileName,
                Display = ".xlsx",
                FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/ProductionOrderInfo/" + SafeFileName,
                Description = PhysicalPath,
                IsSyncC06 = true
            };
            try
            {
                var SaveFileResult = await _ProductionOrderFileService.SaveAsync(new BaseParameter<ProductionOrderFile>
                {
                    BaseModel = ProductionOrderFile
                });
                if (SaveFileResult.BaseModel == null || SaveFileResult.BaseModel.ID <= 0)
                {
                    System.IO.File.Delete(PhysicalPath);
                    result.StatusCode = 500;
                    result.Message = "Không lưu được lịch sử ProductionOrderFile.";
                    return result;
                }

                result.BaseModel = new ProductionOrderSPSTOrder { ID = SaveFileResult.BaseModel.ID };
                result.Message = ProductionOrderFile.FileName;
                return result;
            }
            catch
            {
                if (System.IO.File.Exists(PhysicalPath))
                {
                    System.IO.File.Delete(PhysicalPath);
                }
                throw;
            }
        }
        private void InitializationExcel(List<ProductionOrderSPSTOrder> list, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Sheet1");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Work Order";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PO Code";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ASSY NO (Finish Goods)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "SP/ST";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Total Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Machine";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Bundle Size";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Date";
                column = column + 1;
                workSheet.Cells[row, column].Value = "REP";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 16;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }



                row = row + 1;
                foreach (ProductionOrderSPSTOrder item in list)
                {
                    workSheet.Cells[row, 1].Value = item.WorkOrder;
                    workSheet.Cells[row, 2].Value = item.Code;
                    workSheet.Cells[row, 3].Value = item.BOMECN01;
                    workSheet.Cells[row, 4].Value = item.MaterialCode01;
                    workSheet.Cells[row, 5].Value = item.MaterialCode;
                    workSheet.Cells[row, 6].Value = item.QuantityTotal;
                    workSheet.Cells[row, 7].Value = item.Quantity;
                    workSheet.Cells[row, 8].Value = item.Machine;
                    workSheet.Cells[row, 9].Value = item.BundleSize;
                    try
                    {
                        workSheet.Cells[row, 10].Value = item.Date.Value.ToString("dd/MM/yyyy");
                    }
                    catch (Exception ex)
                    {
                        string msg = ex.Message;
                        workSheet.Cells[row, 10].Value = item.Date;
                    }
                    workSheet.Cells[row, 11].Value = item.SPST;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 16;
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

