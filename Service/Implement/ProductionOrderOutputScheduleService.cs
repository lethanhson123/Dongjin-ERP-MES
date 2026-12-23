namespace Service.Implement
{
    public class ProductionOrderOutputScheduleService : BaseService<ProductionOrderOutputSchedule, IProductionOrderOutputScheduleRepository>
    , IProductionOrderOutputScheduleService
    {
        private readonly IProductionOrderOutputScheduleRepository _ProductionOrderOutputScheduleRepository;
        private readonly IProductionOrderRepository _ProductionOrderRepository;
        private readonly IProductionOrderProductionPlanRepository _ProductionOrderProductionPlanRepository;
        private readonly IProductionOrderBOMRepository _ProductionOrderBOMRepository;
        private readonly IProductionOrderBOMDetailRepository _ProductionOrderBOMDetailRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly IWarehouseRequestService _WarehouseRequestService;
        private readonly IWarehouseRequestRepository _WarehouseRequestRepository;
        private readonly IWarehouseRequestDetailService _WarehouseRequestDetailService;
        private readonly IWarehouseRequestDetailRepository _WarehouseRequestDetailRepository;
        private readonly IProductionOrderProductionPlanMaterialRepository _ProductionOrderProductionPlanMaterialRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IMaterialConvertRepository _MaterialConvertRepository;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly IWarehouseOutputRepository _WarehouseOutputRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly ItspartRepository _tspartRepository;
        private readonly ItdpdmtimRepository _tdpdmtimRepository;
        private readonly ItrackmtimRepository _trackmtimRepository;
        public ProductionOrderOutputScheduleService(IProductionOrderOutputScheduleRepository ProductionOrderOutputScheduleRepository

            , IProductionOrderRepository productionOrderRepository
            , IProductionOrderProductionPlanRepository ProductionOrderProductionPlanRepository
            , IProductionOrderBOMRepository ProductionOrderBOMRepository
            , IProductionOrderBOMDetailRepository ProductionOrderBOMDetailRepository
            , ICategoryDepartmentRepository categoryDepartmentRepository
            , IWarehouseRequestService warehouseRequestService
            , IWarehouseRequestRepository WarehouseRequestRepository
            , IWarehouseRequestDetailService warehouseRequestDetailService
            , IWarehouseRequestDetailRepository WarehouseRequestDetailRepository
            , IProductionOrderProductionPlanMaterialRepository ProductionOrderProductionPlanMaterialRepository
            , IMaterialRepository MaterialRepository
            , IMaterialConvertRepository MaterialConvertRepository
            , IBOMRepository BOMRepository
            , IBOMDetailRepository BOMDetailRepository
            , IWarehouseOutputRepository WarehouseOutputRepository
            , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository
            , ItspartRepository tspartRepository
            , ItdpdmtimRepository tdpdmtimRepository
            , ItrackmtimRepository trackmtimRepository


            ) : base(ProductionOrderOutputScheduleRepository)
        {
            _ProductionOrderOutputScheduleRepository = ProductionOrderOutputScheduleRepository;
            _ProductionOrderRepository = productionOrderRepository;
            _ProductionOrderProductionPlanRepository = ProductionOrderProductionPlanRepository;
            _ProductionOrderBOMRepository = ProductionOrderBOMRepository;
            _ProductionOrderBOMDetailRepository = ProductionOrderBOMDetailRepository;
            _CategoryDepartmentRepository = categoryDepartmentRepository;
            _WarehouseRequestService = warehouseRequestService;
            _WarehouseRequestRepository = WarehouseRequestRepository;
            _WarehouseRequestDetailService = warehouseRequestDetailService;
            _WarehouseRequestDetailRepository = WarehouseRequestDetailRepository;
            _ProductionOrderProductionPlanMaterialRepository = ProductionOrderProductionPlanMaterialRepository;
            _MaterialRepository = MaterialRepository;
            _MaterialConvertRepository = MaterialConvertRepository;
            _BOMRepository = BOMRepository;
            _BOMDetailRepository = BOMDetailRepository;
            _WarehouseOutputRepository = WarehouseOutputRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
            _tspartRepository = tspartRepository;
            _tdpdmtimRepository = tdpdmtimRepository;
            _trackmtimRepository = trackmtimRepository;
        }

        public override void InitializationSave(ProductionOrderOutputSchedule model)
        {
            model.Begin = model.Begin ?? GlobalHelper.InitializationDateTime;
            model.End = model.Begin;
            model.Begin = new DateTime(model.Begin.Value.Year, model.Begin.Value.Month, model.Begin.Value.Day, 0, 0, 0);
            model.End = new DateTime(model.End.Value.Year, model.End.Value.Month, model.End.Value.Day, 23, 59, 59);

            if (model.ID > 0 && model.Quantity > 0)
            {

            }
            else
            {
                if (model.ProductionOrderProductionPlanID > 0)
                {
                    var ProductionOrderProductionPlan = _ProductionOrderProductionPlanRepository.GetByID(model.ProductionOrderProductionPlanID.Value);
                    if (ProductionOrderProductionPlan != null && ProductionOrderProductionPlan.ID > 0)
                    {
                        model.ParentID = ProductionOrderProductionPlan.ParentID;
                        model.MaterialID = ProductionOrderProductionPlan.MaterialID;
                        model.MaterialCode = ProductionOrderProductionPlan.MaterialCode;
                        model.BOMID = ProductionOrderProductionPlan.BOMID;
                        model.BOMECN = ProductionOrderProductionPlan.BOMECN;
                        model.BOMECNVersion = ProductionOrderProductionPlan.BOMECNVersion;
                        model.SortOrder = ProductionOrderProductionPlan.Priority;

                        for (int i = 1; i <= 105; i++)
                        {
                            var Index = i.ToString();
                            if (i < 10)
                            {
                                Index = "0" + Index;
                            }
                            var proDateName = "Date" + Index;
                            foreach (PropertyInfo proDate in ProductionOrderProductionPlan.GetType().GetProperties())
                            {
                                if (proDate.Name == proDateName && (proDate.GetValue(ProductionOrderProductionPlan) != null))
                                {
                                    var ProductionOrderProductionPlanDate = (DateTime)proDate.GetValue(ProductionOrderProductionPlan);
                                    if (ProductionOrderProductionPlanDate.Date == model.Begin.Value.Date)
                                    {
                                        var proQuantityName = "Quantity" + Index;
                                        foreach (PropertyInfo proQuantity in ProductionOrderProductionPlan.GetType().GetProperties())
                                        {
                                            if (proQuantity.Name == proQuantityName && (proQuantity.GetValue(ProductionOrderProductionPlan) != null))
                                            {
                                                model.Quantity = (int)proQuantity.GetValue(ProductionOrderProductionPlan);
                                                i = 106;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            if (model.ParentID > 0)
            {
                var Parent = _ProductionOrderRepository.GetByID(model.ParentID.Value);
                model.ParentName = Parent.Code;
                model.Active = Parent.Active;
                model.CompanyID = Parent.CompanyID;
                model.CompanyName = Parent.CompanyName;
            }
            model.Code = GlobalHelper.ProductionOrderWorkOrder(model.ParentID.Value, model.MaterialCode, model.BOMECN, model.BOMECNVersion, "01", model.Begin);
            model.Active = false;
            if (model.Quantity > 0)
            {
                model.Active = true;
            }
        }
        public virtual void InitializationSave20261123(ProductionOrderOutputSchedule model, List<ProductionOrderProductionPlan> ListProductionOrderProductionPlan, ProductionOrder ProductionOrder)
        {
            model.Begin = model.Begin ?? GlobalHelper.InitializationDateTime;
            model.End = model.Begin;
            model.Begin = new DateTime(model.Begin.Value.Year, model.Begin.Value.Month, model.Begin.Value.Day, 0, 0, 0);
            model.End = new DateTime(model.End.Value.Year, model.End.Value.Month, model.End.Value.Day, 23, 59, 59);

            if (model.ID > 0 && model.Quantity > 0)
            {

            }
            else
            {
                if (model.ProductionOrderProductionPlanID > 0)
                {
                    var ProductionOrderProductionPlan = ListProductionOrderProductionPlan.Where(o => o.ID == model.ProductionOrderProductionPlanID.Value).FirstOrDefault();
                    if (ProductionOrderProductionPlan != null && ProductionOrderProductionPlan.ID > 0)
                    {
                        model.ParentID = ProductionOrderProductionPlan.ParentID;
                        model.MaterialID = ProductionOrderProductionPlan.MaterialID;
                        model.MaterialCode = ProductionOrderProductionPlan.MaterialCode;
                        model.BOMID = ProductionOrderProductionPlan.BOMID;
                        model.BOMECN = ProductionOrderProductionPlan.BOMECN;
                        model.SortOrder = ProductionOrderProductionPlan.Priority;

                        for (int i = 1; i <= 105; i++)
                        {
                            var Index = i.ToString();
                            if (i < 10)
                            {
                                Index = "0" + Index;
                            }
                            var proDateName = "Date" + Index;
                            foreach (PropertyInfo proDate in ProductionOrderProductionPlan.GetType().GetProperties())
                            {
                                if (proDate.Name == proDateName && (proDate.GetValue(ProductionOrderProductionPlan) != null))
                                {
                                    var ProductionOrderProductionPlanDate = (DateTime)proDate.GetValue(ProductionOrderProductionPlan);
                                    if (ProductionOrderProductionPlanDate.Date == model.Begin.Value.Date)
                                    {
                                        var proQuantityName = "Quantity" + Index;
                                        foreach (PropertyInfo proQuantity in ProductionOrderProductionPlan.GetType().GetProperties())
                                        {
                                            if (proQuantity.Name == proQuantityName && (proQuantity.GetValue(ProductionOrderProductionPlan) != null))
                                            {
                                                model.Quantity = (int)proQuantity.GetValue(ProductionOrderProductionPlan);
                                                i = 106;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            if (model.ParentID > 0)
            {
                model.ParentName = ProductionOrder.Code;
                model.Active = ProductionOrder.Active;
                model.CompanyID = ProductionOrder.CompanyID;
                model.CompanyName = ProductionOrder.CompanyName;
                model.Note = ProductionOrder.OriginalEquipmentManufacturer;
            }
            model.Code = GlobalHelper.ProductionOrderWorkOrder(model.ParentID.Value, model.MaterialCode, model.BOMECN, model.BOMECNVersion, "01", model.Begin);
            model.Active = false;
            if (model.Quantity > 0)
            {
                model.Active = true;
            }
        }
        public override async Task<BaseResult<ProductionOrderOutputSchedule>> SaveAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            if (BaseParameter.BaseModel != null)
            {
                var ListProductionOrderOutputSchedule = new List<ProductionOrderOutputSchedule>();
                var Begin = BaseParameter.BaseModel.Begin ?? GlobalHelper.InitializationDateTime;
                var End = BaseParameter.BaseModel.End ?? GlobalHelper.InitializationDateTime;
                //var End = Begin.AddDays(6);
                Begin = new DateTime(Begin.Year, Begin.Month, Begin.Day, 1, 0, 0);
                End = new DateTime(End.Year, End.Month, End.Day, 1, 0, 0);
                var ListProductionOrderProductionPlan = new List<ProductionOrderProductionPlan>();
                if (BaseParameter.BaseModel.ProductionOrderProductionPlanID == 0)
                {
                    ListProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByParentIDAndActiveToListAsync(BaseParameter.BaseModel.ParentID.Value, true);
                    ListProductionOrderProductionPlan = ListProductionOrderProductionPlan.OrderBy(o => o.Priority).ToList();
                    foreach (var ProductionOrderProductionPlan in ListProductionOrderProductionPlan)
                    {
                        var ProductionOrderOutputSchedule = new ProductionOrderOutputSchedule();
                        ProductionOrderOutputSchedule.ProductionOrderProductionPlanID = ProductionOrderProductionPlan.ID;
                        ProductionOrderOutputSchedule.ParentID = BaseParameter.BaseModel.ParentID;
                        ProductionOrderOutputSchedule.Begin = BaseParameter.BaseModel.Begin;
                        ProductionOrderOutputSchedule.End = BaseParameter.BaseModel.End;
                        ProductionOrderOutputSchedule.MaterialID = BaseParameter.BaseModel.MaterialID;
                        ProductionOrderOutputSchedule.CreateUserID = BaseParameter.BaseModel.CreateUserID;
                        ProductionOrderOutputSchedule.CreateUserCode = BaseParameter.BaseModel.CreateUserCode;
                        ProductionOrderOutputSchedule.CreateUserName = BaseParameter.BaseModel.CreateUserName;
                        ListProductionOrderOutputSchedule.Add(ProductionOrderOutputSchedule);
                    }
                }
                else
                {
                    ListProductionOrderProductionPlan.Add(await _ProductionOrderProductionPlanRepository.GetByIDAsync(BaseParameter.BaseModel.ProductionOrderProductionPlanID.Value));
                    ListProductionOrderOutputSchedule.Add(BaseParameter.BaseModel);
                }
                var ProductionOrder = await _ProductionOrderRepository.GetByIDAsync(BaseParameter.BaseModel.ParentID.Value);
                var ListProductionOrderOutputScheduleCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID).ToListAsync();
                var ListProductionOrderOutputScheduleAdd = new List<ProductionOrderOutputSchedule>();
                var ListProductionOrderOutputScheduleUpdate = new List<ProductionOrderOutputSchedule>();
                for (DateTime date = Begin; date <= End; date = date.AddDays(1))
                {
                    foreach (var ProductionOrderOutputSchedule in ListProductionOrderOutputSchedule)
                    {
                        var ProductionOrderOutputScheduleSave = JsonConvert.DeserializeObject<ProductionOrderOutputSchedule>(JsonConvert.SerializeObject(ProductionOrderOutputSchedule));
                        if (ProductionOrderOutputScheduleSave != null)
                        {
                            ProductionOrderOutputScheduleSave.Begin = date;
                            ProductionOrderOutputScheduleSave.Quantity = 0;
                            InitializationSave20261123(ProductionOrderOutputScheduleSave, ListProductionOrderProductionPlan, ProductionOrder);
                            var ModelCheck = ListProductionOrderOutputScheduleCheck.Where(o => o.Code == ProductionOrderOutputScheduleSave.Code).OrderBy(o => o.Begin).FirstOrDefault();
                            if (ModelCheck != null && ModelCheck.ID > 0)
                            {
                                ProductionOrderOutputScheduleSave.ID = ModelCheck.ID;
                            }
                            if (ProductionOrderOutputScheduleSave.ID > 0)
                            {
                                ListProductionOrderOutputScheduleUpdate.Add(ProductionOrderOutputScheduleSave);
                            }
                            else
                            {
                                if (ProductionOrderOutputScheduleSave.Active == true)
                                {
                                    ProductionOrderOutputScheduleSave.ID = 0;
                                    ListProductionOrderOutputScheduleAdd.Add(ProductionOrderOutputScheduleSave);
                                }
                            }
                        }
                    }
                }
                await _ProductionOrderOutputScheduleRepository.AddRangeAsync(ListProductionOrderOutputScheduleAdd);
                await _ProductionOrderOutputScheduleRepository.UpdateRangeAsync(ListProductionOrderOutputScheduleUpdate);
                var ListProductionOrderOutputScheduleAll = new List<ProductionOrderOutputSchedule>();
                ListProductionOrderOutputScheduleAll.AddRange(ListProductionOrderOutputScheduleAdd);
                ListProductionOrderOutputScheduleAll.AddRange(ListProductionOrderOutputScheduleUpdate);
                foreach (var ProductionOrderOutputSchedule in ListProductionOrderOutputScheduleAll)
                {
                    var BaseParameterSync = new BaseParameter<ProductionOrderOutputSchedule>();
                    BaseParameterSync.BaseModel = ProductionOrderOutputSchedule;
                    await SyncWarehouseRequestAsync(BaseParameterSync);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> SyncAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            await SyncWarehouseRequestAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> SyncWarehouseRequestAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            try
            {
                if (BaseParameter.BaseModel != null)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        if (BaseParameter.BaseModel.ParentID > 0)
                        {
                            if (BaseParameter.BaseModel.Active == true)
                            {
                                if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Code))
                                {
                                    if (BaseParameter.BaseModel.Begin != null)
                                    {
                                        if (BaseParameter.BaseModel.Quantity > 0)
                                        {
                                            await WarehouseRequestSave20261012Async(BaseParameter.BaseModel);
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
        private async Task<int> WarehouseRequestSave20261012Async(ProductionOrderOutputSchedule ProductionOrderOutputSchedule)
        {
            var result = 0;
            var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => o.ParentID == ProductionOrderOutputSchedule.BOMID).ToListAsync();
            var ListMaterialID = ListBOMDetail.Select(o => o.MaterialID02).Distinct().ToList();
            var ListMaterialConvert = await _MaterialConvertRepository.GetByCondition(o => o.Active == true && o.Quantity == null && o.CompanyID == ProductionOrderOutputSchedule.CompanyID).ToListAsync();
            var ListBOMDetailCutting = new List<BOMDetail>();
            ListBOMDetailCutting = ListBOMDetail.Where(o => !string.IsNullOrEmpty(o.Code) && (o.Code.ToLower().Contains("cutting") || o.Code.ToLower().Contains("ctlp") || o.Code.ToLower().Contains("cut"))).ToList();
            if (ListBOMDetailCutting.Count == 0)
            {
                ListBOMDetailCutting = ListBOMDetail.Where(o => !string.IsNullOrEmpty(o.Note) && (o.Note.ToLower().Contains("term") || o.Note.ToLower().Contains("wire"))).ToList();
            }
            var ListBOMDetailCuttingID = ListBOMDetailCutting.Select(o => o.ID).Distinct().ToList();
            var ListBOMDetailFA = ListBOMDetail.Where(o => !ListBOMDetailCuttingID.Contains(o.ID)).ToList();
            await WarehouseRequestSave20261012SubAsync(ProductionOrderOutputSchedule, ListBOMDetailCutting, "CUT", ListMaterialConvert);
            await WarehouseRequestSave20261012SubAsync(ProductionOrderOutputSchedule, ListBOMDetailFA, "FA", ListMaterialConvert);
            return result;
        }
        private async Task<int> WarehouseRequestSave20261012SubAsync(ProductionOrderOutputSchedule ProductionOrderOutputSchedule, List<BOMDetail> ListBOMDetail, string Code, List<MaterialConvert> ListMaterialConvert)
        {
            var result = 0;           
            var ListMaterial = await _MaterialRepository.GetByCompanyIDToListAsync(ProductionOrderOutputSchedule.CompanyID.Value);
            var WarehouseRequest = new WarehouseRequest();
            WarehouseRequest.Date = ProductionOrderOutputSchedule.Begin;
            WarehouseRequest.UpdateDate = GlobalHelper.InitializationDateTime;
            WarehouseRequest.ParentID = ProductionOrderOutputSchedule.ParentID;
            WarehouseRequest.ParentName = ProductionOrderOutputSchedule.ParentName;
            WarehouseRequest.CompanyID = ProductionOrderOutputSchedule.CompanyID;
            WarehouseRequest.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            WarehouseRequest.CreateUserID = ProductionOrderOutputSchedule.CreateUserID;
            WarehouseRequest.CreateUserCode = ProductionOrderOutputSchedule.CreateUserCode;
            WarehouseRequest.CreateUserName = ProductionOrderOutputSchedule.CreateUserName;
            WarehouseRequest.WorkOrder = ProductionOrderOutputSchedule.Code;
            WarehouseRequest.Code = WarehouseRequest.WorkOrder + "-" + Code;
            WarehouseRequest.Description = "ERP";
            WarehouseRequest.Note = ProductionOrderOutputSchedule.MaterialCode;
            WarehouseRequest.OriginalEquipmentManufacturer = ProductionOrderOutputSchedule.Note;
            switch (WarehouseRequest.CompanyID)
            {
                case 16:
                    WarehouseRequest.SupplierID = 23;
                    WarehouseRequest.CustomerID = 26;
                    break;
                case 17:
                    WarehouseRequest.SupplierID = 188;
                    WarehouseRequest.CustomerID = 196;
                    break;
            }

            var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCompanyIDToListAsync(ProductionOrderOutputSchedule.CompanyID.Value);
            var CategoryDepartment = ListCategoryDepartment.Where(o => o.ID == WarehouseRequest.SupplierID).FirstOrDefault();
            WarehouseRequest.SupplierName = CategoryDepartment?.Code;
            CategoryDepartment = ListCategoryDepartment.Where(o => o.ID == WarehouseRequest.CustomerID).FirstOrDefault();
            WarehouseRequest.CustomerName = CategoryDepartment?.Code;

            var WarehouseRequestCheck = await _WarehouseRequestRepository.GetByCondition(o => o.Active == true && o.IsManagerSupplier != true && o.CompanyID == WarehouseRequest.CompanyID && o.ParentID == WarehouseRequest.ParentID && o.Code == WarehouseRequest.Code).FirstOrDefaultAsync();
            if (WarehouseRequestCheck == null)
            {
                await _WarehouseRequestRepository.AddAsync(WarehouseRequest);
            }
            else
            {
                WarehouseRequest.ID = WarehouseRequestCheck.ID;
                WarehouseRequest.SortOrder = WarehouseRequestCheck.SortOrder;
                WarehouseRequest.CreateDate = WarehouseRequestCheck.CreateDate;
                WarehouseRequest.CreateUserID = WarehouseRequestCheck.CreateUserID;
                WarehouseRequest.CreateUserCode = WarehouseRequestCheck.CreateUserCode;
                WarehouseRequest.CreateUserName = WarehouseRequestCheck.CreateUserName;
                await _WarehouseRequestRepository.UpdateAsync(WarehouseRequest);
            }
            if (WarehouseRequest.ID > 0)
            {
                var ListBOMDetailMaterialID = ListBOMDetail.Select(o => o.MaterialID02).Distinct().ToList();
                var ListWarehouseRequestDetail = await _WarehouseRequestDetailRepository.GetByParentIDToListAsync(WarehouseRequest.ID);
                var ListWarehouseRequestDetailAdd = new List<WarehouseRequestDetail>();
                var ListWarehouseRequestDetailUpdate = new List<WarehouseRequestDetail>();

                var ListWarehouseRequestDetailRemove = new List<WarehouseRequestDetail>();
                if (WarehouseRequest.Active == false)
                {
                    ListWarehouseRequestDetailRemove = ListWarehouseRequestDetail;
                }
                else
                {
                    ListWarehouseRequestDetailRemove = ListWarehouseRequestDetail.Where(o => !ListBOMDetailMaterialID.Contains(o.MaterialID)).ToList();
                }
                await _WarehouseRequestDetailRepository.RemoveRangeAsync(ListWarehouseRequestDetailRemove);

                foreach (var BOMDetail in ListBOMDetail)
                {

                    var WarehouseRequestDetail = new WarehouseRequestDetail();
                    WarehouseRequestDetail.Code = BOMDetail.Code;
                    WarehouseRequestDetail.ParentID = WarehouseRequest.ID;
                    WarehouseRequestDetail.MaterialID = BOMDetail.MaterialID02;
                    WarehouseRequestDetail.MaterialName = BOMDetail.MaterialCode02;
                    WarehouseRequestDetail.Display = BOMDetail.MaterialName02;
                    WarehouseRequestDetail.Quantity = BOMDetail.Quantity02 * ProductionOrderOutputSchedule.Quantity;

                    WarehouseRequestDetail.Name = BOMDetail.Name;
                    var MaterialConvert = ListMaterialConvert.Where(o => o.ParentID == WarehouseRequestDetail.MaterialID).OrderBy(o => o.SortOrder).FirstOrDefault();
                    if (MaterialConvert != null && MaterialConvert.ID > 0)
                    {
                        WarehouseRequestDetail.MaterialName = MaterialConvert.ParentName;
                        WarehouseRequestDetail.Name = MaterialConvert.Code;
                    }


                    WarehouseRequestDetail.Quantity = WarehouseRequestDetail.Quantity ?? 0;
                    WarehouseRequestDetail.QuantityBegin = WarehouseRequestDetail.Quantity;
                    var Material = ListMaterial.Where(o => o.ID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    if (Material != null && Material.ID > 0)
                    {
                        WarehouseRequestDetail.IsSNP = Material.IsSNP ?? false;
                        WarehouseRequestDetail.QuantitySNP = Material.QuantitySNP ?? 1;
                    }

                    WarehouseRequestDetail.QuantitySNP = WarehouseRequestDetail.QuantitySNP ?? 1;
                    var WarehouseRequestDetailCheck = ListWarehouseRequestDetail.Where(o => o.MaterialID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    if (WarehouseRequestDetailCheck == null)
                    {
                        ListWarehouseRequestDetailAdd.Add(WarehouseRequestDetail);
                    }
                    else
                    {
                        WarehouseRequestDetailCheck.Code = WarehouseRequestDetail.Code;
                        WarehouseRequestDetailCheck.Quantity = WarehouseRequestDetail.Quantity;
                        ListWarehouseRequestDetailUpdate.Add(WarehouseRequestDetailCheck);
                    }

                    //var ListMaterialConvertSub = ListMaterialConvert.Where(o => o.ParentID == BOMDetail.MaterialID02).ToList();
                    //if (ListMaterialConvertSub.Count == 0)
                    //{
                    //    var WarehouseRequestDetail = new WarehouseRequestDetail();
                    //    WarehouseRequestDetail.Code = BOMDetail.Code;
                    //    WarehouseRequestDetail.ParentID = WarehouseRequest.ID;
                    //    WarehouseRequestDetail.MaterialID = BOMDetail.MaterialID02;
                    //    WarehouseRequestDetail.MaterialName = BOMDetail.MaterialCode02;
                    //    WarehouseRequestDetail.Display = BOMDetail.MaterialName02;
                    //    WarehouseRequestDetail.Quantity = BOMDetail.Quantity02 * ProductionOrderOutputSchedule.Quantity;

                    //    WarehouseRequestDetail.Quantity = WarehouseRequestDetail.Quantity ?? 0;
                    //    WarehouseRequestDetail.QuantityBegin = WarehouseRequestDetail.Quantity;
                    //    var Material = ListMaterial.Where(o => o.ID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    //    if (Material != null && Material.ID > 0)
                    //    {
                    //        WarehouseRequestDetail.IsSNP = Material.IsSNP ?? false;
                    //        WarehouseRequestDetail.QuantitySNP = Material.QuantitySNP ?? 1;
                    //    }
                    //    var WarehouseRequestDetailCheck = ListWarehouseRequestDetail.Where(o => o.MaterialID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    //    if (WarehouseRequestDetailCheck == null)
                    //    {
                    //        ListWarehouseRequestDetailAdd.Add(WarehouseRequestDetail);
                    //    }
                    //    else
                    //    {
                    //        WarehouseRequestDetailCheck.Code = WarehouseRequestDetail.Code;
                    //        WarehouseRequestDetailCheck.Quantity = WarehouseRequestDetail.Quantity;
                    //        ListWarehouseRequestDetailUpdate.Add(WarehouseRequestDetailCheck);
                    //    }
                    //}
                    //else
                    //{
                    //    foreach (var MaterialConvert in ListMaterialConvertSub)
                    //    {
                    //        var WarehouseRequestDetail = new WarehouseRequestDetail();
                    //        WarehouseRequestDetail.Code = BOMDetail.Code;
                    //        WarehouseRequestDetail.ParentID = WarehouseRequest.ID;
                    //        WarehouseRequestDetail.MaterialID = MaterialConvert.MaterialID;
                    //        WarehouseRequestDetail.MaterialName = MaterialConvert.Code;
                    //        WarehouseRequestDetail.Display = MaterialConvert.Code;
                    //        WarehouseRequestDetail.Quantity = MaterialConvert.Quantity * ProductionOrderOutputSchedule.Quantity;

                    //        WarehouseRequestDetail.Quantity = WarehouseRequestDetail.Quantity ?? 0;
                    //        WarehouseRequestDetail.QuantityBegin = WarehouseRequestDetail.Quantity;
                    //        var Material = ListMaterial.Where(o => o.ID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    //        if (Material != null && Material.ID > 0)
                    //        {
                    //            WarehouseRequestDetail.IsSNP = Material.IsSNP ?? false;
                    //            WarehouseRequestDetail.QuantitySNP = Material.QuantitySNP ?? 1;
                    //        }
                    //        var WarehouseRequestDetailCheck = ListWarehouseRequestDetail.Where(o => o.MaterialID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    //        if (WarehouseRequestDetailCheck == null)
                    //        {
                    //            ListWarehouseRequestDetailAdd.Add(WarehouseRequestDetail);
                    //        }
                    //        else
                    //        {
                    //            WarehouseRequestDetailCheck.Code = WarehouseRequestDetail.Code;
                    //            WarehouseRequestDetailCheck.Quantity = WarehouseRequestDetail.Quantity;
                    //            ListWarehouseRequestDetailUpdate.Add(WarehouseRequestDetailCheck);
                    //        }
                    //    }
                    //}
                }
                await _WarehouseRequestDetailRepository.AddRangeAsync(ListWarehouseRequestDetailAdd);
                await _WarehouseRequestDetailRepository.UpdateRangeAsync(ListWarehouseRequestDetailUpdate);
            }
            return result;
        }
        private async Task<int> WarehouseRequestSave20261003Async(ProductionOrderOutputSchedule ProductionOrderOutputSchedule)
        {
            var result = 0;
            var WarehouseRequest = new WarehouseRequest();
            WarehouseRequest.Date = GlobalHelper.InitializationDateTime;
            WarehouseRequest.ParentID = ProductionOrderOutputSchedule.ParentID;
            WarehouseRequest.ParentName = ProductionOrderOutputSchedule.ParentName;
            WarehouseRequest.CompanyID = ProductionOrderOutputSchedule.CompanyID;
            WarehouseRequest.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            WarehouseRequest.CreateUserID = ProductionOrderOutputSchedule.CreateUserID;
            WarehouseRequest.CreateUserCode = ProductionOrderOutputSchedule.CreateUserCode;
            WarehouseRequest.CreateUserName = ProductionOrderOutputSchedule.CreateUserName;
            WarehouseRequest.WorkOrder = ProductionOrderOutputSchedule.Code;
            WarehouseRequest.Code = WarehouseRequest.WorkOrder;
            WarehouseRequest.Description = "ERP";
            switch (WarehouseRequest.CompanyID)
            {
                case 16:
                    WarehouseRequest.SupplierID = 23;
                    WarehouseRequest.CustomerID = 26;
                    break;
                case 17:
                    WarehouseRequest.SupplierID = 188;
                    WarehouseRequest.CustomerID = 196;
                    break;
            }

            var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCompanyIDToListAsync(ProductionOrderOutputSchedule.CompanyID.Value);
            var CategoryDepartment = ListCategoryDepartment.Where(o => o.ID == WarehouseRequest.SupplierID).FirstOrDefault();
            WarehouseRequest.SupplierName = CategoryDepartment?.Code;
            CategoryDepartment = ListCategoryDepartment.Where(o => o.ID == WarehouseRequest.CustomerID).FirstOrDefault();
            WarehouseRequest.CustomerName = CategoryDepartment?.Code;

            var WarehouseRequestCheck = await _WarehouseRequestRepository.GetByCondition(o => o.Active == true && o.CompanyID == WarehouseRequest.CompanyID && o.ParentID == WarehouseRequest.ParentID && o.Code == WarehouseRequest.Code).FirstOrDefaultAsync();
            if (WarehouseRequestCheck == null)
            {
                await _WarehouseRequestRepository.AddAsync(WarehouseRequest);
            }
            else
            {
                WarehouseRequest.ID = WarehouseRequestCheck.ID;
            }
            if (WarehouseRequest.ID > 0)
            {
                var ListWarehouseRequestDetail = await _WarehouseRequestDetailRepository.GetByParentIDToListAsync(WarehouseRequest.ID);
                var ListWarehouseRequestDetailAdd = new List<WarehouseRequestDetail>();
                var ListWarehouseRequestDetailUpdate = new List<WarehouseRequestDetail>();
                var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => o.ParentID == ProductionOrderOutputSchedule.BOMID).ToListAsync();
                var ListMaterial = await _MaterialRepository.GetByCompanyIDToListAsync(ProductionOrderOutputSchedule.CompanyID.Value);
                foreach (var BOMDetail in ListBOMDetail)
                {
                    var WarehouseRequestDetail = new WarehouseRequestDetail();
                    WarehouseRequestDetail.Code = BOMDetail.Code;
                    WarehouseRequestDetail.ParentID = WarehouseRequest.ID;
                    WarehouseRequestDetail.MaterialID = BOMDetail.MaterialID02;
                    WarehouseRequestDetail.MaterialName = BOMDetail.MaterialCode02;
                    WarehouseRequestDetail.Display = BOMDetail.MaterialName02;
                    WarehouseRequestDetail.Quantity = BOMDetail.Quantity02 * ProductionOrderOutputSchedule.Quantity;
                    WarehouseRequestDetail.Quantity = WarehouseRequestDetail.Quantity ?? 0;
                    var Material = ListMaterial.Where(o => o.ID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    if (Material != null && Material.ID > 0)
                    {
                        WarehouseRequestDetail.IsSNP = Material.IsSNP ?? false;
                        WarehouseRequestDetail.QuantitySNP = Material.QuantitySNP ?? 1;
                    }
                    var WarehouseRequestDetailCheck = ListWarehouseRequestDetail.Where(o => o.MaterialID == WarehouseRequestDetail.MaterialID).FirstOrDefault();
                    if (WarehouseRequestDetailCheck == null)
                    {
                        ListWarehouseRequestDetailAdd.Add(WarehouseRequestDetail);
                    }
                    else
                    {
                        WarehouseRequestDetailCheck.Code = WarehouseRequestDetail.Code;
                        WarehouseRequestDetailCheck.Quantity = WarehouseRequestDetail.Quantity;
                        ListWarehouseRequestDetailUpdate.Add(WarehouseRequestDetailCheck);
                    }
                }
                await _WarehouseRequestDetailRepository.AddRangeAsync(ListWarehouseRequestDetailAdd);
                await _WarehouseRequestDetailRepository.UpdateRangeAsync(ListWarehouseRequestDetailUpdate);
            }
            return result;
        }
        private async Task<int> WarehouseRequestSaveAsync(int Action, int Quantity, long CustomerID, ProductionOrder ProductionOrder, ProductionOrderOutputSchedule ProductionOrderOutputSchedule, List<CategoryDepartment> ListCategoryDepartment, string MaterialCode, ProductionOrderProductionPlan ProductionOrderProductionPlan, List<ProductionOrderBOMDetail> ListProductionOrderBOMDetail, List<Material> ListMaterial, List<string> ListProductionOrderProductionPlanMaterialCode)
        {
            var result = 0;
            var WarehouseRequest = new WarehouseRequest();
            WarehouseRequest.Date = GlobalHelper.InitializationDateTime;
            WarehouseRequest.ParentID = ProductionOrder.ID;
            WarehouseRequest.ParentName = ProductionOrder.Code;
            WarehouseRequest.CompanyID = ProductionOrder.CompanyID;
            WarehouseRequest.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            WarehouseRequest.Note = ProductionOrderOutputSchedule.Note;
            WarehouseRequest.CreateUserID = ProductionOrderOutputSchedule.CreateUserID;
            WarehouseRequest.CreateUserCode = ProductionOrderOutputSchedule.CreateUserCode;
            WarehouseRequest.CreateUserName = ProductionOrderOutputSchedule.CreateUserName;
            WarehouseRequest.CreateDate = GlobalHelper.InitializationDateTime;
            switch (WarehouseRequest.CompanyID)
            {
                case 16:
                    WarehouseRequest.SupplierID = 23;
                    break;
                case 17:
                    WarehouseRequest.SupplierID = 188;
                    break;
            }
            WarehouseRequest.CustomerID = CustomerID;
            var CategoryDepartment = ListCategoryDepartment.Where(o => o.ID == WarehouseRequest.SupplierID).FirstOrDefault();
            if (CategoryDepartment != null && CategoryDepartment.ID > 0)
            {
                WarehouseRequest.SupplierName = CategoryDepartment.Code;
            }
            CategoryDepartment = ListCategoryDepartment.Where(o => o.ID == WarehouseRequest.CustomerID).FirstOrDefault();
            if (CategoryDepartment != null && CategoryDepartment.ID > 0)
            {
                WarehouseRequest.CustomerName = CategoryDepartment.Code;
            }
            WarehouseRequest.Code = WarehouseRequest.ParentName + "-[" + ProductionOrderProductionPlan.CategoryDepartmentName + "]-" + ProductionOrderOutputSchedule.Begin.Value.ToString("yyyyMMdd") + "-" + ProductionOrderOutputSchedule.End.Value.ToString("yyyyMMdd") + "-" + WarehouseRequest.CustomerName;
            WarehouseRequest.Name = "PO-" + WarehouseRequest.ParentName + "-" + WarehouseRequest.Date.Value.ToString("yyyyMMddHHmmss");
            WarehouseRequest.Description = ProductionOrderOutputSchedule.Begin.Value.ToString("yyyyMMdd") + "-" + ProductionOrderOutputSchedule.End.Value.ToString("yyyyMMdd");
            WarehouseRequest.Display = MaterialCode;

            var WarehouseRequestCheck = await _WarehouseRequestRepository.GetByCondition(o => o.Active == true && o.CompanyID == WarehouseRequest.CompanyID && o.ParentID == WarehouseRequest.ParentID && o.Code == WarehouseRequest.Code).FirstOrDefaultAsync();
            if (WarehouseRequestCheck == null)
            {
                await _WarehouseRequestRepository.AddAsync(WarehouseRequest);
                if (WarehouseRequest.ID > 0)
                {
                    var ListWarehouseRequestDetail = new List<WarehouseRequestDetail>();
                    var ListProductionOrderBOMDetailSub = new List<ProductionOrderBOMDetail>();
                    switch (Action)
                    {
                        case 1:
                            ListProductionOrderBOMDetailSub = ListProductionOrderBOMDetail.Where(o => ListProductionOrderProductionPlanMaterialCode.Contains(o.Display) && o.Description != "CUTTING").ToList();
                            break;
                        case 2:
                            ListProductionOrderBOMDetailSub = ListProductionOrderBOMDetail.Where(o => ListProductionOrderProductionPlanMaterialCode.Contains(o.Display) && o.Description == "CUTTING").ToList();
                            break;
                    }
                    var ListProductionOrderBOMDetailSubMaterialID = ListProductionOrderBOMDetailSub.Select(o => o.MaterialID).Distinct().ToList();
                    foreach (var MaterialID in ListProductionOrderBOMDetailSubMaterialID)
                    {
                        var WarehouseRequestDetail = new WarehouseRequestDetail();
                        WarehouseRequestDetail.ParentID = WarehouseRequest.ID;
                        var ListProductionOrderBOMDetailSubSub = ListProductionOrderBOMDetailSub.Where(o => o.MaterialID == MaterialID).ToList();
                        var QuantityBOM = ListProductionOrderBOMDetailSubSub.Sum(o => o.QuantityBOM);
                        WarehouseRequestDetail.Quantity = QuantityBOM * Quantity;
                        WarehouseRequestDetail.QuantityBegin = WarehouseRequestDetail.Quantity;
                        WarehouseRequestDetail.Display = string.Join("-", ListProductionOrderBOMDetailSubSub.Select(o => o.Description).Distinct().ToList());
                        var Material = ListMaterial.Where(o => o.ID == MaterialID).FirstOrDefault();
                        if (Material != null && Material.ID > 0)
                        {
                            WarehouseRequestDetail.MaterialID = Material.ID;
                            WarehouseRequestDetail.MaterialName = Material.Code;
                            WarehouseRequestDetail.Description = Material.Name;
                            WarehouseRequestDetail.IsSNP = Material.IsSNP;
                            WarehouseRequestDetail.QuantitySNP = Material.QuantitySNP;
                            ListWarehouseRequestDetail.Add(WarehouseRequestDetail);
                        }
                    }
                    if (ListWarehouseRequestDetail.Count > 0)
                    {
                        await _WarehouseRequestDetailRepository.AddRangeAsync(ListWarehouseRequestDetail);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> SyncWarehouseRequest2025Async(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            try
            {
                if (BaseParameter.BaseModel != null)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        if (BaseParameter.BaseModel.ParentID > 0)
                        {
                            if (BaseParameter.BaseModel.Active == true)
                            {
                                if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Code))
                                {
                                    if (BaseParameter.BaseModel.Begin != null)
                                    {
                                        if (BaseParameter.BaseModel.End != null)
                                        {
                                            if (BaseParameter.BaseModel.End >= BaseParameter.BaseModel.Begin)
                                            {
                                                var ListProductionOrderOutputSchedule = await _ProductionOrderOutputScheduleRepository.GetByCondition(o => o.Active == true && o.Code == BaseParameter.BaseModel.Code).OrderBy(o => o.CreateDate).ToListAsync();
                                                if (ListProductionOrderOutputSchedule.Count > 1)
                                                {
                                                    var WarehouseRequestCheck = await _WarehouseRequestService.GetByCondition(o => o.ProductionOrderOutputScheduleID == BaseParameter.BaseModel.ID).FirstOrDefaultAsync();
                                                    if (WarehouseRequestCheck == null)
                                                    {
                                                        var ID = ListProductionOrderOutputSchedule[0].ID;
                                                        var ListWarehouseRequest = await _WarehouseRequestService.GetByCondition(o => o.Active == true && o.ProductionOrderOutputScheduleID == ID).OrderBy(o => o.CreateDate).ToListAsync();
                                                        if (ListWarehouseRequest.Count > 0)
                                                        {
                                                            foreach (var WarehouseRequest in ListWarehouseRequest)
                                                            {
                                                                if (WarehouseRequest != null && WarehouseRequest.ID > 0)
                                                                {
                                                                    ID = WarehouseRequest.ID;
                                                                    WarehouseRequest.ID = 0;
                                                                    var Index = ListProductionOrderOutputSchedule.Count.ToString();
                                                                    if (ListProductionOrderOutputSchedule.Count < 10)
                                                                    {
                                                                        Index = "0" + Index;
                                                                    }
                                                                    WarehouseRequest.Name = WarehouseRequest.Name + "-" + Index;
                                                                    WarehouseRequest.Code = WarehouseRequest.Code + "-" + Index;
                                                                    WarehouseRequest.ProductionOrderOutputScheduleID = BaseParameter.BaseModel.ID;
                                                                    var BaseParameterWarehouseRequest = new BaseParameter<WarehouseRequest>();
                                                                    BaseParameterWarehouseRequest.BaseModel = WarehouseRequest;
                                                                    await _WarehouseRequestService.SaveAsync(BaseParameterWarehouseRequest);
                                                                    if (WarehouseRequest.ID > 0)
                                                                    {
                                                                        var ListProductionOrderOutputScheduleID = ListProductionOrderOutputSchedule.Select(o => o.ID).ToList();
                                                                        var ListWarehouseRequestSum = await _WarehouseRequestService.GetByCondition(o => o.Active == true && o.ProductionOrderOutputScheduleID > 0 && ListProductionOrderOutputScheduleID.Contains(o.ProductionOrderOutputScheduleID.Value)).OrderBy(o => o.CreateDate).ToListAsync();
                                                                        if (ListWarehouseRequestSum.Count > 0)
                                                                        {
                                                                            var ListWarehouseRequestID = ListWarehouseRequestSum.Select(o => o.ID).ToList();
                                                                            var ListWarehouseRequestDetailSum = await _WarehouseRequestDetailRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListWarehouseRequestID.Contains(o.ParentID.Value)).ToListAsync();
                                                                            var ListWarehouseRequestDetail = await _WarehouseRequestDetailRepository.GetByParentIDToListAsync(ID);
                                                                            foreach (var WarehouseRequestDetail in ListWarehouseRequestDetail)
                                                                            {
                                                                                WarehouseRequestDetail.ID = 0;
                                                                                WarehouseRequestDetail.ParentID = WarehouseRequest.ID;
                                                                                var List = ListWarehouseRequestDetailSum.Where(o => o.Display == WarehouseRequestDetail.Display && o.MaterialID == WarehouseRequestDetail.MaterialID).ToList();
                                                                                var SUM = List.Sum(o => o.Quantity);
                                                                                WarehouseRequestDetail.Quantity = WarehouseRequestDetail.QuantityInvoice - SUM;
                                                                                if (WarehouseRequestDetail.Quantity < 0)
                                                                                {
                                                                                    WarehouseRequestDetail.Quantity = 0;
                                                                                }
                                                                                var BaseParameterWarehouseRequestDetail = new BaseParameter<WarehouseRequestDetail>();
                                                                                BaseParameterWarehouseRequestDetail.BaseModel = WarehouseRequestDetail;
                                                                                await _WarehouseRequestDetailService.SaveAsync(BaseParameterWarehouseRequestDetail);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    var ListWarehouseRequest = await _WarehouseRequestService.GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID).ToListAsync();
                                                    if (ListWarehouseRequest.Count > 0)
                                                    {
                                                        var ListWarehouseRequestID = ListWarehouseRequest.Select(o => o.ID).ToList();
                                                        var ListWarehouseRequestDetail = await _WarehouseRequestDetailService.GetByCondition(o => o.ParentID != null && ListWarehouseRequestID.Contains(o.ParentID.Value)).ToListAsync();
                                                        foreach (var WarehouseRequestDetail in ListWarehouseRequestDetail)
                                                        {
                                                            WarehouseRequestDetail.QuantityCheck = 0;
                                                            await _WarehouseRequestDetailRepository.UpdateAsync(WarehouseRequestDetail);
                                                        }
                                                    }

                                                    var ListProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByParentIDToListAsync(BaseParameter.BaseModel.ParentID.Value);
                                                    if (ListProductionOrderProductionPlan.Count > 0)
                                                    {
                                                        foreach (var ProductionOrderProductionPlan in ListProductionOrderProductionPlan)
                                                        {
                                                            if (ProductionOrderProductionPlan.MaterialID > 0)
                                                            {
                                                                var Quantity = GlobalHelper.InitializationNumber;
                                                                for (int i = 1; i <= 105; i++)
                                                                {
                                                                    var Index = i.ToString();
                                                                    if (i < 10)
                                                                    {
                                                                        Index = "0" + Index;
                                                                    }
                                                                    var proDateName = "Date" + Index;
                                                                    foreach (PropertyInfo proDate in ProductionOrderProductionPlan.GetType().GetProperties())
                                                                    {
                                                                        if (proDate.Name == proDateName && (proDate.GetValue(ProductionOrderProductionPlan) != null))
                                                                        {
                                                                            var ProductionOrderProductionPlanDate = (DateTime)proDate.GetValue(ProductionOrderProductionPlan);
                                                                            for (DateTime date = BaseParameter.BaseModel.Begin.Value.Date; date.Date <= BaseParameter.BaseModel.End.Value.Date; date = date.AddDays(1))
                                                                            {
                                                                                if (ProductionOrderProductionPlanDate.Date == date)
                                                                                {
                                                                                    var proQuantityName = "Quantity" + Index;
                                                                                    foreach (PropertyInfo proQuantity in ProductionOrderProductionPlan.GetType().GetProperties())
                                                                                    {
                                                                                        if (proQuantity.Name == proQuantityName && (proQuantity.GetValue(ProductionOrderProductionPlan) != null))
                                                                                        {
                                                                                            Quantity = Quantity + (int)proQuantity.GetValue(ProductionOrderProductionPlan);
                                                                                            break;
                                                                                        }
                                                                                    }
                                                                                    break;
                                                                                }
                                                                            }
                                                                            break;
                                                                        }
                                                                    }
                                                                }


                                                                var ProductionOrderBOM = await _ProductionOrderBOMRepository.GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.MaterialID == ProductionOrderProductionPlan.MaterialID).FirstOrDefaultAsync();
                                                                if ((ProductionOrderBOM != null) && (ProductionOrderBOM.ID > 0))
                                                                {
                                                                    var ListProductionOrderBOMDetail = await _ProductionOrderBOMDetailRepository.GetByCondition(o => o.ProductionOrderBOMID == ProductionOrderBOM.ID).ToListAsync();
                                                                    if (ListProductionOrderBOMDetail.Count > 0)
                                                                    {
                                                                        var ListProductionOrderBOMDetailDisplay = ListProductionOrderBOMDetail.Select(o => o.Display).Distinct().ToList();
                                                                        if (ListProductionOrderBOMDetailDisplay.Count > 0)
                                                                        {
                                                                            var ListCategoryDepartment = await _CategoryDepartmentRepository.GetAllToListAsync();
                                                                            var ListCategoryDepartmentOK = new List<CategoryDepartment>();
                                                                            foreach (var Display in ListProductionOrderBOMDetailDisplay)
                                                                            {
                                                                                var DepartmentID = GlobalHelper.DepartmentIDCutting;
                                                                                if (!string.IsNullOrEmpty(Display))
                                                                                {
                                                                                    var CategoryDepartment = ListCategoryDepartment.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.ToLower().Contains(Display.ToLower())).FirstOrDefault();
                                                                                    if (CategoryDepartment != null && CategoryDepartment.ID > 0)
                                                                                    {
                                                                                        DepartmentID = CategoryDepartment.ID;
                                                                                    }
                                                                                }
                                                                                var CategoryDepartmentOK = ListCategoryDepartment.Where(o => o.ID == DepartmentID).FirstOrDefault();
                                                                                if (CategoryDepartmentOK != null && CategoryDepartmentOK.ID > 0)
                                                                                {
                                                                                    CategoryDepartmentOK.Display = Display;
                                                                                    ListCategoryDepartmentOK.Add(CategoryDepartmentOK);
                                                                                }
                                                                            }

                                                                            foreach (var CategoryDepartment in ListCategoryDepartmentOK)
                                                                            {
                                                                                var WarehouseRequest = new WarehouseRequest();
                                                                                WarehouseRequest.ParentID = BaseParameter.BaseModel.ParentID;
                                                                                WarehouseRequest.ParentName = BaseParameter.BaseModel.ParentName;
                                                                                WarehouseRequest.ProductionOrderOutputScheduleID = BaseParameter.BaseModel.ID;
                                                                                WarehouseRequest.CustomerID = CategoryDepartment.ID;
                                                                                WarehouseRequest.Note = BaseParameter.BaseModel.Note;
                                                                                WarehouseRequest.Date = GlobalHelper.InitializationDateTime;
                                                                                WarehouseRequest.Description = BaseParameter.BaseModel.Begin.Value.ToString("yyyyMMdd") + "-" + BaseParameter.BaseModel.End.Value.ToString("yyyyMMdd");
                                                                                WarehouseRequest.Name = WarehouseRequest.ParentName + "-" + CategoryDepartment.Code;
                                                                                WarehouseRequest.Code = WarehouseRequest.ParentName + "-" + CategoryDepartment.Code + "-" + WarehouseRequest.Date.Value.ToString("yyyyMMdd") + "-" + BaseParameter.BaseModel.End.Value.ToString("yyyyMMdd");

                                                                                //WarehouseRequest.Name = WarehouseRequest.Name + "-01";
                                                                                //WarehouseRequest.Code = WarehouseRequest.Code + "-01";
                                                                                var BaseParameterWarehouseRequest = new BaseParameter<WarehouseRequest>();
                                                                                BaseParameterWarehouseRequest.BaseModel = WarehouseRequest;
                                                                                await _WarehouseRequestService.SaveAsync(BaseParameterWarehouseRequest);
                                                                                if (WarehouseRequest.ID > 0)
                                                                                {
                                                                                    var ListProductionOrderBOMDetailOK = ListProductionOrderBOMDetail.Where(o => o.Display == CategoryDepartment.Display).ToList();
                                                                                    foreach (var item in ListProductionOrderBOMDetailOK)
                                                                                    {
                                                                                        var ListProductionOrderBOMDetailMaterialID = ListProductionOrderBOMDetail.Where(o => o.MaterialID == item.MaterialID).ToList();
                                                                                        var QuantityBOM = ListProductionOrderBOMDetailMaterialID.Sum(o => o.QuantityBOM);
                                                                                        var WarehouseRequestDetail = new WarehouseRequestDetail();
                                                                                        WarehouseRequestDetail.ParentID = WarehouseRequest.ID;
                                                                                        WarehouseRequestDetail.MaterialID = item.MaterialID;
                                                                                        WarehouseRequestDetail.CategoryFamilyID = item.CategoryFamilyID;
                                                                                        WarehouseRequestDetail.CategoryUnitID = item.CategoryUnitID;
                                                                                        WarehouseRequestDetail.Display = item.Display;

                                                                                        try
                                                                                        {
                                                                                            var WarehouseRequestDetailSub = await _WarehouseRequestDetailService.GetByCondition(o => o.ParentID == WarehouseRequestDetail.ParentID && o.MaterialID == WarehouseRequestDetail.MaterialID).FirstOrDefaultAsync();
                                                                                            if (WarehouseRequestDetailSub != null && WarehouseRequestDetailSub.ID > 0)
                                                                                            {
                                                                                                if (WarehouseRequestDetailSub.QuantityCheck != null)
                                                                                                {
                                                                                                    Quantity = Quantity + (int)WarehouseRequestDetailSub.QuantityCheck.Value;
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                        catch (Exception ex)
                                                                                        {
                                                                                            string mes = ex.Message;
                                                                                        }


                                                                                        WarehouseRequestDetail.QuantityCheck = Quantity;
                                                                                        WarehouseRequestDetail.QuantityInvoice = QuantityBOM * WarehouseRequestDetail.QuantityCheck;
                                                                                        WarehouseRequestDetail.Quantity = WarehouseRequestDetail.QuantityInvoice;

                                                                                        var DecimalPart = WarehouseRequestDetail.QuantityInvoice - WarehouseRequestDetail.Quantity;
                                                                                        if (DecimalPart > 0)
                                                                                        {
                                                                                            WarehouseRequestDetail.Quantity = WarehouseRequestDetail.Quantity + 1;
                                                                                        }
                                                                                        var BaseParameterWarehouseRequestDetail = new BaseParameter<WarehouseRequestDetail>();
                                                                                        BaseParameterWarehouseRequestDetail.BaseModel = WarehouseRequestDetail;
                                                                                        await _WarehouseRequestDetailService.SaveAsync(BaseParameterWarehouseRequestDetail);
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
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
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_Date_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            result.List = new List<ProductionOrderOutputSchedule>();
            result.ListFilter = new List<ProductionOrderOutputSchedule>();
            if (BaseParameter.CompanyID > 0)
            {
                var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.IsComplete != true).ToListAsync();
                var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).Distinct().ToList();
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.Active == true && ListProductionOrderID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Code == BaseParameter.SearchString).ToListAsync();
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.Active == true && ListProductionOrderID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)).ToListAsync();
                    }
                }
                else
                {
                    BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
                    result.List = await GetByCondition(o => o.Active == true && ListProductionOrderID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Begin != null && o.Begin.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
                }
            }
            if (result.List.Count > 0)
            {
                result.List = result.List.OrderByDescending(o => o.Begin).ToList();
                var ListMaterialCode = result.List.Select(o => o.MaterialCode).Distinct().ToList();
                foreach (var MaterialCode in ListMaterialCode)
                {
                    var ProductionOrderOutputSchedule = new ProductionOrderOutputSchedule();
                    ProductionOrderOutputSchedule.MaterialCode = MaterialCode;
                    result.ListFilter.Add(ProductionOrderOutputSchedule);
                }
            }

            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetPOByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            result.List = new List<ProductionOrderOutputSchedule>();
            if (BaseParameter.CompanyID > 0)
            {
                var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.IsComplete != true).ToListAsync();
                var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).Distinct().ToList();
                BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;
                result.List = await GetByCondition(o => o.Active == true && ListProductionOrderID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Begin != null && o.Begin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Begin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();

                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = result.List.Where(o => !string.IsNullOrEmpty(o.Code) && o.Code == BaseParameter.SearchString).ToList();
                    if (result.List.Count == 0)
                    {
                        result.List = result.List.Where(o => !string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)).ToList();
                    }
                }
            }
            result.List = result.List.OrderByDescending(o => o.Begin).ToList();
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            result.List = new List<ProductionOrderOutputSchedule>();
            if (BaseParameter.CompanyID > 0)
            {
                var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.IsComplete != true).ToListAsync();
                var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).Distinct().ToList();
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.Active == true && ListProductionOrderID.Contains(o.ParentID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Code == BaseParameter.SearchString).ToListAsync();
                }
            }
            result.List = result.List.OrderBy(o => o.Begin).ToList();
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            result.List = new List<ProductionOrderOutputSchedule>();
            if (BaseParameter.CompanyID > 0)
            {
                var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true).ToListAsync();
                var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).Distinct().ToList();
                var ListProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByCondition(o => o.Active == true && ListProductionOrderID.Contains(o.ParentID ?? 0)).ToListAsync();
                var ListProductionOrderProductionPlanID = ListProductionOrderProductionPlan.Select(o => o.ID).Distinct().ToList();
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.Active == true && ListProductionOrderProductionPlanID.Contains(o.ProductionOrderProductionPlanID ?? 0) && !string.IsNullOrEmpty(o.MaterialCode) && o.MaterialCode == BaseParameter.SearchString).ToListAsync();
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.Active == true && ListProductionOrderProductionPlanID.Contains(o.ProductionOrderProductionPlanID ?? 0) && !string.IsNullOrEmpty(o.MaterialCode) && o.MaterialCode.Contains(BaseParameter.SearchString)).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.Active == true && ListProductionOrderProductionPlanID.Contains(o.ProductionOrderProductionPlanID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Code == BaseParameter.SearchString).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.Active == true && ListProductionOrderProductionPlanID.Contains(o.ProductionOrderProductionPlanID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)).ToListAsync();
                    }
                }
                else
                {
                    BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                    BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;
                    result.List = await GetByCondition(o => o.Active == true && ListProductionOrderProductionPlanID.Contains(o.ProductionOrderProductionPlanID ?? 0) && !string.IsNullOrEmpty(o.Code) && o.Begin != null && o.Begin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Begin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }

                if (result.List.Count > 0)
                {
                    var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                    var ListID = result.List.Select(o => o.ID).Distinct().ToList();

                    var Listtdpdmtim = await _tdpdmtimRepository.GetByCondition(o => ListID.Contains(o.ProductionOrderOutputScheduleID ?? 0)).ToListAsync();
                    var Listtrackmtim = await _trackmtimRepository.GetByCondition(o => ListID.Contains(o.ProductionOrderOutputScheduleID ?? 0)).ToListAsync();

                    //var ListIDString = string.Join(", ", ListID);
                    //var Listtdpdmtim = new List<tdpdmtim>();
                    //var sql = @"SELECT * FROM tdpdmtim WHERE ProductionOrderOutputScheduleID IN (" + ListIDString + ")";
                    //var ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    //for (int i = 0; i < ds.Tables.Count; i++)
                    //{
                    //    DataTable dt = ds.Tables[i];
                    //    Listtdpdmtim.AddRange(SQLHelper.ToList<tdpdmtim>(dt));
                    //}

                    //var Listtrackmtim = new List<trackmtim>();
                    //sql = @"SELECT * FROM trackmtim WHERE ProductionOrderOutputScheduleID IN (" + ListIDString + ")";
                    //ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    //for (int i = 0; i < ds.Tables.Count; i++)
                    //{
                    //    DataTable dt = ds.Tables[i];
                    //    Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(dt));
                    //}

                    var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.IsComplete == true && ListID.Contains(o.ProductionOrderOutputScheduleID ?? 0)).ToListAsync();

                    for (var i = 0; i < result.List.Count; i++)
                    {
                        var ListtdpdmtimSub = Listtdpdmtim.Where(o => o.ProductionOrderOutputScheduleID == result.List[i].ID).ToList();
                        var ListtrackmtimSub = Listtrackmtim.Where(o => o.ProductionOrderOutputScheduleID == result.List[i].ID).ToList();
                        var ListWarehouseOutputSub = ListWarehouseOutput.Where(o => o.ProductionOrderOutputScheduleID == result.List[i].ID).ToList();
                        result.List[i].QuantityActual = ListtdpdmtimSub.Count;
                        result.List[i].QuantityGAP = ListtrackmtimSub.Count;
                        result.List[i].SortOrder = ListWarehouseOutputSub.Count;
                    }
                }
            }
            result.List = result.List.OrderBy(o => o.Begin).ToList();
            return result;
        }
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> CreateAutoAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            //var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CompanyName == null).ToListAsync();
            //for (var i = 0; i < ListWarehouseInputDetailBarcode.Count; i++)
            //{
            //    if (ListWarehouseInputDetailBarcode[i].CompanyID == 16)
            //    {
            //        ListWarehouseInputDetailBarcode[i].CompanyName = "DJG";
            //    }
            //    if (ListWarehouseInputDetailBarcode[i].CompanyID == 17)
            //    {
            //        ListWarehouseInputDetailBarcode[i].CompanyName = "DJM";
            //    }
            //}
            //await _WarehouseInputDetailBarcodeRepository.UpdateRangeAsync(ListWarehouseInputDetailBarcode);

            //var Date = new DateTime(2026, 3, 1);
            //var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.CompanyID == 16 && o.Active == true && o.IsComplete == true && o.Date != null && o.Date.Value.Date >= Date.Date).ToListAsync();
            //var ListParentID = ListProductionOrder.Select(o => o.ID).Distinct().ToList();
            //var ListProductionOrderOutputSchedule = await GetByCondition(o => ListParentID.Contains(o.ParentID ?? 0)).OrderBy(o => o.Begin).ToListAsync();
            //var ListBOMID = ListProductionOrderOutputSchedule.Select(o => o.BOMID).Distinct().ToList();
            //var ListBOM = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID)).ToListAsync();

            //var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.CompanyID == 16 && o.Active == true && o.Date != null && o.Date.Value.Date >= Date.Date).ToListAsync();
            //var ListWarehouseRequestID = ListWarehouseOutput.Select(o => o.WarehouseRequestID).Distinct().ToList();
            //var ListWarehouseRequest = await _WarehouseRequestRepository.GetByCondition(o => ListWarehouseRequestID.Contains(o.ID)).ToListAsync();
            //var ListWarehouseOutputUpdate = new List<WarehouseOutput>();
            //var ListWarehouseRequestUpdate = new List<WarehouseRequest>();

            //foreach (var ProductionOrderOutputSchedule in ListProductionOrderOutputSchedule)
            //{
            //    var ListWarehouseOutputSub = ListWarehouseOutput.Where(o => o.Date != null && ProductionOrderOutputSchedule.Begin != null && o.Date.Value.Date == ProductionOrderOutputSchedule.Begin.Value.Date).ToList();
            //    var ListWarehouseRequestIDSub = ListWarehouseOutputSub.Select(o => o.WarehouseRequestID).Distinct().ToList();
            //    var ListWarehouseRequestSub = ListWarehouseRequest.Where(o => ListWarehouseRequestIDSub.Contains(o.ID)).ToList();

            //    for (var i = 0; i < ListWarehouseOutputSub.Count; i++)
            //    {
            //        ListWarehouseOutputSub[i].ParentID = ProductionOrderOutputSchedule.ParentID;
            //        ListWarehouseOutputSub[i].ParentName = ProductionOrderOutputSchedule.ParentName;
            //        ListWarehouseOutputSub[i].ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            //        ListWarehouseOutputSub[i].WorkOrder = ProductionOrderOutputSchedule.Code;
            //    }

            //    for (var i = 0; i < ListWarehouseRequestSub.Count; i++)
            //    {
            //        ListWarehouseRequestSub[i].ParentID = ProductionOrderOutputSchedule.ParentID;
            //        ListWarehouseRequestSub[i].ParentName = ProductionOrderOutputSchedule.ParentName;
            //        ListWarehouseRequestSub[i].ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            //        ListWarehouseRequestSub[i].WorkOrder = ProductionOrderOutputSchedule.Code;
            //    }

            //    ListWarehouseOutputUpdate.AddRange(ListWarehouseOutputSub);
            //    ListWarehouseRequestUpdate.AddRange(ListWarehouseRequestSub);
            //}

            //await _WarehouseOutputRepository.UpdateRangeAsync(ListWarehouseOutputUpdate);
            //await _WarehouseRequestRepository.UpdateRangeAsync(ListWarehouseRequestUpdate);

            //var Begin = new DateTime(2026, 1, 1);
            //var End = new DateTime(2026, 11, 1);
            //var Listtspart = await _tspartRepository.GetAllToListAsync();
            //var Listtdpdmtim = await _tdpdmtimRepository.GetByCondition(o => o.CREATE_DTM != null && o.CREATE_DTM.Value.Date >= Begin && o.CREATE_DTM.Value.Date <= End).ToListAsync();
            //var ListtdpdmtimUpdate = new List<tdpdmtim>();
            //foreach (var ProductionOrderOutputSchedule in ListProductionOrderOutputSchedule)
            //{
            //    if (!string.IsNullOrEmpty(ProductionOrderOutputSchedule.MaterialCode))
            //    {
            //        var tspart = Listtspart.Where(o => o.PART_NO == ProductionOrderOutputSchedule.MaterialCode).FirstOrDefault();
            //        if (tspart == null)
            //        {
            //            var MaterialCode = ProductionOrderOutputSchedule.MaterialCode.Replace("-", "");
            //            MaterialCode = MaterialCode.Trim();
            //            tspart = Listtspart.Where(o => o.PART_NO == MaterialCode).FirstOrDefault();
            //        }
            //        if (tspart != null && tspart.PART_IDX > 0)
            //        {
            //            var ListtdpdmtimSub = Listtdpdmtim.Where(o => o.VLID_PART_IDX == tspart.PART_IDX && o.CREATE_DTM != null && ProductionOrderOutputSchedule.Begin != null && o.CREATE_DTM.Value.Date == ProductionOrderOutputSchedule.Begin.Value.Date).ToList();
            //            for (var i = 0; i < ListtdpdmtimSub.Count; i++)
            //            {
            //                ListtdpdmtimSub[i].POID = ProductionOrderOutputSchedule.ParentID;
            //                ListtdpdmtimSub[i].POCode = ProductionOrderOutputSchedule.ParentName;
            //                ListtdpdmtimSub[i].ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            //                ListtdpdmtimSub[i].WorkOrder = ProductionOrderOutputSchedule.Code;
            //                ListtdpdmtimSub[i].MaterialID = ProductionOrderOutputSchedule.MaterialID;
            //                ListtdpdmtimSub[i].MaterialCode = ProductionOrderOutputSchedule.MaterialCode;
            //                ListtdpdmtimSub[i].BOMID = ProductionOrderOutputSchedule.BOMID;
            //                ListtdpdmtimSub[i].ECN = ProductionOrderOutputSchedule.BOMECN;
            //                ListtdpdmtimSub[i].WorkOrderDate = ProductionOrderOutputSchedule.Begin;
            //            }
            //            ListtdpdmtimUpdate.AddRange(ListtdpdmtimSub);
            //        }
            //    }
            //}
            //await _tdpdmtimRepository.UpdateRangeAsync(ListtdpdmtimUpdate);


            //var Begin = new DateTime(2026, 1, 1);
            //var End = new DateTime(2026, 11, 1);
            //var Listtrackmtim = await _trackmtimRepository.GetByCondition(o => o.CREATE_DTM != null && o.CREATE_DTM.Value.Date >= Begin && o.CREATE_DTM.Value.Date <= End).ToListAsync();
            //var ListtrackmtimUpdate = new List<trackmtim>();
            //foreach (var ProductionOrderOutputSchedule in ListProductionOrderOutputSchedule)
            //{
            //    var ListBOMSub = ListBOM.Where(o => o.ParentID == ProductionOrderOutputSchedule.BOMID).ToList();
            //    var ListMaterialCode = ListBOMSub.Select(o => o.MaterialCode).Distinct().ToList();
            //    var ListtrackmtimSub = Listtrackmtim.Where(o => ListMaterialCode.Contains(o.LEAD_NM) && o.CREATE_DTM != null && ProductionOrderOutputSchedule.Begin != null && o.CREATE_DTM.Value.Date == ProductionOrderOutputSchedule.Begin.Value.Date).ToList();
            //    if (ListtrackmtimSub.Count>0)
            //    {
            //        for (var i = 0; i < ListtrackmtimSub.Count; i++)
            //        {
            //            ListtrackmtimSub[i].POID = ProductionOrderOutputSchedule.ParentID;
            //            ListtrackmtimSub[i].POCode = ProductionOrderOutputSchedule.ParentName;
            //            ListtrackmtimSub[i].ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
            //            ListtrackmtimSub[i].WorkOrder = ProductionOrderOutputSchedule.Code;
            //            ListtrackmtimSub[i].MaterialID = ProductionOrderOutputSchedule.MaterialID;
            //            ListtrackmtimSub[i].MaterialCode = ProductionOrderOutputSchedule.MaterialCode;
            //            ListtrackmtimSub[i].BOMID = ProductionOrderOutputSchedule.BOMID;
            //            ListtrackmtimSub[i].ECN = ProductionOrderOutputSchedule.BOMECN;
            //        }
            //        ListtrackmtimUpdate.AddRange(ListtrackmtimSub);
            //    }               
            //}
            //await _trackmtimRepository.UpdateRangeAsync(ListtrackmtimUpdate);

            return result;
        }
        public override async Task<BaseResult<ProductionOrderOutputSchedule>> GetByParentIDAndEmptyToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            result.List = new List<ProductionOrderOutputSchedule>();
            if (BaseParameter.ParentID > 0)
            {
                var ListProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID).ToListAsync();
                if (ListProductionOrderProductionPlan.Count > 0)
                {
                    var ListProductionOrderProductionPlanID = ListProductionOrderProductionPlan.Select(o => o.ID).Distinct().ToList();
                    result.List = await GetByCondition(o => ListProductionOrderProductionPlanID.Contains(o.ProductionOrderProductionPlanID ?? 0)).ToListAsync();
                }
                var empty = new ProductionOrderOutputSchedule();
                result.List.Add(empty);
            }
            return result;
        }
    }
}

