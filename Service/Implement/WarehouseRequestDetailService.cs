namespace Service.Implement
{
    public class WarehouseRequestDetailService : BaseService<WarehouseRequestDetail, IWarehouseRequestDetailRepository>
    , IWarehouseRequestDetailService
    {
        private readonly IWarehouseRequestDetailRepository _WarehouseRequestDetailRepository;
        private readonly IWarehouseRequestRepository _WarehouseRequestRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IMaterialConvertRepository _MaterialConvertRepository;
        private readonly ICategoryUnitRepository _CategoryUnitRepository;
        private readonly IWarehouseInventoryRepository _WarehouseInventoryRepository;
        private readonly IWarehouseStockRepository _WarehouseStockRepository;
        private readonly IWarehouseStockService _WarehouseStockService;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly IWarehouseInventoryService _WarehouseInventoryService;
        private readonly IProductionOrderOutputScheduleRepository _ProductionOrderOutputScheduleRepository;
        public WarehouseRequestDetailService(IWarehouseRequestDetailRepository WarehouseRequestDetailRepository
            , IWarehouseRequestRepository WarehouseRequestRepository
            , IMaterialRepository MaterialRepository
            , IMaterialConvertRepository materialConvertRepository
            , ICategoryUnitRepository CategoryUnitRepository
            , IWarehouseInventoryRepository WarehouseInventoryRepository
            , IWarehouseStockRepository WarehouseStockRepository
            , IWarehouseStockService WarehouseStockService
            , ICategoryDepartmentRepository categoryDepartmentRepository
            , IWarehouseInventoryService warehouseInventoryService
            , IProductionOrderOutputScheduleRepository ProductionOrderOutputScheduleRepository

            ) : base(WarehouseRequestDetailRepository)
        {
            _WarehouseRequestDetailRepository = WarehouseRequestDetailRepository;
            _WarehouseRequestRepository = WarehouseRequestRepository;
            _MaterialRepository = MaterialRepository;
            _MaterialConvertRepository = materialConvertRepository;
            _CategoryUnitRepository = CategoryUnitRepository;
            _WarehouseInventoryRepository = WarehouseInventoryRepository;
            _WarehouseStockRepository = WarehouseStockRepository;
            _WarehouseStockService = WarehouseStockService;
            _CategoryDepartmentRepository = categoryDepartmentRepository;
            _WarehouseInventoryService = warehouseInventoryService;
            _ProductionOrderOutputScheduleRepository = ProductionOrderOutputScheduleRepository;
        }
        public override void InitializationSave(WarehouseRequestDetail model)
        {
            BaseInitialization(model);
            long? ProductionOrderID = 0;
            if (model.ParentID > 0)
            {
                var Parent = _WarehouseRequestRepository.GetByID(model.ParentID.Value);
                model.ParentName = Parent.Code;
                model.Date = Parent.Date;
                model.CompanyID = Parent.CompanyID;
                model.CompanyName = Parent.CompanyName;
                ProductionOrderID = Parent.ParentID;
            }
            if (!string.IsNullOrEmpty(model.CategoryUnitName))
            {
                var CategoryUnit = _CategoryUnitRepository.GetByName(model.CategoryUnitName);
                if (CategoryUnit.ID == 0)
                {
                    CategoryUnit.Name = model.CategoryUnitName;
                    _CategoryUnitRepository.Add(CategoryUnit);
                }
                model.CategoryUnitID = CategoryUnit.ID;
            }


            var Material = _MaterialRepository.GetByDescription(model.MaterialName, model.CompanyID);
            model.MaterialID = Material.ID;
            model.MaterialName = Material.Code;
            model.QuantitySNP = model.QuantitySNP ?? Material.QuantitySNP;
            model.CategoryFamilyID = model.CategoryFamilyID ?? Material.CategoryFamilyID;
            model.CategoryFamilyName = model.CategoryFamilyName ?? Material.CategoryFamilyName;
            model.FileName = Material.CategoryLineName;
            model.IsSNP = model.IsSNP ?? Material.IsSNP;
            if (model.QuantitySNP == null || model.QuantitySNP == 0)
            {
                model.QuantitySNP = Material.QuantitySNP;
            }
            var MaterialConvert = _MaterialConvertRepository.GetByCondition(o => o.Active == true && o.Quantity == null && o.ParentID == model.MaterialID).FirstOrDefault();
            if (MaterialConvert != null && MaterialConvert.ID > 0)
            {
                model.Name = MaterialConvert.Code;
            }

            model.ProductName = model.ProductName ?? model.MaterialName;
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;

            model.Quantity = model.Quantity ?? GlobalHelper.InitializationNumber;
            model.QuantityInvoice = model.QuantityInvoice ?? model.Quantity;
            model.Price = model.Price ?? GlobalHelper.InitializationNumber;
            model.Tax = model.Tax ?? GlobalHelper.InitializationNumber;
            model.Discount = model.Discount ?? GlobalHelper.InitializationNumber;
            if (model.ID > 0)
            {
                model.Total = model.Quantity * model.Price;
            }
            else
            {
                model.Total = model.Total ?? model.Quantity * model.Price;
            }
            model.TotalTax = model.Total * model.Tax / 100;
            model.TotalDiscount = model.Total * model.Discount / 100;
            model.TotalFinal = model.Total + model.TotalTax - model.TotalDiscount;

            int Year = model.Date.Value.Year;
            int Month = model.Date.Value.Month;

            Year = model.Date.Value.Year;
            Month = model.Date.Value.Month;
            model.QuantityStock = model.QuantityStock ?? GlobalHelper.InitializationNumber;
            model.QuantityBegin = model.QuantityBegin ?? GlobalHelper.InitializationNumber;
            model.QuantityEnd = model.QuantityBegin + model.Quantity - model.QuantityInvoice;
            model.QuantityGAP = model.QuantityInvoice - model.QuantityBegin;
        }
        public override WarehouseRequestDetail SetModelByModelCheck(WarehouseRequestDetail Model, WarehouseRequestDetail ModelCheck)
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
                }
            }
            return Model;
        }
        public override async Task<BaseResult<WarehouseRequestDetail>> SaveAsync(BaseParameter<WarehouseRequestDetail> BaseParameter)
        {
            var result = new BaseResult<WarehouseRequestDetail>();
            if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.ParentID > 0)
            {
                InitializationSave(BaseParameter.BaseModel);
                var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.MaterialID == BaseParameter.BaseModel.MaterialID).FirstOrDefaultAsync();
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
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseRequestDetail>> SyncWarehouseStockAsync(BaseParameter<WarehouseRequestDetail> BaseParameter)
        {
            var result = new BaseResult<WarehouseRequestDetail>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<WarehouseRequestDetail>> GetByParentIDToListAsync(BaseParameter<WarehouseRequestDetail> BaseParameter)
        {
            var result = new BaseResult<WarehouseRequestDetail>();
            if (BaseParameter.ParentID > 0)
            {
                result.List = await _WarehouseRequestDetailRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
                result.List = result.List.OrderByDescending(o => o.Quantity).ToList();
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseRequestDetail>> SyncWIPByParentIDListAsync(BaseParameter<WarehouseRequestDetail> BaseParameter)
        {
            var result = new BaseResult<WarehouseRequestDetail>();
            result.List = new List<WarehouseRequestDetail>();
            if (BaseParameter.ParentID > 0)
            {
                var WarehouseRequest = await _WarehouseRequestRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                if (WarehouseRequest.ID > 0)
                {
                    BaseParameter.CompanyID = WarehouseRequest.CompanyID;
                    result.List = await GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID).ToListAsync();
                    if (result.List.Count > 0)
                    {
                        var ListID = result.List.Select(o => o.MaterialID ?? 0).Distinct().ToList();
                        var BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                        BaseParameterWarehouseInventory.CompanyID = BaseParameter.CompanyID;
                        BaseParameterWarehouseInventory.ListID = ListID;
                        await _WarehouseInventoryService.SyncWIP20261104ByCompanyID_ListIDAsync(BaseParameterWarehouseInventory);

                        var ListWarehouseInventory = await _WarehouseInventoryService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.ParentID == GlobalHelper.WarehouseInventoryCode && o.MaterialID > 0 && ListID.Contains(o.MaterialID ?? 0)).ToListAsync();
                        for (var i = 0; i < result.List.Count; i++)
                        {
                            result.List[i].QuantityBegin = result.List[i].Quantity;
                            result.List[i].QuantityStock = 0;
                            result.List[i].QuantityWIP = 0;
                            result.List[i].QuantityGAP = 0;
                            var WarehouseInventory = ListWarehouseInventory.Where(o => o.MaterialID == result.List[i].MaterialID).FirstOrDefault();
                            if (WarehouseInventory != null && WarehouseInventory.ID > 0)
                            {
                                result.List[i].QuantityStock = WarehouseInventory.Quantity01 ?? 0;
                                result.List[i].QuantityWIP = WarehouseInventory.Quantity02 ?? 0;
                                result.List[i].QuantityGAP = result.List[i].QuantityWIP - result.List[i].QuantityBegin;
                                //result.List[i].Quantity = 0;
                                //if (result.List[i].QuantityGAP < 0)
                                //{
                                //    result.List[i].Quantity = result.List[i].QuantityGAP;
                                //}
                            }
                        }
                        await _WarehouseRequestDetailRepository.UpdateRangeAsync(result.List);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseRequestDetail>> SyncWIPByParentID_Begin_EndToListAsync(BaseParameter<WarehouseRequestDetail> BaseParameter)
        {
            var result = new BaseResult<WarehouseRequestDetail>();
            result.List = new List<WarehouseRequestDetail>();
            if (BaseParameter.ParentID > 0)
            {
                BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;
                var ListProductionOrderOutputSchedule = new List<ProductionOrderOutputSchedule>();
                if (BaseParameter.ID > 0)
                {
                    ListProductionOrderOutputSchedule = await _ProductionOrderOutputScheduleRepository.GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID && o.ProductionOrderProductionPlanID == BaseParameter.ID && o.Begin != null && o.Begin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Begin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
                else
                {
                    ListProductionOrderOutputSchedule = await _ProductionOrderOutputScheduleRepository.GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.ParentID && o.Begin != null && o.Begin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Begin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
                if (ListProductionOrderOutputSchedule.Count > 0)
                {
                    var ListProductionOrderOutputScheduleID = ListProductionOrderOutputSchedule.Select(o => o.ID).Distinct().ToList();
                    var ListWarehouseRequest = await _WarehouseRequestRepository.GetByCondition(o => o.Active == true && o.IsManagerSupplier != true && ListProductionOrderOutputScheduleID.Contains(o.ProductionOrderOutputScheduleID ?? 0)).ToListAsync();
                    if (ListWarehouseRequest.Count > 0)
                    {
                        BaseParameter.CompanyID = ListWarehouseRequest[0].CompanyID ?? GlobalHelper.CompanyID;
                        var ListWarehouseRequestID = ListWarehouseRequest.Select(o => o.ID).Distinct().ToList();
                        result.List = await GetByCondition(o => o.Active == true && o.MaterialID > 0 && ListWarehouseRequestID.Contains(o.ParentID ?? 0)).ToListAsync();
                        if (result.List.Count > 0)
                        {
                            var ListID = result.List.Select(o => o.MaterialID ?? 0).Distinct().ToList();
                            var BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                            BaseParameterWarehouseInventory.CompanyID = BaseParameter.CompanyID;
                            BaseParameterWarehouseInventory.ListID = ListID;
                            await _WarehouseInventoryService.SyncWIP20261104ByCompanyID_ListIDAsync(BaseParameterWarehouseInventory);


                            var ListWarehouseInventory = await _WarehouseInventoryService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.ParentID == GlobalHelper.WarehouseInventoryCode && o.MaterialID > 0 && ListID.Contains(o.MaterialID ?? 0)).ToListAsync();
                            for (var i = 0; i < result.List.Count; i++)
                            {
                                result.List[i].QuantityBegin = result.List[i].Quantity;
                                result.List[i].QuantityStock = 0;
                                result.List[i].QuantityWIP = 0;
                                result.List[i].QuantityGAP = 0;
                                var WarehouseInventory = ListWarehouseInventory.Where(o => o.MaterialID == result.List[i].MaterialID).FirstOrDefault();
                                if (WarehouseInventory != null && WarehouseInventory.ID > 0)
                                {
                                    result.List[i].QuantityStock = WarehouseInventory.Quantity01 ?? 0;
                                    result.List[i].QuantityWIP = WarehouseInventory.Quantity02 ?? 0;
                                    result.List[i].QuantityGAP = result.List[i].QuantityWIP - result.List[i].QuantityBegin;
                                    //result.List[i].Quantity = 0;
                                    //if (result.List[i].QuantityGAP < 0)
                                    //{
                                    //    result.List[i].Quantity = result.List[i].QuantityGAP;
                                    //}
                                }
                            }
                            await _WarehouseRequestDetailRepository.UpdateRangeAsync(result.List);
                        }
                    }
                }
            }
            return result;
        }

    }
}

