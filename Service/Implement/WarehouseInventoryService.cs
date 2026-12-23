using Microsoft.IdentityModel.Tokens;

namespace Service.Implement
{
    public class WarehouseInventoryService : BaseService<WarehouseInventory, IWarehouseInventoryRepository>
    , IWarehouseInventoryService
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IWarehouseInventoryRepository _WarehouseInventoryRepository;
        private readonly IWarehouseInputRepository _WarehouseInputRepository;
        private readonly IWarehouseOutputRepository _WarehouseOutputRepository;
        private readonly IWarehouseInputDetailRepository _WarehouseInputDetailRepository;
        private readonly IWarehouseOutputDetailRepository _WarehouseOutputDetailRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IWarehouseOutputDetailBarcodeRepository _WarehouseOutputDetailBarcodeRepository;
        private readonly IInvoiceInputRepository _InvoiceInputRepository;
        private readonly IInvoiceInputDetailRepository _InvoiceInputDetailRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICompanyRepository _CompanyRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IProductionOrderRepository _ProductionOrderRepository;
        private readonly IProductionOrderProductionPlanRepository _ProductionOrderProductionPlanRepository;
        private readonly IProductionOrderOutputScheduleRepository _ProductionOrderOutputScheduleRepository;
        private readonly ITraceabilityHistoryRepository _TraceabilityHistoryRepository;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly ItdpdmtimRepository _tdpdmtimRepository;
        private readonly ItrackmtimRepository _trackmtimRepository;
        public WarehouseInventoryService(IWarehouseInventoryRepository WarehouseInventoryRepository
            , IWebHostEnvironment WebHostEnvironment
            , IWarehouseInputRepository warehouseInputRepository
            , IWarehouseOutputRepository warehouseOutputRepository
            , IWarehouseInputDetailRepository warehouseInputDetailRepository
            , IWarehouseOutputDetailRepository warehouseOutputDetailRepository
            , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository
            , IWarehouseOutputDetailBarcodeRepository WarehouseOutputDetailBarcodeRepository
            , IInvoiceInputRepository InvoiceInputRepository
            , IInvoiceInputDetailRepository InvoiceInputDetailRepository
            , ICategoryDepartmentRepository categoryDepartmentRepository
            , ICompanyRepository CompanyRepository
            , IMaterialRepository materialRepository
            , IProductionOrderRepository productionOrderRepository
            , IProductionOrderProductionPlanRepository ProductionOrderProductionPlanRepository
            , IProductionOrderOutputScheduleRepository ProductionOrderOutputScheduleRepository
            , ITraceabilityHistoryRepository TraceabilityHistoryRepository
            , IBOMRepository BOMRepository
            , IBOMDetailRepository BOMDetailRepository
            , ItdpdmtimRepository tdpdmtimRepository
            , ItrackmtimRepository trackmtimRepository

            ) : base(WarehouseInventoryRepository)
        {
            _WebHostEnvironment = WebHostEnvironment;
            _WarehouseInventoryRepository = WarehouseInventoryRepository;
            _WarehouseInputRepository = warehouseInputRepository;
            _WarehouseOutputRepository = warehouseOutputRepository;
            _WarehouseInputDetailRepository = warehouseInputDetailRepository;
            _WarehouseOutputDetailRepository = warehouseOutputDetailRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
            _WarehouseOutputDetailBarcodeRepository = WarehouseOutputDetailBarcodeRepository;
            _InvoiceInputRepository = InvoiceInputRepository;
            _InvoiceInputDetailRepository = InvoiceInputDetailRepository;
            _CategoryDepartmentRepository = categoryDepartmentRepository;
            _CompanyRepository = CompanyRepository;
            _MaterialRepository = materialRepository;
            _ProductionOrderRepository = productionOrderRepository;
            _ProductionOrderProductionPlanRepository = ProductionOrderProductionPlanRepository;
            _ProductionOrderOutputScheduleRepository = ProductionOrderOutputScheduleRepository;
            _TraceabilityHistoryRepository = TraceabilityHistoryRepository;
            _BOMRepository = BOMRepository;
            _BOMDetailRepository = BOMDetailRepository;
            _tdpdmtimRepository = tdpdmtimRepository;
            _trackmtimRepository = trackmtimRepository;
        }
        public override void Initialization(WarehouseInventory model)
        {
            BaseInitialization(model);

            if (model.ParentID > 0)
            {
                var Parent = _MaterialRepository.GetByID(model.ParentID.Value);
                model.ParentName = Parent.Name;
                model.Code = Parent.Code;
                model.FileName = model.FileName ?? Parent.CategoryLineName;
            }
            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                model.CategoryDepartmentName = CategoryDepartment.Name;
                model.CompanyID = CategoryDepartment.CompanyID;
            }
            model.CategoryDepartmentID = model.CategoryDepartmentID ?? 0;
            if (model.CompanyID == null || model.CompanyID == 0)
            {
                model.CompanyID = GlobalHelper.CompanyID;
            }
            model.QuantityInput01 = model.QuantityInput01 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput02 = model.QuantityInput02 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput03 = model.QuantityInput03 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput04 = model.QuantityInput04 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput05 = model.QuantityInput05 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput06 = model.QuantityInput06 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput07 = model.QuantityInput07 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput08 = model.QuantityInput08 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput09 = model.QuantityInput09 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput10 = model.QuantityInput10 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput11 = model.QuantityInput11 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput12 = model.QuantityInput12 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput13 = model.QuantityInput13 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput14 = model.QuantityInput14 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput15 = model.QuantityInput15 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput16 = model.QuantityInput16 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput17 = model.QuantityInput17 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput18 = model.QuantityInput18 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput19 = model.QuantityInput19 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput20 = model.QuantityInput20 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput21 = model.QuantityInput21 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput22 = model.QuantityInput22 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput23 = model.QuantityInput23 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput24 = model.QuantityInput24 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput25 = model.QuantityInput25 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput26 = model.QuantityInput26 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput27 = model.QuantityInput27 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput28 = model.QuantityInput28 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput29 = model.QuantityInput29 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput30 = model.QuantityInput30 ?? GlobalHelper.InitializationNumber;
            model.QuantityInput31 = model.QuantityInput31 ?? GlobalHelper.InitializationNumber;

            model.QuantityOutput01 = model.QuantityOutput01 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput02 = model.QuantityOutput02 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput03 = model.QuantityOutput03 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput04 = model.QuantityOutput04 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput05 = model.QuantityOutput05 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput06 = model.QuantityOutput06 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput07 = model.QuantityOutput07 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput08 = model.QuantityOutput08 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput09 = model.QuantityOutput09 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput10 = model.QuantityOutput10 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput11 = model.QuantityOutput11 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput12 = model.QuantityOutput12 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput13 = model.QuantityOutput13 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput14 = model.QuantityOutput14 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput15 = model.QuantityOutput15 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput16 = model.QuantityOutput16 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput17 = model.QuantityOutput17 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput18 = model.QuantityOutput18 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput19 = model.QuantityOutput19 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput20 = model.QuantityOutput20 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput21 = model.QuantityOutput21 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput22 = model.QuantityOutput22 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput23 = model.QuantityOutput23 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput24 = model.QuantityOutput24 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput25 = model.QuantityOutput25 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput26 = model.QuantityOutput26 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput27 = model.QuantityOutput27 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput28 = model.QuantityOutput28 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput29 = model.QuantityOutput29 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput30 = model.QuantityOutput30 ?? GlobalHelper.InitializationNumber;
            model.QuantityOutput31 = model.QuantityOutput31 ?? GlobalHelper.InitializationNumber;

            model.Quantity01 = model.QuantityInput01 - model.QuantityOutput01;
            model.Quantity02 = model.QuantityInput02 - model.QuantityOutput02;
            model.Quantity03 = model.QuantityInput03 - model.QuantityOutput03;
            model.Quantity04 = model.QuantityInput04 - model.QuantityOutput04;
            model.Quantity05 = model.QuantityInput05 - model.QuantityOutput05;
            model.Quantity06 = model.QuantityInput06 - model.QuantityOutput06;
            model.Quantity07 = model.QuantityInput07 - model.QuantityOutput07;
            model.Quantity08 = model.QuantityInput08 - model.QuantityOutput08;
            model.Quantity09 = model.QuantityInput09 - model.QuantityOutput09;
            model.Quantity10 = model.QuantityInput10 - model.QuantityOutput10;
            model.Quantity11 = model.QuantityInput11 - model.QuantityOutput11;
            model.Quantity12 = model.QuantityInput12 - model.QuantityOutput12;
            model.Quantity13 = model.QuantityInput13 - model.QuantityOutput13;
            model.Quantity14 = model.QuantityInput14 - model.QuantityOutput14;
            model.Quantity15 = model.QuantityInput15 - model.QuantityOutput15;
            model.Quantity16 = model.QuantityInput16 - model.QuantityOutput16;
            model.Quantity17 = model.QuantityInput17 - model.QuantityOutput17;
            model.Quantity18 = model.QuantityInput18 - model.QuantityOutput18;
            model.Quantity19 = model.QuantityInput19 - model.QuantityOutput19;
            model.Quantity20 = model.QuantityInput20 - model.QuantityOutput20;
            model.Quantity21 = model.QuantityInput21 - model.QuantityOutput21;
            model.Quantity22 = model.QuantityInput22 - model.QuantityOutput22;
            model.Quantity23 = model.QuantityInput23 - model.QuantityOutput23;
            model.Quantity24 = model.QuantityInput24 - model.QuantityOutput24;
            model.Quantity25 = model.QuantityInput25 - model.QuantityOutput25;
            model.Quantity26 = model.QuantityInput26 - model.QuantityOutput26;
            model.Quantity27 = model.QuantityInput27 - model.QuantityOutput27;
            model.Quantity28 = model.QuantityInput28 - model.QuantityOutput28;
            model.Quantity29 = model.QuantityInput29 - model.QuantityOutput29;
            model.Quantity30 = model.QuantityInput30 - model.QuantityOutput30;
            model.Quantity31 = model.QuantityInput31 - model.QuantityOutput31;

            model.QuantityBegin = model.QuantityBegin ?? 0;
            var Month = model.Month;
            var Year = model.Year;
            var WarehouseInventory = new WarehouseInventory();
            var ListWarehouseInventory = new List<WarehouseInventory>();
            bool IsQuantityBeginCheck = true;
            switch (model.Action)
            {
                case 2:
                    if (model.QuantityBegin == 0)
                    {
                        WarehouseInventory = _WarehouseInventoryRepository.GetByCondition(o => o.Year < Year && o.Action == model.Action && o.CategoryDepartmentID == model.CategoryDepartmentID && o.ParentID == model.ParentID).OrderByDescending(o => o.Year).FirstOrDefault();
                        if (WarehouseInventory != null && WarehouseInventory.ID > 0)
                        {
                            model.QuantityBegin = WarehouseInventory.QuantityEnd;
                        }
                        if (WarehouseInventory == null)
                        {
                            IsQuantityBeginCheck = false;
                        }
                    }
                    break;
                case 1:
                    if (model.QuantityBegin == 0)
                    {
                        WarehouseInventory = _WarehouseInventoryRepository.GetByCondition(o => ((o.Year < Year) || (o.Year == Year && o.Month < Month)) && o.Action == model.Action && o.CategoryDepartmentID == model.CategoryDepartmentID && o.ParentID == model.ParentID).OrderByDescending(o => o.Year).OrderByDescending(o => o.Month).FirstOrDefault();
                        if (WarehouseInventory != null && WarehouseInventory.ID > 0)
                        {
                            model.QuantityBegin = WarehouseInventory.QuantityEnd;
                        }
                        if (WarehouseInventory == null)
                        {
                            IsQuantityBeginCheck = false;
                        }
                    }
                    break;
                case 20:
                    if (model.QuantityBegin == 0)
                    {
                        WarehouseInventory = _WarehouseInventoryRepository.GetByCondition(o => o.Year < Year && o.Action == model.Action && o.CompanyID == model.CompanyID && o.ParentID == model.ParentID).OrderByDescending(o => o.Year).FirstOrDefault();
                        if (WarehouseInventory != null && WarehouseInventory.ID > 0)
                        {
                            model.QuantityBegin = WarehouseInventory.QuantityEnd;
                        }
                        if (WarehouseInventory == null)
                        {
                            IsQuantityBeginCheck = false;
                        }
                    }
                    break;
                case 10:
                    if (model.QuantityBegin == 0)
                    {
                        WarehouseInventory = _WarehouseInventoryRepository.GetByCondition(o => ((o.Year < Year) || (o.Year == Year && o.Month < Month)) && o.Month == Month && o.Action == model.Action && o.CompanyID == model.CompanyID && o.ParentID == model.ParentID).OrderByDescending(o => o.Year).OrderByDescending(o => o.Month).FirstOrDefault();
                        if (WarehouseInventory != null && WarehouseInventory.ID > 0)
                        {
                            model.QuantityBegin = WarehouseInventory.QuantityEnd;
                        }
                        if (WarehouseInventory == null)
                        {
                            IsQuantityBeginCheck = false;
                        }
                    }
                    break;
            }
            if (IsQuantityBeginCheck == false || model.Action == 3)
            {
                var ListWarehouseInput = _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.IsStock == true && o.CustomerID == model.CategoryDepartmentID).OrderBy(o => o.Date).ToList();
                if (ListWarehouseInput.Count > 0)
                {
                    var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).Distinct().ToList();
                    var ListWarehouseInputDetailBarcodeStock = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.MaterialID == model.ParentID && o.Active == true && o.IsStock == true && ListWarehouseInputID.Contains(o.ParentID ?? 0)).OrderBy(o => o.MaterialID).ToList();
                    if (ListWarehouseInputDetailBarcodeStock.Count > 0)
                    {
                        model.QuantityBegin = ListWarehouseInputDetailBarcodeStock.Sum(o => o.QuantitySNP);
                    }
                }
            }

            model.QuantityBegin01 = model.QuantityBegin;

            model.QuantityEnd01 = model.QuantityBegin01 + model.Quantity01;
            model.QuantityBegin02 = model.QuantityEnd01;
            model.QuantityEnd02 = model.QuantityBegin02 + model.Quantity02;
            model.QuantityBegin03 = model.QuantityEnd02;
            model.QuantityEnd03 = model.QuantityBegin03 + model.Quantity03;
            model.QuantityBegin04 = model.QuantityEnd03;
            model.QuantityEnd04 = model.QuantityBegin04 + model.Quantity04;
            model.QuantityBegin05 = model.QuantityEnd04;
            model.QuantityEnd05 = model.QuantityBegin05 + model.Quantity05;
            model.QuantityBegin06 = model.QuantityEnd05;
            model.QuantityEnd06 = model.QuantityBegin06 + model.Quantity06;
            model.QuantityBegin07 = model.QuantityEnd06;
            model.QuantityEnd07 = model.QuantityBegin07 + model.Quantity07;
            model.QuantityBegin08 = model.QuantityEnd07;
            model.QuantityEnd08 = model.QuantityBegin08 + model.Quantity08;
            model.QuantityBegin09 = model.QuantityEnd08;
            model.QuantityEnd09 = model.QuantityBegin09 + model.Quantity09;
            model.QuantityBegin10 = model.QuantityEnd09;
            model.QuantityEnd10 = model.QuantityBegin10 + model.Quantity10;
            model.QuantityBegin11 = model.QuantityEnd10;
            model.QuantityEnd11 = model.QuantityBegin11 + model.Quantity11;
            model.QuantityBegin12 = model.QuantityEnd11;
            model.QuantityEnd12 = model.QuantityBegin12 + model.Quantity12;
            model.QuantityBegin13 = model.QuantityEnd12;
            model.QuantityEnd13 = model.QuantityBegin13 + model.Quantity13;
            model.QuantityBegin14 = model.QuantityEnd13;
            model.QuantityEnd14 = model.QuantityBegin14 + model.Quantity14;
            model.QuantityBegin15 = model.QuantityEnd14;
            model.QuantityEnd15 = model.QuantityBegin15 + model.Quantity15;
            model.QuantityBegin16 = model.QuantityEnd15;
            model.QuantityEnd16 = model.QuantityBegin16 + model.Quantity16;
            model.QuantityBegin17 = model.QuantityEnd16;
            model.QuantityEnd17 = model.QuantityBegin17 + model.Quantity17;
            model.QuantityBegin18 = model.QuantityEnd17;
            model.QuantityEnd18 = model.QuantityBegin18 + model.Quantity18;
            model.QuantityBegin19 = model.QuantityEnd18;
            model.QuantityEnd19 = model.QuantityBegin19 + model.Quantity19;
            model.QuantityBegin20 = model.QuantityEnd19;
            model.QuantityEnd20 = model.QuantityBegin20 + model.Quantity20;
            model.QuantityBegin21 = model.QuantityEnd20;
            model.QuantityEnd21 = model.QuantityBegin21 + model.Quantity21;
            model.QuantityBegin22 = model.QuantityEnd21;
            model.QuantityEnd22 = model.QuantityBegin22 + model.Quantity22;
            model.QuantityBegin23 = model.QuantityEnd22;
            model.QuantityEnd23 = model.QuantityBegin23 + model.Quantity23;
            model.QuantityBegin24 = model.QuantityEnd23;
            model.QuantityEnd24 = model.QuantityBegin24 + model.Quantity24;
            model.QuantityBegin25 = model.QuantityEnd24;
            model.QuantityEnd25 = model.QuantityBegin25 + model.Quantity25;
            model.QuantityBegin26 = model.QuantityEnd25;
            model.QuantityEnd26 = model.QuantityBegin26 + model.Quantity26;
            model.QuantityBegin27 = model.QuantityEnd26;
            model.QuantityEnd27 = model.QuantityBegin27 + model.Quantity27;
            model.QuantityBegin28 = model.QuantityEnd27;
            model.QuantityEnd28 = model.QuantityBegin28 + model.Quantity28;
            model.QuantityBegin29 = model.QuantityEnd28;
            model.QuantityEnd29 = model.QuantityBegin29 + model.Quantity29;
            model.QuantityBegin30 = model.QuantityEnd29;
            model.QuantityEnd30 = model.QuantityBegin30 + model.Quantity30;
            model.QuantityBegin31 = model.QuantityEnd30;
            model.QuantityEnd31 = model.QuantityBegin31 + model.Quantity31;

            model.QuantityInput00 = model.QuantityInput01 + model.QuantityInput02 + model.QuantityInput03 + model.QuantityInput04
                + model.QuantityInput05 + model.QuantityInput06 + model.QuantityInput07 + model.QuantityInput08
                + model.QuantityInput09 + model.QuantityInput10 + model.QuantityInput11 + model.QuantityInput12
                + model.QuantityInput13 + model.QuantityInput14 + model.QuantityInput15 + model.QuantityInput16
                + model.QuantityInput17 + model.QuantityInput18 + model.QuantityInput19 + model.QuantityInput20
                + model.QuantityInput21 + model.QuantityInput22 + model.QuantityInput23 + model.QuantityInput24
                + model.QuantityInput25 + model.QuantityInput26 + model.QuantityInput27 + model.QuantityInput28
                + model.QuantityInput29 + model.QuantityInput30 + model.QuantityInput31;

            model.QuantityOutput00 = model.QuantityOutput01 + model.QuantityOutput02 + model.QuantityOutput03 + model.QuantityOutput04 +
                model.QuantityOutput05 + model.QuantityOutput06 + model.QuantityOutput07 + model.QuantityOutput08 +
                model.QuantityOutput09 + model.QuantityOutput10 + model.QuantityOutput11 + model.QuantityOutput12 +
                model.QuantityOutput13 + model.QuantityOutput14 + model.QuantityOutput15 + model.QuantityOutput16 +
                model.QuantityOutput17 + model.QuantityOutput18 + model.QuantityOutput19 + model.QuantityOutput20 +
                model.QuantityOutput21 + model.QuantityOutput22 + model.QuantityOutput23 + model.QuantityOutput24 +
                model.QuantityOutput25 + model.QuantityOutput26 + model.QuantityOutput27 + model.QuantityOutput28 +
                model.QuantityOutput29 + model.QuantityOutput30 + model.QuantityOutput31;


            model.Quantity00 = model.QuantityInput00 - model.QuantityOutput00;

            model.QuantityStock = model.QuantityStock ?? 0;
            if (model.QuantityStock > 0)
            {
                model.QuantityEnd = model.QuantityStock + model.Quantity00;
            }
            else
            {
                model.QuantityEnd = model.QuantityBegin + model.Quantity00;
            }
            model.Action = model.Action ?? 1;
        }
        public override async Task<BaseResult<WarehouseInventory>> SaveAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            //Initialization(BaseParameter.BaseModel);
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                var ModelCheck = new WarehouseInventory();
                var List = await GetByCondition(o => o.Action == BaseParameter.BaseModel.Action && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.ParentID == BaseParameter.BaseModel.ParentID && o.Year == BaseParameter.BaseModel.Year && o.Month == BaseParameter.BaseModel.Month).OrderByDescending(o => o.UpdateDate).ToListAsync();
                if (List.Count > 0)
                {
                    ModelCheck = List[0];
                    for (int i = 1; i < List.Count; i++)
                    {
                        await _WarehouseInventoryRepository.RemoveAsync(List[i].ID);
                    }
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
                if (result.BaseModel.ID > 0)
                {
                    try
                    {
                        BaseParameter.BaseModel = result.BaseModel;
                        result = await SyncAsync(BaseParameter);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            //await SyncYear_MonthAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncYear_MonthAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter != null)
            {
                if (BaseParameter.BaseModel != null)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        if (BaseParameter.BaseModel.Active == true)
                        {
                            var WarehouseInventory = new WarehouseInventory();
                            var List = new List<WarehouseInventory>();
                            switch (BaseParameter.BaseModel.Action)
                            {
                                case 1:
                                    WarehouseInventory = await GetByCondition(o => o.Action == 2 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.Year == BaseParameter.BaseModel.Year).FirstOrDefaultAsync();
                                    if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                    {
                                        WarehouseInventory = new WarehouseInventory();
                                    }
                                    WarehouseInventory = new WarehouseInventory();
                                    WarehouseInventory.ParentID = BaseParameter.BaseModel.ParentID;
                                    WarehouseInventory.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    WarehouseInventory.CategoryDepartmentID = BaseParameter.BaseModel.CategoryDepartmentID;
                                    WarehouseInventory.Action = 2;
                                    WarehouseInventory.Active = true;
                                    WarehouseInventory.Year = BaseParameter.BaseModel.Year;
                                    WarehouseInventory.Month = GlobalHelper.InitializationNumber;
                                    WarehouseInventory.Day = GlobalHelper.InitializationNumber;

                                    List = await GetByCondition(o => o.Action == 1 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.Year == BaseParameter.BaseModel.Year && o.Month == BaseParameter.BaseModel.Month).ToListAsync();
                                    WarehouseInventory.QuantityInput00 = List.Sum(x => x.QuantityInput00);
                                    WarehouseInventory.QuantityOutput00 = List.Sum(x => x.QuantityOutput00);
                                    WarehouseInventory.FileName = string.Join(" | ", List.Select(o => o.FileName).Distinct().ToList());
                                    switch (BaseParameter.BaseModel.Month)
                                    {
                                        case 1:
                                            WarehouseInventory.QuantityInput01 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput01 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2:
                                            WarehouseInventory.QuantityInput02 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput02 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 3:
                                            WarehouseInventory.QuantityInput03 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput03 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 4:
                                            WarehouseInventory.QuantityInput04 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput04 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 5:
                                            WarehouseInventory.QuantityInput05 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput05 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 6:
                                            WarehouseInventory.QuantityInput06 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput06 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 7:
                                            WarehouseInventory.QuantityInput07 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput07 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 8:
                                            WarehouseInventory.QuantityInput08 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput08 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 9:
                                            WarehouseInventory.QuantityInput09 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput09 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 10:
                                            WarehouseInventory.QuantityInput10 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput10 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 11:
                                            WarehouseInventory.QuantityInput11 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput11 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 12:
                                            WarehouseInventory.QuantityInput12 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput12 = WarehouseInventory.QuantityOutput00;
                                            break;
                                    }
                                    BaseParameter.BaseModel = WarehouseInventory;
                                    await SaveAsync(BaseParameter);
                                    break;
                                case 2:
                                    WarehouseInventory = await GetByCondition(o => o.Action == 3 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID).FirstOrDefaultAsync();
                                    if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                    {
                                        WarehouseInventory = new WarehouseInventory();
                                    }
                                    WarehouseInventory = new WarehouseInventory();
                                    WarehouseInventory.ParentID = BaseParameter.BaseModel.ParentID;
                                    WarehouseInventory.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    WarehouseInventory.CategoryDepartmentID = BaseParameter.BaseModel.CategoryDepartmentID;
                                    WarehouseInventory.Action = 3;
                                    WarehouseInventory.Active = true;
                                    WarehouseInventory.Year = GlobalHelper.InitializationNumber;
                                    WarehouseInventory.Month = GlobalHelper.InitializationNumber;
                                    WarehouseInventory.Day = GlobalHelper.InitializationNumber;

                                    List = await GetByCondition(o => o.Action == 2 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.Year == BaseParameter.BaseModel.Year).ToListAsync();
                                    WarehouseInventory.QuantityInput00 = List.Sum(x => x.QuantityInput00);
                                    WarehouseInventory.QuantityOutput00 = List.Sum(x => x.QuantityOutput00);
                                    WarehouseInventory.FileName = string.Join(" | ", List.Select(o => o.FileName).Distinct().ToList());
                                    switch (BaseParameter.BaseModel.Year)
                                    {
                                        case 2026:
                                            WarehouseInventory.QuantityInput01 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput01 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2027:
                                            WarehouseInventory.QuantityInput02 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput02 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2028:
                                            WarehouseInventory.QuantityInput03 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput03 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2029:
                                            WarehouseInventory.QuantityInput04 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput04 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2030:
                                            WarehouseInventory.QuantityInput05 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput05 = WarehouseInventory.QuantityOutput00;
                                            break;
                                    }
                                    BaseParameter.BaseModel = WarehouseInventory;
                                    await SaveAsync(BaseParameter);
                                    break;
                                case 10:
                                    WarehouseInventory = await GetByCondition(o => o.Action == 20 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CompanyID == BaseParameter.BaseModel.CompanyID && o.Year == BaseParameter.BaseModel.Year).FirstOrDefaultAsync();
                                    if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                    {
                                        WarehouseInventory = new WarehouseInventory();
                                    }
                                    WarehouseInventory = new WarehouseInventory();
                                    WarehouseInventory.ParentID = BaseParameter.BaseModel.ParentID;
                                    WarehouseInventory.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    WarehouseInventory.Action = 2;
                                    WarehouseInventory.Active = true;
                                    WarehouseInventory.Year = BaseParameter.BaseModel.Year;
                                    WarehouseInventory.Month = GlobalHelper.InitializationNumber;
                                    WarehouseInventory.Day = GlobalHelper.InitializationNumber;

                                    List = await GetByCondition(o => o.Action == 10 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CompanyID == BaseParameter.BaseModel.CompanyID && o.Year == BaseParameter.BaseModel.Year && o.Month == BaseParameter.BaseModel.Month).ToListAsync();
                                    WarehouseInventory.QuantityInput00 = List.Sum(x => x.QuantityInput00);
                                    WarehouseInventory.QuantityOutput00 = List.Sum(x => x.QuantityOutput00);
                                    WarehouseInventory.FileName = string.Join(" | ", List.Select(o => o.FileName).Distinct().ToList());
                                    switch (BaseParameter.BaseModel.Month)
                                    {
                                        case 1:
                                            WarehouseInventory.QuantityInput01 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput01 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2:
                                            WarehouseInventory.QuantityInput02 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput02 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 3:
                                            WarehouseInventory.QuantityInput03 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput03 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 4:
                                            WarehouseInventory.QuantityInput04 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput04 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 5:
                                            WarehouseInventory.QuantityInput05 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput05 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 6:
                                            WarehouseInventory.QuantityInput06 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput06 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 7:
                                            WarehouseInventory.QuantityInput07 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput07 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 8:
                                            WarehouseInventory.QuantityInput08 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput08 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 9:
                                            WarehouseInventory.QuantityInput09 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput09 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 10:
                                            WarehouseInventory.QuantityInput10 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput10 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 11:
                                            WarehouseInventory.QuantityInput11 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput11 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 12:
                                            WarehouseInventory.QuantityInput12 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput12 = WarehouseInventory.QuantityOutput00;
                                            break;
                                    }
                                    BaseParameter.BaseModel = WarehouseInventory;
                                    await SaveAsync(BaseParameter);
                                    break;
                                case 20:
                                    WarehouseInventory = await GetByCondition(o => o.Action == 30 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CompanyID == BaseParameter.BaseModel.CompanyID).FirstOrDefaultAsync();
                                    if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                    {
                                        WarehouseInventory = new WarehouseInventory();
                                    }
                                    WarehouseInventory = new WarehouseInventory();
                                    WarehouseInventory.ParentID = BaseParameter.BaseModel.ParentID;
                                    WarehouseInventory.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    WarehouseInventory.Action = 30;
                                    WarehouseInventory.Active = true;
                                    WarehouseInventory.Year = GlobalHelper.InitializationNumber;
                                    WarehouseInventory.Month = GlobalHelper.InitializationNumber;
                                    WarehouseInventory.Day = GlobalHelper.InitializationNumber;

                                    List = await GetByCondition(o => o.Action == 20 && o.ParentID == BaseParameter.BaseModel.ParentID && o.CompanyID == BaseParameter.BaseModel.CompanyID && o.Year == BaseParameter.BaseModel.Year).ToListAsync();
                                    WarehouseInventory.QuantityInput00 = List.Sum(x => x.QuantityInput00);
                                    WarehouseInventory.QuantityOutput00 = List.Sum(x => x.QuantityOutput00);
                                    WarehouseInventory.FileName = string.Join(" | ", List.Select(o => o.FileName).Distinct().ToList());
                                    switch (BaseParameter.BaseModel.Year)
                                    {
                                        case 2026:
                                            WarehouseInventory.QuantityInput01 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput01 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2027:
                                            WarehouseInventory.QuantityInput02 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput02 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2028:
                                            WarehouseInventory.QuantityInput03 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput03 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2029:
                                            WarehouseInventory.QuantityInput04 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput04 = WarehouseInventory.QuantityOutput00;
                                            break;
                                        case 2030:
                                            WarehouseInventory.QuantityInput05 = WarehouseInventory.QuantityInput00;
                                            WarehouseInventory.QuantityOutput05 = WarehouseInventory.QuantityOutput00;
                                            break;
                                    }
                                    BaseParameter.BaseModel = WarehouseInventory;
                                    await SaveAsync(BaseParameter);
                                    break;
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncByWarehouseInputDetailBarcodeAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter != null)
            {
                if (BaseParameter.ID > 0)
                {
                    var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByIDAsync(BaseParameter.ID);
                    if (WarehouseInputDetailBarcode != null)
                    {
                        if (WarehouseInputDetailBarcode.ID > 0)
                        {
                            if (WarehouseInputDetailBarcode.ParentID > 0)
                            {
                                if (WarehouseInputDetailBarcode.MaterialID > 0)
                                {
                                    if (WarehouseInputDetailBarcode.DateScan != null)
                                    {
                                        var WarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.ID == WarehouseInputDetailBarcode.ParentID.Value && o.Active == true && o.CustomerID > 0).FirstOrDefaultAsync();
                                        if (WarehouseInput != null && WarehouseInput.ID > 0 && WarehouseInput.Active == true && WarehouseInput.CustomerID > 0)
                                        {
                                            var WarehouseInventory = new WarehouseInventory();
                                            WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                            WarehouseInventory.CategoryDepartmentID = WarehouseInput.CustomerID;
                                            WarehouseInventory.CompanyID = WarehouseInput.CompanyID;
                                            WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                            WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                            WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                            WarehouseInventory.QuantityInput00 = 0;
                                            WarehouseInventory.Active = true;
                                            WarehouseInventory.Action = 1;

                                            WarehouseInventory = await GetByCondition(o => o.Action == WarehouseInventory.Action && o.CategoryDepartmentID == WarehouseInventory.CategoryDepartmentID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                            if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                            {
                                                WarehouseInventory = new WarehouseInventory();
                                            }

                                            WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                            WarehouseInventory.CategoryDepartmentID = WarehouseInput.CustomerID;
                                            WarehouseInventory.CompanyID = WarehouseInput.CompanyID;
                                            WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                            WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                            WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                            WarehouseInventory.QuantityInput00 = 0;
                                            WarehouseInventory.Active = true;
                                            WarehouseInventory.Action = 1;

                                            var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == WarehouseInventory.CategoryDepartmentID && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.DateScan != null && o.DateScan.Value.Month == WarehouseInputDetailBarcode.DateScan.Value.Month).ToListAsync();
                                            if (ListWarehouseInputDetailBarcode.Count > 0)
                                            {
                                                WarehouseInventory.QuantityInput01 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput02 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput03 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput04 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput05 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput06 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput07 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput08 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput09 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput10 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput11 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput12 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput13 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput14 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput15 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput16 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput17 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput18 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 18).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput19 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput20 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput21 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput22 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput23 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput24 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput25 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput26 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput27 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput28 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput29 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput30 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput31 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.Quantity);
                                            }

                                            var BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                                            BaseParameterWarehouseInventory.BaseModel = WarehouseInventory;
                                            await SaveAsync(BaseParameterWarehouseInventory);

                                            //await SaveFromSyncAsync(WarehouseInventory);

                                            //if (WarehouseInput.InvoiceInputID > 0 && WarehouseInput.CustomerID > 0)
                                            //{
                                            //    var CategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.ID == WarehouseInput.CustomerID.Value && o.IsSync == true).FirstOrDefaultAsync();
                                            //    if (CategoryDepartment != null && CategoryDepartment.ID > 0)
                                            //    {
                                            //        var InvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.ID == WarehouseInput.InvoiceInputID.Value && o.Active == true).FirstOrDefaultAsync();
                                            //        if (InvoiceInput != null && InvoiceInput.ID > 0 && InvoiceInput.Active == true)
                                            //        {
                                            //            WarehouseInventory = new WarehouseInventory();
                                            //            WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                            //            WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                            //            WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                            //            WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                            //            WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                            //            WarehouseInventory.QuantityInput00 = 0;
                                            //            WarehouseInventory.Active = true;
                                            //            WarehouseInventory.Action = 10;

                                            //            WarehouseInventory = await GetByCondition(o => o.Action == WarehouseInventory.Action && o.CompanyID == WarehouseInventory.CompanyID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                            //            if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                            //            {
                                            //                WarehouseInventory = new WarehouseInventory();
                                            //            }

                                            //            WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                            //            WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                            //            WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                            //            WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                            //            WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                            //            WarehouseInventory.QuantityInput00 = 0;
                                            //            WarehouseInventory.Active = true;
                                            //            WarehouseInventory.Action = 10;

                                            //            var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.SupplierID == WarehouseInventory.CompanyID).ToListAsync();
                                            //            if (ListInvoiceInput.Count > 0)
                                            //            {
                                            //                var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).ToList();
                                            //                ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.InvoiceInputID > 0 && ListInvoiceInputID.Contains(o.InvoiceInputID.Value)).ToListAsync();
                                            //                if (ListWarehouseInput.Count > 0)
                                            //                {
                                            //                    var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
                                            //                    var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID.Value) && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.DateScan != null && o.DateScan.Value.Date == WarehouseInputDetailBarcode.DateScan.Value.Date).ToListAsync();
                                            //                    if (ListWarehouseInputDetailBarcode.Count > 0)
                                            //                    {
                                            //                        WarehouseInventory.QuantityInput00 = ListWarehouseInputDetailBarcode.Sum(x => x.Quantity);
                                            //                    }
                                            //                }
                                            //            }
                                            //            await SaveFromSyncAsync(WarehouseInventory);
                                            //        }
                                            //    }
                                            //}
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncByWarehouseInputDetailBarcodeFromBaseParameterAsync(BaseParameter<WarehouseInputDetailBarcode> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter != null)
            {
                var WarehouseInputDetailBarcode = BaseParameter.BaseModel;
                if (WarehouseInputDetailBarcode != null)
                {
                    if (WarehouseInputDetailBarcode.ID > 0)
                    {
                        if (WarehouseInputDetailBarcode.ParentID > 0)
                        {
                            if (WarehouseInputDetailBarcode.MaterialID > 0)
                            {
                                if (WarehouseInputDetailBarcode.DateScan != null)
                                {
                                    var WarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.ID == WarehouseInputDetailBarcode.ParentID.Value && o.Active == true && o.CustomerID > 0).FirstOrDefaultAsync();
                                    if (WarehouseInput != null && WarehouseInput.ID > 0 && WarehouseInput.Active == true && WarehouseInput.CustomerID > 0)
                                    {
                                        var WarehouseInventory = new WarehouseInventory();
                                        WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                        WarehouseInventory.CategoryDepartmentID = WarehouseInput.CustomerID;
                                        WarehouseInventory.CompanyID = WarehouseInput.CompanyID;
                                        WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                        WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                        WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                        WarehouseInventory.QuantityInput00 = 0;
                                        WarehouseInventory.Active = true;
                                        WarehouseInventory.Action = 1;

                                        WarehouseInventory = await GetByCondition(o => o.Action == WarehouseInventory.Action && o.CategoryDepartmentID == WarehouseInventory.CategoryDepartmentID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                        if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                        {
                                            WarehouseInventory = new WarehouseInventory();
                                        }

                                        WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                        WarehouseInventory.CategoryDepartmentID = WarehouseInput.CustomerID;
                                        WarehouseInventory.CompanyID = WarehouseInput.CompanyID;
                                        WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                        WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                        WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                        WarehouseInventory.QuantityInput00 = 0;
                                        WarehouseInventory.Active = true;
                                        WarehouseInventory.Action = 1;

                                        var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.CustomerID == WarehouseInventory.CategoryDepartmentID).ToListAsync();
                                        if (ListWarehouseInput.Count > 0)
                                        {
                                            var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
                                            var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID.Value) && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.DateScan != null && o.DateScan.Value.Date == WarehouseInputDetailBarcode.DateScan.Value.Date).ToListAsync();
                                            if (ListWarehouseInputDetailBarcode.Count > 0)
                                            {
                                                WarehouseInventory.QuantityInput01 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput02 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput03 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput04 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput05 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput06 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput07 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput08 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput09 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput10 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput11 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput12 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput13 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput14 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput15 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput16 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput17 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput18 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 18).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput19 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput20 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput21 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput22 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput23 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput24 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput25 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput26 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput27 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput28 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput29 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput30 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityInput31 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.Quantity);
                                            }
                                        }
                                        var BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                                        BaseParameterWarehouseInventory.BaseModel = WarehouseInventory;
                                        await SaveAsync(BaseParameterWarehouseInventory);

                                        //if (WarehouseInput.InvoiceInputID > 0 && WarehouseInput.CustomerID > 0)
                                        //{
                                        //    var CategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.ID == WarehouseInput.CustomerID.Value && o.IsSync == true).FirstOrDefaultAsync();
                                        //    if (CategoryDepartment != null && CategoryDepartment.ID > 0)
                                        //    {
                                        //        var InvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.ID == WarehouseInput.InvoiceInputID.Value && o.Active == true).FirstOrDefaultAsync();
                                        //        if (InvoiceInput != null && InvoiceInput.ID > 0 && InvoiceInput.Active == true)
                                        //        {
                                        //            WarehouseInventory = new WarehouseInventory();
                                        //            WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                        //            WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                        //            WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                        //            WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                        //            WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                        //            WarehouseInventory.QuantityInput00 = 0;
                                        //            WarehouseInventory.Active = true;
                                        //            WarehouseInventory.Action = 10;

                                        //            WarehouseInventory = await GetByCondition(o => o.Action == WarehouseInventory.Action && o.CompanyID == WarehouseInventory.CompanyID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                        //            if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                        //            {
                                        //                WarehouseInventory = new WarehouseInventory();
                                        //            }

                                        //            WarehouseInventory.ParentID = WarehouseInputDetailBarcode.MaterialID;
                                        //            WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                        //            WarehouseInventory.Year = WarehouseInputDetailBarcode.DateScan.Value.Year;
                                        //            WarehouseInventory.Month = WarehouseInputDetailBarcode.DateScan.Value.Month;
                                        //            WarehouseInventory.Day = WarehouseInputDetailBarcode.DateScan.Value.Day;
                                        //            WarehouseInventory.QuantityInput00 = 0;
                                        //            WarehouseInventory.Active = true;
                                        //            WarehouseInventory.Action = 10;

                                        //            var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.SupplierID == WarehouseInventory.CompanyID).ToListAsync();
                                        //            if (ListInvoiceInput.Count > 0)
                                        //            {
                                        //                var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).ToList();
                                        //                ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.InvoiceInputID > 0 && ListInvoiceInputID.Contains(o.InvoiceInputID.Value)).ToListAsync();
                                        //                if (ListWarehouseInput.Count > 0)
                                        //                {
                                        //                    var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
                                        //                    var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID.Value) && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.DateScan != null && o.DateScan.Value.Date == WarehouseInputDetailBarcode.DateScan.Value.Date).ToListAsync();
                                        //                    if (ListWarehouseInputDetailBarcode.Count > 0)
                                        //                    {
                                        //                        WarehouseInventory.QuantityInput00 = ListWarehouseInputDetailBarcode.Sum(x => x.Quantity);
                                        //                    }
                                        //                }
                                        //            }
                                        //            await SaveFromSyncAsync(WarehouseInventory);
                                        //        }
                                        //    }
                                        //}
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncByWarehouseOutputDetailBarcodeAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter != null)
            {
                if (BaseParameter.ID > 0)
                {
                    var WarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByIDAsync(BaseParameter.ID);
                    if (WarehouseOutputDetailBarcode != null)
                    {
                        if (WarehouseOutputDetailBarcode.ID > 0)
                        {
                            if (WarehouseOutputDetailBarcode.ParentID > 0)
                            {
                                if (WarehouseOutputDetailBarcode.MaterialID > 0)
                                {
                                    if (WarehouseOutputDetailBarcode.UpdateDate != null)
                                    {
                                        var WarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.ID == WarehouseOutputDetailBarcode.ParentID.Value && o.Active == true && o.SupplierID > 0).FirstOrDefaultAsync();
                                        if (WarehouseOutput != null && WarehouseOutput.ID > 0 && WarehouseOutput.Active == true && WarehouseOutput.SupplierID > 0)
                                        {
                                            var WarehouseInventory = new WarehouseInventory();
                                            WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                            WarehouseInventory.CategoryDepartmentID = WarehouseOutput.SupplierID;
                                            WarehouseInventory.CompanyID = WarehouseOutput.CompanyID;
                                            WarehouseInventory.Year = WarehouseOutputDetailBarcode.UpdateDate.Value.Year;
                                            WarehouseInventory.Month = WarehouseOutputDetailBarcode.UpdateDate.Value.Month;
                                            WarehouseInventory.Day = WarehouseOutputDetailBarcode.UpdateDate.Value.Day;
                                            WarehouseInventory.QuantityOutput00 = 0;
                                            WarehouseInventory.Active = true;
                                            WarehouseInventory.Action = 1;

                                            WarehouseInventory = await GetByCondition(o => o.Action == 1 && o.CategoryDepartmentID == WarehouseInventory.CategoryDepartmentID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                            if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                            {
                                                WarehouseInventory = new WarehouseInventory();
                                            }
                                            WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                            WarehouseInventory.CategoryDepartmentID = WarehouseOutput.SupplierID;
                                            WarehouseInventory.Year = WarehouseOutputDetailBarcode.UpdateDate.Value.Year;
                                            WarehouseInventory.Month = WarehouseOutputDetailBarcode.UpdateDate.Value.Month;
                                            WarehouseInventory.Day = WarehouseOutputDetailBarcode.UpdateDate.Value.Day;
                                            WarehouseInventory.QuantityOutput00 = 0;
                                            WarehouseInventory.Active = true;
                                            WarehouseInventory.Action = 1;

                                            var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == WarehouseInventory.CategoryDepartmentID && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.UpdateDate != null && o.UpdateDate.Value.Date == WarehouseOutputDetailBarcode.UpdateDate.Value.Date).ToListAsync();
                                            if (ListWarehouseOutputDetailBarcode.Count > 0)
                                            {
                                                WarehouseInventory.QuantityOutput01 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 1).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput02 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 2).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput03 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 3).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput04 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 4).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput05 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 5).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput06 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 6).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput07 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 7).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput08 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 8).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput09 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 9).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput10 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 10).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput11 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 11).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput12 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 12).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput13 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 13).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput14 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 14).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput15 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 15).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput16 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 16).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput17 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 17).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput18 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 18).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput19 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 19).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput20 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 20).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput21 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 21).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput22 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 22).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput23 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 23).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput24 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 24).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput25 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 25).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput26 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 26).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput27 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 27).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput28 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 28).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput29 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 29).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput30 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 30).ToList().Sum(o => o.Quantity);
                                                WarehouseInventory.QuantityOutput31 = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Day == 31).ToList().Sum(o => o.Quantity);
                                            }

                                            var BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                                            BaseParameterWarehouseInventory.BaseModel = WarehouseInventory;
                                            await SaveAsync(BaseParameterWarehouseInventory);

                                            //if (WarehouseOutput.SupplierID > 0)
                                            //{
                                            //    var CategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.ID == WarehouseOutput.SupplierID.Value && o.IsSync == true).FirstOrDefaultAsync();
                                            //    if (CategoryDepartment != null && CategoryDepartment.ID > 0)
                                            //    {
                                            //        var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.CustomerID == WarehouseOutput.SupplierID && o.Active == true && o.InvoiceInputID > 0).ToListAsync();
                                            //        if (ListWarehouseInput.Count > 0)
                                            //        {
                                            //            var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
                                            //            var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID.Value) && o.Barcode == WarehouseOutputDetailBarcode.Barcode && o.Active == true).FirstOrDefaultAsync();
                                            //            if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0 && WarehouseInputDetailBarcode.ParentID > 0)
                                            //            {
                                            //                var WarehouseInput = ListWarehouseInput.Where(o => o.ID == WarehouseInputDetailBarcode.ParentID.Value).FirstOrDefault();
                                            //                if (WarehouseInput != null && WarehouseInput.ID > 0 && WarehouseInput.InvoiceInputID > 0)
                                            //                {
                                            //                    var InvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.ID == WarehouseInput.InvoiceInputID.Value && o.Active == true).FirstOrDefaultAsync();
                                            //                    if (InvoiceInput != null && InvoiceInput.ID > 0 && InvoiceInput.Active == true)
                                            //                    {
                                            //                        WarehouseInventory = new WarehouseInventory();
                                            //                        WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                            //                        WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                            //                        WarehouseInventory.Year = WarehouseOutputDetailBarcode.DateScan.Value.Year;
                                            //                        WarehouseInventory.Month = WarehouseOutputDetailBarcode.DateScan.Value.Month;
                                            //                        WarehouseInventory.Day = WarehouseOutputDetailBarcode.DateScan.Value.Day;
                                            //                        WarehouseInventory.QuantityOutput00 = 0;
                                            //                        WarehouseInventory.Active = true;
                                            //                        WarehouseInventory.Action = 10;

                                            //                        WarehouseInventory = await GetByCondition(o => o.Action == 10 && o.CompanyID == WarehouseInventory.CompanyID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                            //                        if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                            //                        {
                                            //                            WarehouseInventory = new WarehouseInventory();
                                            //                        }
                                            //                        WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                            //                        WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                            //                        WarehouseInventory.Year = WarehouseOutputDetailBarcode.DateScan.Value.Year;
                                            //                        WarehouseInventory.Month = WarehouseOutputDetailBarcode.DateScan.Value.Month;
                                            //                        WarehouseInventory.Day = WarehouseOutputDetailBarcode.DateScan.Value.Day;
                                            //                        WarehouseInventory.QuantityOutput00 = 0;
                                            //                        WarehouseInventory.Active = true;
                                            //                        WarehouseInventory.Action = 10;

                                            //                        var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.Active == true && o.SupplierID == WarehouseInventory.CompanyID).ToListAsync();
                                            //                        if (ListProductionOrder.Count > 0)
                                            //                        {
                                            //                            var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).ToList();
                                            //                            ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListProductionOrderID.Contains(o.ParentID.Value)).OrderBy(o => o.Date).ToListAsync();
                                            //                            if (ListWarehouseOutput.Count > 0)
                                            //                            {
                                            //                                var ListWarehouseOutputID = ListWarehouseOutput.Select(x => x.ID).ToList();
                                            //                                var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID != null && ListWarehouseOutputID.Contains(o.ParentID.Value) && o.Active == true && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.DateScan != null && o.DateScan.Value.Date == WarehouseOutputDetailBarcode.DateScan.Value.Date).OrderBy(o => o.DateScan).ToListAsync();
                                            //                                if (ListWarehouseOutputDetailBarcode.Count > 0)
                                            //                                {
                                            //                                    WarehouseInventory.QuantityOutput00 = ListWarehouseOutputDetailBarcode.Sum(x => x.Quantity);
                                            //                                }
                                            //                            }
                                            //                        }

                                            //                        await SaveFromSyncAsync(WarehouseInventory);
                                            //                    }
                                            //                }
                                            //            }
                                            //        }
                                            //    }
                                            //}
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncByWarehouseOutputDetailBarcodeFromBaseParameterAsync(BaseParameter<WarehouseOutputDetailBarcode> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter != null)
            {
                var WarehouseOutputDetailBarcode = BaseParameter.BaseModel;
                if (WarehouseOutputDetailBarcode != null)
                {
                    if (WarehouseOutputDetailBarcode.ID > 0)
                    {
                        if (WarehouseOutputDetailBarcode.ParentID > 0)
                        {
                            if (WarehouseOutputDetailBarcode.DateScan != null)
                            {
                                var WarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.ID == WarehouseOutputDetailBarcode.ParentID.Value && o.Active == true && o.SupplierID > 0).FirstOrDefaultAsync();
                                if (WarehouseOutput != null && WarehouseOutput.ID > 0 && WarehouseOutput.Active == true && WarehouseOutput.SupplierID > 0)
                                {
                                    var WarehouseInventory = new WarehouseInventory();
                                    WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                    WarehouseInventory.CategoryDepartmentID = WarehouseOutput.SupplierID;
                                    WarehouseInventory.Year = WarehouseOutputDetailBarcode.DateScan.Value.Year;
                                    WarehouseInventory.Month = WarehouseOutputDetailBarcode.DateScan.Value.Month;
                                    WarehouseInventory.Day = WarehouseOutputDetailBarcode.DateScan.Value.Day;
                                    WarehouseInventory.QuantityOutput00 = 0;
                                    WarehouseInventory.Active = true;
                                    WarehouseInventory.Action = 1;

                                    WarehouseInventory = await GetByCondition(o => o.Action == 1 && o.CategoryDepartmentID == WarehouseInventory.CategoryDepartmentID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                    if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                    {
                                        WarehouseInventory = new WarehouseInventory();
                                    }
                                    WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                    WarehouseInventory.CategoryDepartmentID = WarehouseOutput.SupplierID;
                                    WarehouseInventory.Year = WarehouseOutputDetailBarcode.DateScan.Value.Year;
                                    WarehouseInventory.Month = WarehouseOutputDetailBarcode.DateScan.Value.Month;
                                    WarehouseInventory.Day = WarehouseOutputDetailBarcode.DateScan.Value.Day;
                                    WarehouseInventory.QuantityOutput00 = 0;
                                    WarehouseInventory.Active = true;
                                    WarehouseInventory.Action = 1;

                                    var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.SupplierID == WarehouseInventory.CategoryDepartmentID).ToListAsync();
                                    if (ListWarehouseOutput.Count > 0)
                                    {
                                        var ListWarehouseOutputID = ListWarehouseOutput.Select(o => o.ID).ToList();
                                        var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseOutputID.Contains(o.ParentID.Value) && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.DateScan != null && o.DateScan.Value.Date == WarehouseOutputDetailBarcode.DateScan.Value.Date).ToListAsync();
                                        if (ListWarehouseOutputDetailBarcode.Count > 0)
                                        {
                                            WarehouseInventory.QuantityOutput00 = ListWarehouseOutputDetailBarcode.Sum(x => x.Quantity);
                                        }
                                    }

                                    await SaveFromSyncAsync(WarehouseInventory);

                                    //if (WarehouseOutput.SupplierID > 0)
                                    //{
                                    //    var CategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.ID == WarehouseOutput.SupplierID.Value && o.IsSync == true).FirstOrDefaultAsync();
                                    //    if (CategoryDepartment != null && CategoryDepartment.ID > 0)
                                    //    {
                                    //        var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.CustomerID == WarehouseOutput.SupplierID && o.Active == true && o.InvoiceInputID > 0).ToListAsync();
                                    //        if (ListWarehouseInput.Count > 0)
                                    //        {
                                    //            var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
                                    //            var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID.Value) && o.Barcode == WarehouseOutputDetailBarcode.Barcode && o.Active == true).FirstOrDefaultAsync();
                                    //            if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0 && WarehouseInputDetailBarcode.ParentID > 0)
                                    //            {
                                    //                var WarehouseInput = ListWarehouseInput.Where(o => o.ID == WarehouseInputDetailBarcode.ParentID.Value).FirstOrDefault();
                                    //                if (WarehouseInput != null && WarehouseInput.ID > 0 && WarehouseInput.InvoiceInputID > 0)
                                    //                {
                                    //                    var InvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.ID == WarehouseInput.InvoiceInputID.Value && o.Active == true).FirstOrDefaultAsync();
                                    //                    if (InvoiceInput != null && InvoiceInput.ID > 0 && InvoiceInput.Active == true)
                                    //                    {
                                    //                        WarehouseInventory = new WarehouseInventory();
                                    //                        WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                    //                        WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                    //                        WarehouseInventory.Year = WarehouseOutputDetailBarcode.DateScan.Value.Year;
                                    //                        WarehouseInventory.Month = WarehouseOutputDetailBarcode.DateScan.Value.Month;
                                    //                        WarehouseInventory.Day = WarehouseOutputDetailBarcode.DateScan.Value.Day;
                                    //                        WarehouseInventory.QuantityOutput00 = 0;
                                    //                        WarehouseInventory.Active = true;
                                    //                        WarehouseInventory.Action = 10;

                                    //                        WarehouseInventory = await GetByCondition(o => o.Action == 10 && o.CompanyID == WarehouseInventory.CompanyID && o.ParentID == WarehouseInventory.ParentID && o.Year == WarehouseInventory.Year && o.Month == WarehouseInventory.Month).FirstOrDefaultAsync();
                                    //                        if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                    //                        {
                                    //                            WarehouseInventory = new WarehouseInventory();
                                    //                        }
                                    //                        WarehouseInventory.ParentID = WarehouseOutputDetailBarcode.MaterialID;
                                    //                        WarehouseInventory.CompanyID = InvoiceInput.SupplierID;
                                    //                        WarehouseInventory.Year = WarehouseOutputDetailBarcode.DateScan.Value.Year;
                                    //                        WarehouseInventory.Month = WarehouseOutputDetailBarcode.DateScan.Value.Month;
                                    //                        WarehouseInventory.Day = WarehouseOutputDetailBarcode.DateScan.Value.Day;
                                    //                        WarehouseInventory.QuantityOutput00 = 0;
                                    //                        WarehouseInventory.Active = true;
                                    //                        WarehouseInventory.Action = 10;

                                    //                        var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.Active == true && o.SupplierID == WarehouseInventory.CompanyID).ToListAsync();
                                    //                        if (ListProductionOrder.Count > 0)
                                    //                        {
                                    //                            var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).ToList();
                                    //                            ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListProductionOrderID.Contains(o.ParentID.Value)).OrderBy(o => o.Date).ToListAsync();
                                    //                            if (ListWarehouseOutput.Count > 0)
                                    //                            {
                                    //                                var ListWarehouseOutputID = ListWarehouseOutput.Select(x => x.ID).ToList();
                                    //                                var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID != null && ListWarehouseOutputID.Contains(o.ParentID.Value) && o.Active == true && o.MaterialID == WarehouseInventory.ParentID && o.Active == true && o.DateScan != null && o.DateScan.Value.Date == WarehouseOutputDetailBarcode.DateScan.Value.Date).OrderBy(o => o.DateScan).ToListAsync();
                                    //                                if (ListWarehouseOutputDetailBarcode.Count > 0)
                                    //                                {
                                    //                                    WarehouseInventory.QuantityOutput00 = ListWarehouseOutputDetailBarcode.Sum(x => x.Quantity);
                                    //                                }
                                    //                            }
                                    //                        }

                                    //                        await SaveFromSyncAsync(WarehouseInventory);
                                    //                    }
                                    //                }
                                    //            }
                                    //        }
                                    //    }
                                    //}
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<int> SaveFromSyncAsync(WarehouseInventory WarehouseInventory)
        {
            int result = GlobalHelper.InitializationNumber;
            switch (WarehouseInventory.Day)
            {
                case 1:
                    WarehouseInventory.QuantityInput01 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput01 = WarehouseInventory.QuantityOutput00;
                    break;
                case 2:
                    WarehouseInventory.QuantityInput02 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput02 = WarehouseInventory.QuantityOutput00;
                    break;
                case 3:
                    WarehouseInventory.QuantityInput03 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput03 = WarehouseInventory.QuantityOutput00;
                    break;
                case 4:
                    WarehouseInventory.QuantityInput04 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput04 = WarehouseInventory.QuantityOutput00;
                    break;
                case 5:
                    WarehouseInventory.QuantityInput05 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput05 = WarehouseInventory.QuantityOutput00;
                    break;
                case 6:
                    WarehouseInventory.QuantityInput06 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput06 = WarehouseInventory.QuantityOutput00;
                    break;
                case 7:
                    WarehouseInventory.QuantityInput07 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput07 = WarehouseInventory.QuantityOutput00;
                    break;
                case 8:
                    WarehouseInventory.QuantityInput08 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput08 = WarehouseInventory.QuantityOutput00;
                    break;
                case 9:
                    WarehouseInventory.QuantityInput09 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput09 = WarehouseInventory.QuantityOutput00;
                    break;
                case 10:
                    WarehouseInventory.QuantityInput10 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput10 = WarehouseInventory.QuantityOutput00;
                    break;
                case 11:
                    WarehouseInventory.QuantityInput11 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput11 = WarehouseInventory.QuantityOutput00;
                    break;
                case 12:
                    WarehouseInventory.QuantityInput12 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput12 = WarehouseInventory.QuantityOutput00;
                    break;
                case 13:
                    WarehouseInventory.QuantityInput13 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput13 = WarehouseInventory.QuantityOutput00;
                    break;
                case 14:
                    WarehouseInventory.QuantityInput14 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput14 = WarehouseInventory.QuantityOutput00;
                    break;
                case 15:
                    WarehouseInventory.QuantityInput15 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput15 = WarehouseInventory.QuantityOutput00;
                    break;
                case 16:
                    WarehouseInventory.QuantityInput16 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput16 = WarehouseInventory.QuantityOutput00;
                    break;
                case 17:
                    WarehouseInventory.QuantityInput17 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput17 = WarehouseInventory.QuantityOutput00;
                    break;
                case 18:
                    WarehouseInventory.QuantityInput18 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput18 = WarehouseInventory.QuantityOutput00;
                    break;
                case 19:
                    WarehouseInventory.QuantityInput19 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput19 = WarehouseInventory.QuantityOutput00;
                    break;
                case 20:
                    WarehouseInventory.QuantityInput20 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput20 = WarehouseInventory.QuantityOutput00;
                    break;
                case 21:
                    WarehouseInventory.QuantityInput21 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput21 = WarehouseInventory.QuantityOutput00;
                    break;
                case 22:
                    WarehouseInventory.QuantityInput22 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput22 = WarehouseInventory.QuantityOutput00;
                    break;
                case 23:
                    WarehouseInventory.QuantityInput23 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput23 = WarehouseInventory.QuantityOutput00;
                    break;
                case 24:
                    WarehouseInventory.QuantityInput24 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput24 = WarehouseInventory.QuantityOutput00;
                    break;
                case 25:
                    WarehouseInventory.QuantityInput25 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput25 = WarehouseInventory.QuantityOutput00;
                    break;
                case 26:
                    WarehouseInventory.QuantityInput26 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput26 = WarehouseInventory.QuantityOutput00;
                    break;
                case 27:
                    WarehouseInventory.QuantityInput27 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput27 = WarehouseInventory.QuantityOutput00;
                    break;
                case 28:
                    WarehouseInventory.QuantityInput28 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput28 = WarehouseInventory.QuantityOutput00;
                    break;
                case 29:
                    WarehouseInventory.QuantityInput29 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput29 = WarehouseInventory.QuantityOutput00;
                    break;
                case 30:
                    WarehouseInventory.QuantityInput30 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput30 = WarehouseInventory.QuantityOutput00;
                    break;
                case 31:
                    WarehouseInventory.QuantityInput31 = WarehouseInventory.QuantityInput00;
                    WarehouseInventory.QuantityOutput31 = WarehouseInventory.QuantityOutput00;
                    break;
            }
            var BaseParameter = new BaseParameter<WarehouseInventory>();
            BaseParameter.BaseModel = WarehouseInventory;
            await SaveAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncByWarehouseAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter != null)
            {
                if (BaseParameter.ParentID > 0)
                {
                    if (BaseParameter.ID > 0)
                    {
                        var WarehouseInventory = new WarehouseInventory();

                        if (BaseParameter.Action == 1)
                        {
                            var WarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.ID == BaseParameter.ParentID.Value && o.Active == true).FirstOrDefaultAsync();
                            if (WarehouseInput != null)
                            {
                                WarehouseInventory = await GetByCondition(o => o.CategoryDepartmentID == WarehouseInput.CustomerID && o.ParentID == BaseParameter.ID && o.Action == 1 && o.Year == WarehouseInput.Year && o.Month == WarehouseInput.Month).FirstOrDefaultAsync();
                                if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                {
                                    WarehouseInventory = new WarehouseInventory();
                                }
                                WarehouseInventory.QuantityInput00 = 0;
                                WarehouseInventory.Action = 1;
                                WarehouseInventory.Active = true;
                                WarehouseInventory.ParentID = BaseParameter.ID;

                                WarehouseInventory.CategoryDepartmentID = WarehouseInput.CustomerID;
                                WarehouseInventory.Year = WarehouseInput.Year;
                                WarehouseInventory.Month = WarehouseInput.Month;
                                WarehouseInventory.Day = WarehouseInput.Day;
                                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.CustomerID == WarehouseInput.CustomerID && o.Year == WarehouseInput.Year && o.Month == WarehouseInput.Month && o.Day == WarehouseInput.Day && o.Active == true).ToListAsync();
                                if (ListWarehouseInput != null && ListWarehouseInput.Count > 0)
                                {
                                    var ListWarehouseInputID = ListWarehouseInput.Select(x => x.ID).ToList();
                                    var ListWarehouseInputDetail = await _WarehouseInputDetailRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ParentID.Value) && o.MaterialID == BaseParameter.ID && o.Active == true).ToListAsync();
                                    if (ListWarehouseInputDetail != null && ListWarehouseInputDetail.Count > 0)
                                    {
                                        WarehouseInventory.QuantityInput00 = ListWarehouseInputDetail.Sum(x => x.QuantityActual);
                                    }
                                }
                            }
                        }

                        if (BaseParameter.Action == 2)
                        {
                            var WarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.ID == BaseParameter.ParentID.Value && o.Active == true).FirstOrDefaultAsync();
                            if (WarehouseOutput != null)
                            {
                                WarehouseInventory = await GetByCondition(o => o.CategoryDepartmentID == WarehouseOutput.SupplierID && o.ParentID == BaseParameter.ID && o.Action == 1 && o.Year == WarehouseOutput.Year && o.Month == WarehouseOutput.Month && o.Active == true).FirstOrDefaultAsync();
                                if ((WarehouseInventory == null) || (WarehouseInventory.ID == 0))
                                {
                                    WarehouseInventory = new WarehouseInventory();
                                }
                                WarehouseInventory.QuantityOutput00 = 0;
                                WarehouseInventory.CategoryDepartmentID = WarehouseOutput.SupplierID;
                                WarehouseInventory.Year = WarehouseOutput.Year;
                                WarehouseInventory.Month = WarehouseOutput.Month;
                                WarehouseInventory.Day = WarehouseOutput.Day;
                                var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.SupplierID == WarehouseOutput.SupplierID && o.Year == WarehouseOutput.Year && o.Month == WarehouseOutput.Month && o.Day == WarehouseOutput.Day && o.Active == true).ToListAsync();
                                if (ListWarehouseOutput != null && ListWarehouseOutput.Count > 0)
                                {
                                    var ListWarehouseOutputID = ListWarehouseOutput.Select(x => x.ID).ToList();
                                    var ListWarehouseOutputDetail = await _WarehouseOutputDetailRepository.GetByCondition(o => ListWarehouseOutputID.Contains(o.ParentID.Value) && o.MaterialID == BaseParameter.ID && o.Active == true).ToListAsync();
                                    if (ListWarehouseOutputDetail != null && ListWarehouseOutputDetail.Count > 0)
                                    {
                                        WarehouseInventory.QuantityOutput00 = ListWarehouseOutputDetail.Sum(x => x.QuantityActual);
                                    }
                                }
                            }
                        }

                        switch (WarehouseInventory.Day)
                        {
                            case 1:
                                WarehouseInventory.QuantityInput01 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput01 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 2:
                                WarehouseInventory.QuantityInput02 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput02 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 3:
                                WarehouseInventory.QuantityInput03 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput03 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 4:
                                WarehouseInventory.QuantityInput04 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput04 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 5:
                                WarehouseInventory.QuantityInput05 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput05 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 6:
                                WarehouseInventory.QuantityInput06 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput06 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 7:
                                WarehouseInventory.QuantityInput07 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput07 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 8:
                                WarehouseInventory.QuantityInput08 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput08 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 9:
                                WarehouseInventory.QuantityInput09 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput09 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 10:
                                WarehouseInventory.QuantityInput10 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput10 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 11:
                                WarehouseInventory.QuantityInput11 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput11 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 12:
                                WarehouseInventory.QuantityInput12 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput12 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 13:
                                WarehouseInventory.QuantityInput13 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput13 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 14:
                                WarehouseInventory.QuantityInput14 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput14 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 15:
                                WarehouseInventory.QuantityInput15 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput15 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 16:
                                WarehouseInventory.QuantityInput16 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput16 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 17:
                                WarehouseInventory.QuantityInput17 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput17 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 18:
                                WarehouseInventory.QuantityInput18 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput18 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 19:
                                WarehouseInventory.QuantityInput19 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput19 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 20:
                                WarehouseInventory.QuantityInput20 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput20 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 21:
                                WarehouseInventory.QuantityInput21 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput21 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 22:
                                WarehouseInventory.QuantityInput22 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput22 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 23:
                                WarehouseInventory.QuantityInput23 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput23 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 24:
                                WarehouseInventory.QuantityInput24 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput24 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 25:
                                WarehouseInventory.QuantityInput25 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput25 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 26:
                                WarehouseInventory.QuantityInput26 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput26 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 27:
                                WarehouseInventory.QuantityInput27 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput27 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 28:
                                WarehouseInventory.QuantityInput28 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput28 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 29:
                                WarehouseInventory.QuantityInput29 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput29 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 30:
                                WarehouseInventory.QuantityInput30 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput30 = WarehouseInventory.QuantityOutput00;
                                break;
                            case 31:
                                WarehouseInventory.QuantityInput31 = WarehouseInventory.QuantityInput00;
                                WarehouseInventory.QuantityOutput31 = WarehouseInventory.QuantityOutput00;
                                break;
                        }
                        BaseParameter.BaseModel = WarehouseInventory;
                        await SaveAsync(BaseParameter);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByActionAndYearAndMonthAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            result.List = await GetByCondition(item => item.Action == BaseParameter.Action && item.Year == BaseParameter.Year && item.Month == BaseParameter.Month).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCategoryDepartmentIDAndActionAndYearAndMonthAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            result.List = await GetByCondition(item => item.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && item.Action == BaseParameter.Action && item.Year == BaseParameter.Year && item.Month == BaseParameter.Month).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCategoryDepartmentIDAndYearAndMonthToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                result.List = await GetByCondition(item => item.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && item.Year == BaseParameter.Year && item.Month == BaseParameter.Month).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCategoryDepartmentIDAndYearAndMonthAndActiveToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                if (BaseParameter.Active == true)
                {
                    result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.QuantityEnd > 0).ToListAsync();
                }
                else
                {
                    result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month).ToListAsync();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCategoryDepartmentIDAndYearAndMonthAndActiveAndSearchStringToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    var List = BaseParameter.SearchString.Split(' ').ToList();
                    if (BaseParameter.SearchString.Contains(";"))
                    {
                        List = BaseParameter.SearchString.Split(';').ToList();
                    }
                    if (List.Count == 1)
                    {
                        result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.Code == BaseParameter.SearchString).ToListAsync();
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.FileName == BaseParameter.SearchString).ToListAsync();
                        }
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && !string.IsNullOrEmpty(o.Code) && List.Contains(o.Code)).ToListAsync();
                    }
                }
                else
                {
                    if (BaseParameter.Active == true)
                    {
                        result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.QuantityEnd > 0).ToListAsync();
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month).ToListAsync();
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCategoryDepartmentIDAndYearAndMonthAndActiveAndActionAndSearchStringToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.Action > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    var List = BaseParameter.SearchString.Split(' ').ToList();
                    if (BaseParameter.SearchString.Contains(";"))
                    {
                        List = BaseParameter.SearchString.Split(';').ToList();
                    }
                    if (List.Count == 1)
                    {
                        result.List = await GetByCondition(o => o.Action == BaseParameter.Action && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.FileName == BaseParameter.SearchString).ToListAsync();
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.Action == BaseParameter.Action && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.Code == BaseParameter.SearchString).ToListAsync();
                        }
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.Action == BaseParameter.Action && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && !string.IsNullOrEmpty(o.Code) && List.Contains(o.Code)).ToListAsync();
                    }
                }
                else
                {
                    if (BaseParameter.Active == true)
                    {
                        result.List = await GetByCondition(o => o.Action == BaseParameter.Action && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && (o.QuantityEnd > 0 || o.QuantityBegin > 0)).ToListAsync();
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.Action == BaseParameter.Action && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month).ToListAsync();
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCategoryDepartmentIDViaCompanyIDAndYearAndMonthToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CompanyID > 0)
            {
                var CategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.IsSync == true).OrderBy(o => o.SortOrder).FirstOrDefaultAsync();
                if (CategoryDepartment != null && CategoryDepartment.ID > 0)
                {
                    result.List = await GetByCondition(item => item.CategoryDepartmentID == CategoryDepartment.ID && item.Year == BaseParameter.Year && item.Month == BaseParameter.Month).ToListAsync();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCompanyIDAndYearAndMonthToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(item => item.CompanyID == BaseParameter.CompanyID && item.Year == BaseParameter.Year && item.Month == BaseParameter.Month).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> CreateAutoAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                //for (int year = 2018; year < 2026; year++)
                //{
                //    for (int month = 1; month < 13; month++)
                //    {
                //        string sql = @"SELECT ParentID, COUNT(ID) AS CompanyID FROM WarehouseInventory WHERE CategoryDepartmentID=" + BaseParameter.CategoryDepartmentID + " AND ACTION=1 AND YEAR=" + year + " AND MONTH=" + month + " GROUP BY ParentID HAVING COUNT(ID)>1";
                //        DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                //        var ListWarehouseInventoryParent = new List<WarehouseInventory>();

                //        for (int i = 0; i < ds.Tables.Count; i++)
                //        {
                //            DataTable dt = ds.Tables[i];
                //            ListWarehouseInventoryParent.AddRange(SQLHelper.ToList<WarehouseInventory>(dt));
                //        }
                //        if (ListWarehouseInventoryParent.Count > 0)
                //        {
                //            var ListWarehouseInventoryParentID = ListWarehouseInventoryParent.Select(o => o.ParentID).ToList();
                //            var ListWarehouseInventory = await GetByCondition(o => o.Action == 1 && o.CompanyID == 16 && o.CategoryDepartmentID == 23 && o.ParentID > 0 && ListWarehouseInventoryParentID.Contains(o.ParentID.Value)).ToListAsync();
                //            foreach (long ParentID in ListWarehouseInventoryParentID)
                //            {
                //                var ListWarehouseInventorySub = ListWarehouseInventory.Where(o => o.ParentID == ParentID).OrderByDescending(o => o.UpdateDate).ToList();
                //                for (int i = 1; i < ListWarehouseInventorySub.Count; i++)
                //                {
                //                    await _WarehouseInventoryRepository.RemoveAsync(ListWarehouseInventorySub[i].ID);
                //                }
                //            }
                //        }
                //    }
                //}


                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.CustomerID == BaseParameter.CategoryDepartmentID && o.Date != null && ((BaseParameter.Year <= 0 && 1 == 1) || (BaseParameter.Year > 0 && BaseParameter.Year == o.Date.Value.Year)) && ((BaseParameter.Month <= 0 && 1 == 1) || (BaseParameter.Month > 0 && BaseParameter.Month == o.Date.Value.Month))).OrderBy(o => o.Date).ToListAsync();
                if (ListWarehouseInput.Count > 0)
                {
                    var ListWarehouseInputID = ListWarehouseInput.Select(x => x.ID).ToList();
                    var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID.Value) && o.Active == true && o.MaterialID > 0 && ((string.IsNullOrEmpty(BaseParameter.SearchString) && 1 == 1) || (!string.IsNullOrEmpty(BaseParameter.SearchString) && o.MaterialName == BaseParameter.SearchString)) && o.DateScan != null && ((BaseParameter.Year <= 0 && 1 == 1) || (BaseParameter.Year > 0 && BaseParameter.Year == o.DateScan.Value.Year)) && ((BaseParameter.Month <= 0 && 1 == 1) || (BaseParameter.Month > 0 && BaseParameter.Month == o.DateScan.Value.Month))).OrderBy(o => o.DateScan).ToListAsync();
                    if (ListWarehouseInputDetailBarcode.Count > 0)
                    {
                        //foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
                        //{
                        //    BaseParameter.ID = WarehouseInputDetailBarcode.ID;
                        //    await SyncByWarehouseInputDetailBarcodeAsync(BaseParameter);
                        //}

                        var ListWarehouseInputDetailBarcodeMaterialID = ListWarehouseInputDetailBarcode.Where(o => o.MaterialID > 0).OrderBy(o => o.MaterialID).Select(o => o.MaterialID).Distinct().ToList();
                        var ListWarehouseInputDetailBarcodeYear = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null).OrderBy(o => o.DateScan).Select(o => o.DateScan.Value.Date.Year).Distinct().ToList();
                        var ListWarehouseInputDetailBarcodeMonth = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null).OrderBy(o => o.DateScan).Select(o => o.DateScan.Value.Date.Month).Distinct().ToList();
                        ListWarehouseInputDetailBarcodeMaterialID = ListWarehouseInputDetailBarcodeMaterialID.OrderBy(o => o).ToList();
                        ListWarehouseInputDetailBarcodeYear = ListWarehouseInputDetailBarcodeYear.OrderBy(o => o).ToList();
                        ListWarehouseInputDetailBarcodeMonth = ListWarehouseInputDetailBarcodeMonth.OrderBy(o => o).ToList();
                        foreach (var Year in ListWarehouseInputDetailBarcodeYear)
                        {
                            if (Year > 0)
                            {
                                foreach (var Month in ListWarehouseInputDetailBarcodeMonth)
                                {
                                    if (Month > 0)
                                    {
                                        foreach (var MaterialID in ListWarehouseInputDetailBarcodeMaterialID)
                                        {
                                            if (MaterialID > 0)
                                            {
                                                var WarehouseInputDetailBarcode = ListWarehouseInputDetailBarcode.Where(o => o.MaterialID == MaterialID && o.DateScan != null && o.DateScan.Value.Year == Year && o.DateScan.Value.Month == Month).OrderByDescending(o => o.DateScan).FirstOrDefault();
                                                if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0)
                                                {
                                                    BaseParameter.ID = WarehouseInputDetailBarcode.ID;
                                                    await SyncByWarehouseInputDetailBarcodeAsync(BaseParameter);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.SupplierID == BaseParameter.CategoryDepartmentID && o.Date != null && ((BaseParameter.Year <= 0 && 1 == 1) || (BaseParameter.Year > 0 && BaseParameter.Year == o.Date.Value.Year)) && ((BaseParameter.Month <= 0 && 1 == 1) || (BaseParameter.Month > 0 && BaseParameter.Month == o.Date.Value.Month))).OrderBy(o => o.Date).ToListAsync();
                if (ListWarehouseOutput.Count > 0)
                {
                    var ListWarehouseOutputID = ListWarehouseOutput.Select(x => x.ID).ToList();
                    var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseOutputID.Contains(o.ParentID.Value) && o.Active == true && o.MaterialID > 0 && ((string.IsNullOrEmpty(BaseParameter.SearchString) && 1 == 1) || (!string.IsNullOrEmpty(BaseParameter.SearchString) && o.MaterialName == BaseParameter.SearchString)) && o.UpdateDate != null && ((BaseParameter.Year <= 0 && 1 == 1) || (BaseParameter.Year > 0 && BaseParameter.Year == o.UpdateDate.Value.Year)) && ((BaseParameter.Month <= 0 && 1 == 1) || (BaseParameter.Month > 0 && BaseParameter.Month == o.UpdateDate.Value.Month))).OrderBy(o => o.UpdateDate).ToListAsync();
                    if (ListWarehouseOutputDetailBarcode.Count > 0)
                    {
                        //foreach (var WarehouseOutputDetailBarcode in ListWarehouseOutputDetailBarcode)
                        //{
                        //    BaseParameter.ID = WarehouseOutputDetailBarcode.ID;
                        //    await SyncByWarehouseOutputDetailBarcodeAsync(BaseParameter);
                        //}

                        var ListWarehouseOutputDetailBarcodeMaterialID = ListWarehouseOutputDetailBarcode.Where(o => o.MaterialID > 0).OrderBy(o => o.MaterialID).Select(o => o.MaterialID).Distinct().ToList();
                        var ListWarehouseOutputDetailBarcodeYear = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null).OrderBy(o => o.UpdateDate).Select(o => o.UpdateDate.Value.Year).Distinct().ToList();
                        var ListWarehouseOutputDetailBarcodeMonth = ListWarehouseOutputDetailBarcode.Where(o => o.UpdateDate != null).OrderBy(o => o.UpdateDate).Select(o => o.UpdateDate.Value.Month).Distinct().ToList();
                        ListWarehouseOutputDetailBarcodeMaterialID = ListWarehouseOutputDetailBarcodeMaterialID.OrderBy(o => o).ToList();
                        ListWarehouseOutputDetailBarcodeYear = ListWarehouseOutputDetailBarcodeYear.OrderBy(o => o).ToList();
                        ListWarehouseOutputDetailBarcodeMonth = ListWarehouseOutputDetailBarcodeMonth.OrderBy(o => o).ToList();
                        foreach (var Year in ListWarehouseOutputDetailBarcodeYear)
                        {
                            if (Year > 0)
                            {
                                foreach (var Month in ListWarehouseOutputDetailBarcodeMonth)
                                {
                                    if (Month > 0)
                                    {
                                        foreach (var MaterialID in ListWarehouseOutputDetailBarcodeMaterialID)
                                        {
                                            if (MaterialID > 0)
                                            {
                                                var WarehouseOutputDetailBarcode = ListWarehouseOutputDetailBarcode.Where(o => o.MaterialID == MaterialID && o.UpdateDate != null && o.UpdateDate.Value.Year == Year && o.UpdateDate.Value.Month == Month).OrderByDescending(o => o.UpdateDate).FirstOrDefault();
                                                if (WarehouseOutputDetailBarcode != null && WarehouseOutputDetailBarcode.ID > 0)
                                                {
                                                    BaseParameter.ID = WarehouseOutputDetailBarcode.ID;
                                                    await SyncByWarehouseOutputDetailBarcodeAsync(BaseParameter);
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
            //if (BaseParameter.CompanyID > 0)
            //{
            //    var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.SupplierID == BaseParameter.CompanyID).ToListAsync();
            //    if (ListInvoiceInput.Count > 0)
            //    {
            //        var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).ToList();
            //        var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.InvoiceInputID > 0 && ListInvoiceInputID.Contains(o.InvoiceInputID.Value)).ToListAsync();
            //        if (ListWarehouseInput.Count > 0)
            //        {
            //            var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
            //            var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID.Value) && o.Active == true && o.DateScan != null && o.MaterialID > 0 && o.ParentID > 0).ToListAsync();
            //            if (ListWarehouseInputDetailBarcode.Count > 0)
            //            {
            //                foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
            //                {
            //                    BaseParameter.ID = WarehouseInputDetailBarcode.ID;
            //                    await SyncByWarehouseInputDetailBarcodeAsync(BaseParameter);
            //                }
            //            }
            //        }
            //    }

            //    var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.Active == true && o.SupplierID == BaseParameter.CompanyID).OrderByDescending(o => o.Date).ToListAsync();
            //    if (ListProductionOrder.Count > 0)
            //    {
            //        var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).ToList();
            //        var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListProductionOrderID.Contains(o.ParentID.Value)).OrderByDescending(o => o.Date).ToListAsync();
            //        if (ListWarehouseOutput.Count > 0)
            //        {
            //            var ListWarehouseOutputID = ListWarehouseOutput.Select(x => x.ID).ToList();
            //            var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseOutputID.Contains(o.ParentID.Value) && o.Active == true && o.DateScan != null && o.MaterialID > 0 && o.ParentID > 0).OrderByDescending(o => o.DateScan).ToListAsync();
            //            if (ListWarehouseOutputDetailBarcode.Count > 0)
            //            {
            //                foreach (var WarehouseOutputDetailBarcode in ListWarehouseOutputDetailBarcode)
            //                {
            //                    BaseParameter.ID = WarehouseOutputDetailBarcode.ID;
            //                    await SyncByWarehouseOutputDetailBarcodeAsync(BaseParameter);
            //                }
            //            }
            //        }
            //    }
            //}
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetByCategoryDepartmentIDAndYearAndMonthAndMaterialSpecialToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            result.List = new List<WarehouseInventory>();
            var ListMaterial = await _MaterialRepository.GetByCondition(o => o.IsSpecial == BaseParameter.Active).ToListAsync();
            if (ListMaterial.Count > 0)
            {
                var ListMaterialID = ListMaterial.Select(x => x.ID).ToList();
                result.List = await GetByCondition(o => o.ParentID != null && ListMaterialID.Contains(o.ParentID.Value) && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncAutoAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            result = await GetAllToListAsync();
            if (result.List != null && result.List.Count > 0)
            {
                foreach (var item in result.List)
                {
                    await SaveAsync(new BaseParameter<WarehouseInventory>() { BaseModel = item });
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncByCategoryDepartmentIDAndYearAndMonthAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.Year > 0 && BaseParameter.Month > 0)
            {
                await MySQLHelper.ERPSyncAsync02(GlobalHelper.ERP_MariaDBConectionString);
                var ListWarehouseInputDetailBarcodeStock = new List<WarehouseInputDetailBarcode>();
                if (BaseParameter.CategoryDepartmentID == 23)
                {
                    var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.IsStock == true && o.CustomerID == BaseParameter.CategoryDepartmentID).OrderBy(o => o.Date).ToListAsync();
                    if (ListWarehouseInput.Count > 0)
                    {
                        var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).Distinct().ToList();
                        ListWarehouseInputDetailBarcodeStock = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock == true && ListWarehouseInputID.Contains(o.ParentID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    }
                }
                else
                {
                }
                if (ListWarehouseInputDetailBarcodeStock.Count > 0)
                {
                    var ListWarehouseInputDetailBarcodeStockMaterialID = new List<long?>();
                    ListWarehouseInputDetailBarcodeStockMaterialID = ListWarehouseInputDetailBarcodeStock.Select(o => o.MaterialID).Distinct().ToList();
                    var ListWarehouseInputDetailBarcodeERP = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == true && o.IsStock != true && ListWarehouseInputDetailBarcodeStockMaterialID.Contains(o.MaterialID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    var ListWarehouseOutputDetailBarcodeERP = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == true && ListWarehouseInputDetailBarcodeStockMaterialID.Contains(o.MaterialID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    foreach (var MaterialID in ListWarehouseInputDetailBarcodeStockMaterialID)
                    {
                        var WarehouseInventory = new WarehouseInventory();
                        WarehouseInventory.ParentID = MaterialID;
                        WarehouseInventory.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                        WarehouseInventory.Year = BaseParameter.Year;
                        WarehouseInventory.Month = BaseParameter.Month;
                        WarehouseInventory.Action = 1;
                        var ListWarehouseInputDetailBarcodeStockSub = ListWarehouseInputDetailBarcodeStock.Where(o => o.MaterialID == MaterialID).ToList();
                        WarehouseInventory.FileName = string.Join(" | ", ListWarehouseInputDetailBarcodeStockSub.Select(o => o.FileName).Distinct().ToList());
                        if (BaseParameter.Year == GlobalHelper.YearStock && BaseParameter.Month == 1)
                        {
                            WarehouseInventory.QuantityBegin = ListWarehouseInputDetailBarcodeStockSub.Sum(o => o.QuantitySNP);
                        }
                        var ListWarehouseInputDetailBarcode = ListWarehouseInputDetailBarcodeERP.Where(o => o.MaterialID == MaterialID).ToList();
                        if (ListWarehouseInputDetailBarcode.Count > 0)
                        {
                            WarehouseInventory.QuantityInput01 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput02 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput03 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput04 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput05 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput06 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput07 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput08 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput09 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput10 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput11 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput12 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput13 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput14 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput15 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput16 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput17 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput18 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 18).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput19 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput20 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput21 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput22 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput23 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput24 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput25 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput26 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput27 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput28 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput29 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput30 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput31 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.Quantity);
                        }
                        var ListWarehouseOutputDetailBarcode = ListWarehouseOutputDetailBarcodeERP.Where(o => o.MaterialID == MaterialID).ToList();
                        if (ListWarehouseOutputDetailBarcode.Count > 0)
                        {
                            WarehouseInventory.QuantityOutput01 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput02 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput03 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput04 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput05 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput06 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput07 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput08 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput09 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput10 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput11 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput12 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput13 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput14 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput15 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput16 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput17 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput18 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 18).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput19 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput20 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput21 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput22 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput23 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput24 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput25 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput26 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput27 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput28 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput29 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput30 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput31 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.Quantity);
                        }
                        BaseParameter<WarehouseInventory> BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                        BaseParameterWarehouseInventory.BaseModel = WarehouseInventory;
                        await SaveAsync(BaseParameterWarehouseInventory);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncInvoiceByCategoryDepartmentIDAndYearAndMonthAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.Year > 0 && BaseParameter.Month > 0)
            {
                await MySQLHelper.ERPSyncAsync02(GlobalHelper.ERP_MariaDBConectionString);
                var ListWarehouseInputDetailBarcodeStock = new List<WarehouseInputDetailBarcode>();
                if (BaseParameter.CategoryDepartmentID == 23)
                {
                    var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.IsStock == true && o.CustomerID == BaseParameter.CategoryDepartmentID).OrderBy(o => o.Date).ToListAsync();
                    if (ListWarehouseInput.Count > 0)
                    {
                        var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).Distinct().ToList();
                        ListWarehouseInputDetailBarcodeStock = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock == true && ListWarehouseInputID.Contains(o.ParentID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    }
                }
                else
                {
                }
                if (ListWarehouseInputDetailBarcodeStock.Count > 0)
                {
                    var ListWarehouseInputDetailBarcodeStockMaterialID = new List<long?>();
                    ListWarehouseInputDetailBarcodeStockMaterialID = ListWarehouseInputDetailBarcodeStock.Select(o => o.MaterialID).Distinct().ToList();
                    var ListWarehouseInputDetailBarcodeERP = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == true && o.IsStock != true && ListWarehouseInputDetailBarcodeStockMaterialID.Contains(o.MaterialID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    var ListWarehouseInputDetailBarcodeERPParentID = ListWarehouseInputDetailBarcodeERP.Select(o => o.ParentID).Distinct().ToList();
                    var ListWarehouseInputERP = await _WarehouseInputRepository.GetByCondition(o => ListWarehouseInputDetailBarcodeERPParentID.Contains(o.ID)).ToListAsync();
                    var ListWarehouseInputERPInvoiceInputID = ListWarehouseInputERP.Select(o => o.InvoiceInputID).Distinct().ToList();
                    var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => ListWarehouseInputERPInvoiceInputID.Contains(o.ID)).ToListAsync();
                    var ListWarehouseOutputDetailBarcodeERP = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == true && ListWarehouseInputDetailBarcodeStockMaterialID.Contains(o.MaterialID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    foreach (var MaterialID in ListWarehouseInputDetailBarcodeStockMaterialID)
                    {
                        var WarehouseInventory = new WarehouseInventory();
                        WarehouseInventory.ParentID = MaterialID;
                        WarehouseInventory.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                        WarehouseInventory.Year = BaseParameter.Year;
                        WarehouseInventory.Month = BaseParameter.Month;
                        WarehouseInventory.Action = 100;
                        var ListWarehouseInputDetailBarcodeStockSub = ListWarehouseInputDetailBarcodeStock.Where(o => o.MaterialID == MaterialID).ToList();
                        WarehouseInventory.FileName = string.Join(" | ", ListWarehouseInputDetailBarcodeStockSub.Select(o => o.FileName).Distinct().ToList());
                        if (BaseParameter.Year == GlobalHelper.YearStock && BaseParameter.Month == 1)
                        {
                            WarehouseInventory.QuantityBegin = ListWarehouseInputDetailBarcodeStockSub.Sum(o => o.QuantitySNP);
                        }
                        var ListWarehouseInputDetailBarcode = ListWarehouseInputDetailBarcodeERP.Where(o => o.MaterialID == MaterialID).ToList();
                        if (ListWarehouseInputDetailBarcode.Count > 0)
                        {
                            for (int i = 0; i < ListWarehouseInputDetailBarcode.Count; i++)
                            {
                                var WarehouseInput = ListWarehouseInputERP.Where(o => o.ID == ListWarehouseInputDetailBarcode[i].ParentID).FirstOrDefault();
                                if (WarehouseInput != null && WarehouseInput.ID > 0)
                                {
                                    var InvoiceInput = ListInvoiceInput.Where(o => o.ID == WarehouseInput.InvoiceInputID).FirstOrDefault();
                                    if (InvoiceInput != null && InvoiceInput.ID > 0 && InvoiceInput.DateETA != null)
                                    {
                                        ListWarehouseInputDetailBarcode[i].DateScan = InvoiceInput.DateETA;
                                    }
                                }
                            }
                            WarehouseInventory.QuantityInput01 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput02 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput03 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput04 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput05 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput06 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput07 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput08 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput09 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput10 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput11 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput12 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput13 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput14 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput15 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput16 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput17 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput18 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 18).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput19 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput20 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput21 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput22 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput23 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput24 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput25 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput26 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput27 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput28 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput29 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput30 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityInput31 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.Quantity);
                        }
                        var ListWarehouseOutputDetailBarcode = ListWarehouseOutputDetailBarcodeERP.Where(o => o.MaterialID == MaterialID).ToList();
                        if (ListWarehouseOutputDetailBarcode.Count > 0)
                        {
                            WarehouseInventory.QuantityOutput01 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput02 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput03 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput04 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput05 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput06 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput07 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput08 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput09 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput10 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput11 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput12 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput13 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput14 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput15 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput16 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput17 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput18 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 18).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput19 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput20 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput21 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput22 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput23 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput24 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput25 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput26 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput27 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput28 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput29 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput30 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.Quantity);
                            WarehouseInventory.QuantityOutput31 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.Quantity);
                        }
                        BaseParameter<WarehouseInventory> BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                        BaseParameterWarehouseInventory.BaseModel = WarehouseInventory;
                        await SaveAsync(BaseParameterWarehouseInventory);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncValueByCategoryDepartmentIDAndYearAndMonthAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.Year > 0 && BaseParameter.Month > 0)
            {
                await MySQLHelper.ERPSyncAsync02(GlobalHelper.ERP_MariaDBConectionString);
                var ListWarehouseInputDetailBarcodeStock = new List<WarehouseInputDetailBarcode>();
                if (BaseParameter.CategoryDepartmentID == 23)
                {
                    var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.IsStock == true && o.CustomerID == BaseParameter.CategoryDepartmentID).OrderBy(o => o.Date).ToListAsync();
                    if (ListWarehouseInput.Count > 0)
                    {
                        var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).Distinct().ToList();
                        ListWarehouseInputDetailBarcodeStock = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock == true && ListWarehouseInputID.Contains(o.ParentID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    }
                }
                else
                {
                }
                if (ListWarehouseInputDetailBarcodeStock.Count > 0)
                {
                    var ListWarehouseInputDetailBarcodeStockMaterialID = new List<long?>();
                    ListWarehouseInputDetailBarcodeStockMaterialID = ListWarehouseInputDetailBarcodeStock.Select(o => o.MaterialID).Distinct().ToList();
                    var ListWarehouseInputDetailBarcode2025 = new List<WarehouseInputDetailBarcode>();
                    if (BaseParameter.Year == GlobalHelper.YearStock && BaseParameter.Month == 1)
                    {
                        ListWarehouseInputDetailBarcode2025 = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Quantity > 0 && o.DateScan != null && o.DateScan.Value.Year == 2025 && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == true && o.IsStock != true && ListWarehouseInputDetailBarcodeStockMaterialID.Contains(o.MaterialID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    }
                    var ListWarehouseInputDetailBarcodeERP = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Quantity > 0 && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == true && o.IsStock != true && ListWarehouseInputDetailBarcodeStockMaterialID.Contains(o.MaterialID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    var ListWarehouseOutputDetailBarcodeERP = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Quantity > 0 && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == true && ListWarehouseInputDetailBarcodeStockMaterialID.Contains(o.MaterialID ?? 0)).OrderBy(o => o.MaterialID).ToListAsync();
                    foreach (var MaterialID in ListWarehouseInputDetailBarcodeStockMaterialID)
                    {
                        var WarehouseInventory = new WarehouseInventory();
                        WarehouseInventory.ParentID = MaterialID;
                        WarehouseInventory.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                        WarehouseInventory.Year = BaseParameter.Year;
                        WarehouseInventory.Month = BaseParameter.Month;
                        WarehouseInventory.Action = 1000;
                        var ListWarehouseInputDetailBarcodeStockSub = ListWarehouseInputDetailBarcodeStock.Where(o => o.MaterialID == MaterialID).ToList();
                        WarehouseInventory.FileName = string.Join(" | ", ListWarehouseInputDetailBarcodeStockSub.Select(o => o.FileName).Distinct().ToList());
                        if (BaseParameter.Year == GlobalHelper.YearStock && BaseParameter.Month == 1)
                        {
                            decimal? Price = 0;
                            var ListWarehouseInputDetailBarcode2025Sub = ListWarehouseInputDetailBarcode2025.Where(o => o.MaterialID == MaterialID && o.Price > 0).ToList();
                            if (ListWarehouseInputDetailBarcode2025Sub.Count > 0)
                            {
                                Price = ListWarehouseInputDetailBarcode2025Sub.Sum(o => o.Price);
                                Price = Price / ListWarehouseInputDetailBarcode2025Sub.Count;
                            }
                            decimal? QuantityBegin = 0;
                            var WarehouseInventory202601 = await _WarehouseInventoryRepository.GetByCondition(o => o.Action == 1 && o.ParentID == MaterialID && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month).FirstOrDefaultAsync();
                            if (WarehouseInventory202601 != null && WarehouseInventory202601.ID > 0)
                            {
                                QuantityBegin = WarehouseInventory202601.QuantityBegin;
                            }
                            WarehouseInventory.QuantityBegin = Price * QuantityBegin;
                        }
                        var ListWarehouseInputDetailBarcode = ListWarehouseInputDetailBarcodeERP.Where(o => o.MaterialID == MaterialID).ToList();
                        if (ListWarehouseInputDetailBarcode.Count > 0)
                        {
                            WarehouseInventory.QuantityInput01 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput02 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput03 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput04 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput05 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput06 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput07 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput08 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput09 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput10 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput11 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput12 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput13 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput14 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput15 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput16 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput17 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput18 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 18).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput19 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput20 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput21 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput22 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput23 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput24 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput25 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput26 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput27 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput28 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput29 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput30 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.TotalInvoice);
                            WarehouseInventory.QuantityInput31 = ListWarehouseInputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.TotalInvoice);
                        }
                        var ListWarehouseOutputDetailBarcode = ListWarehouseOutputDetailBarcodeERP.Where(o => o.MaterialID == MaterialID).ToList();
                        if (ListWarehouseOutputDetailBarcode.Count > 0)
                        {
                            WarehouseInventory.QuantityOutput01 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 1).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput02 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 2).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput03 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 3).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput04 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 4).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput05 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 5).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput06 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 6).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput07 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 7).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput08 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 8).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput09 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 9).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput10 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 10).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput11 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 11).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput12 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 12).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput13 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 13).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput14 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 14).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput15 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 15).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput16 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 16).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput17 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 17).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput19 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 19).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput20 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 20).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput21 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 21).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput22 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 22).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput23 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 23).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput24 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 24).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput25 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 25).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput26 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 26).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput27 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 27).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput28 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 28).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput29 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 29).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput30 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 30).ToList().Sum(o => o.Total);
                            WarehouseInventory.QuantityOutput31 = ListWarehouseOutputDetailBarcode.Where(o => o.DateScan != null && o.DateScan.Value.Day == 31).ToList().Sum(o => o.Total);
                        }
                        BaseParameter<WarehouseInventory> BaseParameterWarehouseInventory = new BaseParameter<WarehouseInventory>();
                        BaseParameterWarehouseInventory.BaseModel = WarehouseInventory;
                        await SaveAsync(BaseParameterWarehouseInventory);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncWIP20261104Async(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            var Now = GlobalHelper.InitializationDateTime;
            var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => (o.CategoryDepartmentID == 23 || o.CategoryDepartmentID == 188) && o.Active == true && o.QuantityInventory > 0).ToListAsync();
            var ListTraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => !string.IsNullOrEmpty(o.Barcode) && o.Barcode.Contains("$$") && o.QuantityGAP > 0).ToListAsync();
            var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.DateETD != null && o.DateETD.Value.Date > Now.Date).ToListAsync();
            var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).Distinct().ToList();
            var ListInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o => o.Active == true && ListInvoiceInputID.Contains(o.ParentID ?? 0)).ToListAsync();
            var ListCompany = await _CompanyRepository.GetByCondition(o => o.ParentID == 11 && o.Active == true).ToListAsync();
            var ListMaterial = await _MaterialRepository.GetAllToListAsync();

            var ParentID = 20261104;
            var ListWarehouseInventory = await GetByCondition(o => o.ParentID == ParentID).ToListAsync();
            var ListWarehouseInventoryAdd = new List<WarehouseInventory>();
            var ListWarehouseInventoryUpdate = new List<WarehouseInventory>();
            foreach (var Company in ListCompany)
            {
                var ListWarehouseInputDetailBarcodeSub = ListWarehouseInputDetailBarcode.Where(o => o.CompanyID == Company.ID).ToList();
                var ListTraceabilityHistorySub = ListTraceabilityHistory.Where(o => o.CompanyID == Company.ID).ToList();
                var ListInvoiceInputDetailSub = ListInvoiceInputDetail.Where(o => o.CompanyID == Company.ID).ToList();

                var ListWarehouseInputDetailBarcodeMaterialID = ListWarehouseInputDetailBarcodeSub.Select(o => o.MaterialID).Distinct().ToList();
                var ListTraceabilityHistoryMaterialID = ListTraceabilityHistorySub.Select(o => o.MaterialID).Distinct().ToList();
                var ListInvoiceInputDetailMaterialID = ListInvoiceInputDetailSub.Select(o => o.MaterialID).Distinct().ToList();
                var ListMaterialID = ListWarehouseInputDetailBarcode.Select(o => o.MaterialID).Union(ListTraceabilityHistory.Select(o => o.MaterialID)).Union(ListInvoiceInputDetail.Select(o => o.MaterialID)).Distinct().ToList();

                foreach (var MaterialID in ListMaterialID)
                {
                    var WarehouseInventory = new WarehouseInventory();
                    WarehouseInventory.ParentID = ParentID;
                    WarehouseInventory.CompanyID = Company.ID;
                    WarehouseInventory.MaterialID = MaterialID;
                    WarehouseInventory.Quantity01 = ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialID == MaterialID).Sum(o => o.QuantityInventory);
                    WarehouseInventory.Quantity02 = ListTraceabilityHistorySub.Where(o => o.MaterialID == MaterialID).Sum(o => o.QuantityGAP);
                    WarehouseInventory.Quantity03 = ListInvoiceInputDetailSub.Where(o => o.MaterialID == MaterialID).Sum(o => o.Quantity);
                    WarehouseInventory.Quantity00 = WarehouseInventory.Quantity01 + WarehouseInventory.Quantity02 + WarehouseInventory.Quantity03;
                    var Material = ListMaterial.Where(o => o.ID == MaterialID).FirstOrDefault();
                    if (Material != null && Material.ID > 0)
                    {
                        WarehouseInventory.MaterialCode = Material.Code;
                    }
                    var WarehouseInventoryCheck = ListWarehouseInventory.Where(o => o.CompanyID == WarehouseInventory.CompanyID && o.ParentID == WarehouseInventory.ParentID && o.MaterialID == WarehouseInventory.MaterialID).FirstOrDefault();
                    if (WarehouseInventoryCheck == null)
                    {
                        ListWarehouseInventoryAdd.Add(WarehouseInventory);
                    }
                    else
                    {
                        ListWarehouseInventoryUpdate.Add(WarehouseInventory);
                    }
                }
            }
            await _WarehouseInventoryRepository.AddRangeAsync(ListWarehouseInventoryAdd);
            await _WarehouseInventoryRepository.UpdateRangeAsync(ListWarehouseInventoryUpdate);
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncWIP20261104ByCompanyIDAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CompanyID > 0)
            {
                var Now = GlobalHelper.InitializationDateTime;
                var CategoryDepartmentID = 23;
                switch (BaseParameter.CompanyID)
                {
                    case 17:
                        CategoryDepartmentID = 188;
                        break;
                }
                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.IsStock != true && o.CustomerID == CategoryDepartmentID).ToListAsync();
                var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).Distinct().ToList();
                var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ParentID ?? 0) && o.Active == true && o.MaterialID > 0 && o.Quantity > 0 && o.QuantityInventory > 0).ToListAsync();
                var ListTraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Code == "Material" && o.Note == null && !string.IsNullOrEmpty(o.Barcode) && o.Barcode.Contains("$$") && o.MaterialID > 0 && o.Quantity > 0 && o.QuantityGAP != 0).ToListAsync();
                var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.DateETD != null && o.DateETD.Value.Date > Now.Date).ToListAsync();
                var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).Distinct().ToList();
                var ListInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o => o.Active == true && ListInvoiceInputID.Contains(o.ParentID ?? 0) && o.MaterialID > 0).ToListAsync();
                var ListCompany = await _CompanyRepository.GetByCondition(o => o.ParentID == 11 && o.Active == true).ToListAsync();
                var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();

                var ParentID = GlobalHelper.WarehouseInventoryCode;
                var ListWarehouseInventory = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.ParentID == ParentID).ToListAsync();
                var ListWarehouseInventoryAdd = new List<WarehouseInventory>();
                var ListWarehouseInventoryUpdate = new List<WarehouseInventory>();


                var ListWarehouseInputDetailBarcodeMaterialID = ListWarehouseInputDetailBarcode.Select(o => o.MaterialID).Distinct().ToList();
                var ListTraceabilityHistoryMaterialID = ListTraceabilityHistory.Select(o => o.MaterialID).Distinct().ToList();
                var ListInvoiceInputDetailMaterialID = ListInvoiceInputDetail.Select(o => o.MaterialID).Distinct().ToList();
                var ListMaterialID = ListWarehouseInputDetailBarcode.Select(o => o.MaterialID).Union(ListTraceabilityHistory.Select(o => o.MaterialID)).Union(ListInvoiceInputDetail.Select(o => o.MaterialID)).Distinct().ToList();

                foreach (var MaterialID in ListMaterialID)
                {
                    if (MaterialID > 0)
                    {
                        var WarehouseInventory = new WarehouseInventory();
                        WarehouseInventory.Date = Now;
                        WarehouseInventory.ParentID = ParentID;
                        WarehouseInventory.CompanyID = BaseParameter.CompanyID;
                        WarehouseInventory.MaterialID = MaterialID;
                        WarehouseInventory.Note = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.MaterialID == WarehouseInventory.MaterialID && !string.IsNullOrEmpty(o.OriginalEquipmentManufacturer)).Select(o => o.OriginalEquipmentManufacturer).Distinct().ToList());
                        WarehouseInventory.Quantity01 = ListWarehouseInputDetailBarcode.Where(o => o.MaterialID == WarehouseInventory.MaterialID).Sum(o => o.QuantityInventory);

                        var ListTraceabilityHistory000 = new List<TraceabilityHistory>();
                        var ListTraceabilityHistory001 = ListTraceabilityHistory.Where(o => o.MaterialID == MaterialID).ToList();
                        var ListBarcode = ListTraceabilityHistory001.Select(o => o.Barcode).Distinct().ToList();
                        foreach (var Barcode in ListBarcode)
                        {
                            var TraceabilityHistory = new TraceabilityHistory();
                            TraceabilityHistory.Barcode = Barcode;
                            var ListTraceabilityHistory002 = ListTraceabilityHistory001.Where(o => o.Barcode == Barcode).ToList();
                            if (ListTraceabilityHistory002.Count > 0)
                            {
                                TraceabilityHistory.Quantity = ListTraceabilityHistory002[0].Quantity;
                                TraceabilityHistory.QuantityActual = ListTraceabilityHistory002.Sum(o => o.QuantityActual);
                                TraceabilityHistory.Quantity03 = ListTraceabilityHistory002.Sum(o => o.Quantity03);
                                TraceabilityHistory.QuantityGAP = TraceabilityHistory.Quantity - TraceabilityHistory.QuantityActual - TraceabilityHistory.Quantity03;
                                ListTraceabilityHistory000.Add(TraceabilityHistory);
                            }
                        }
                        WarehouseInventory.Quantity02 = ListTraceabilityHistory000.Sum(o => o.QuantityGAP);

                        WarehouseInventory.Quantity03 = ListInvoiceInputDetail.Where(o => o.MaterialID == WarehouseInventory.MaterialID).Sum(o => o.Quantity);
                        WarehouseInventory.Quantity00 = WarehouseInventory.Quantity01 + WarehouseInventory.Quantity02 + WarehouseInventory.Quantity03;
                        var Material = ListMaterial.Where(o => o.ID == WarehouseInventory.MaterialID).FirstOrDefault();
                        if (Material != null && Material.ID > 0)
                        {
                            WarehouseInventory.MaterialCode = Material.Code;
                            WarehouseInventory.Description = Material.CategoryFamilyName;
                        }
                        var WarehouseInventoryCheck = ListWarehouseInventory.Where(o => o.CompanyID == WarehouseInventory.CompanyID && o.ParentID == WarehouseInventory.ParentID && o.MaterialID == WarehouseInventory.MaterialID).FirstOrDefault();
                        if (WarehouseInventoryCheck == null)
                        {
                            ListWarehouseInventoryAdd.Add(WarehouseInventory);
                        }
                        else
                        {
                            WarehouseInventory.ID = WarehouseInventoryCheck.ID;
                            ListWarehouseInventoryUpdate.Add(WarehouseInventory);
                        }
                    }
                }

                await _WarehouseInventoryRepository.AddRangeAsync(ListWarehouseInventoryAdd);
                await _WarehouseInventoryRepository.UpdateRangeAsync(ListWarehouseInventoryUpdate);
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> SyncWIP20261104ByCompanyID_ListIDAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.ListID != null && BaseParameter.ListID.Count > 0)
            {
                var Now = GlobalHelper.InitializationDateTime;
                var CategoryDepartmentID = 23;
                switch (BaseParameter.CompanyID)
                {
                    case 17:
                        CategoryDepartmentID = 188;
                        break;
                }
                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.IsStock != true && o.CustomerID == CategoryDepartmentID).ToListAsync();
                var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).Distinct().ToList();
                var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ParentID ?? 0) && o.Active == true && o.MaterialID > 0 && BaseParameter.ListID.Contains(o.MaterialID ?? 0) && o.Quantity > 0 && o.QuantityInventory > 0).ToListAsync();
                var ListTraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Code == "Material" && o.Note == null && !string.IsNullOrEmpty(o.Barcode) && o.Barcode.Contains("$$") && o.MaterialID > 0 && BaseParameter.ListID.Contains(o.MaterialID ?? 0) && o.Quantity > 0 && o.QuantityGAP != 0).ToListAsync();
                var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.DateETD != null && o.DateETD.Value.Date > Now.Date).ToListAsync();
                var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).Distinct().ToList();
                var ListInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o => o.Active == true && ListInvoiceInputID.Contains(o.ParentID ?? 0) && o.MaterialID > 0 && BaseParameter.ListID.Contains(o.MaterialID ?? 0)).ToListAsync();
                var ListCompany = await _CompanyRepository.GetByCondition(o => o.ParentID == 11 && o.Active == true).ToListAsync();
                var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && BaseParameter.ListID.Contains(o.ID)).ToListAsync();

                var ParentID = GlobalHelper.WarehouseInventoryCode;
                var ListWarehouseInventory = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.ParentID == ParentID).ToListAsync();
                var ListWarehouseInventoryAdd = new List<WarehouseInventory>();
                var ListWarehouseInventoryUpdate = new List<WarehouseInventory>();


                var ListWarehouseInputDetailBarcodeMaterialID = ListWarehouseInputDetailBarcode.Select(o => o.MaterialID).Distinct().ToList();
                var ListTraceabilityHistoryMaterialID = ListTraceabilityHistory.Select(o => o.MaterialID).Distinct().ToList();
                var ListInvoiceInputDetailMaterialID = ListInvoiceInputDetail.Select(o => o.MaterialID).Distinct().ToList();
                var ListMaterialID = ListWarehouseInputDetailBarcode.Select(o => o.MaterialID).Union(ListTraceabilityHistory.Select(o => o.MaterialID)).Union(ListInvoiceInputDetail.Select(o => o.MaterialID)).Distinct().ToList();

                foreach (var MaterialID in ListMaterialID)
                {
                    if (MaterialID > 0)
                    {
                        var WarehouseInventory = new WarehouseInventory();
                        WarehouseInventory.Date = Now;
                        WarehouseInventory.ParentID = ParentID;
                        WarehouseInventory.CompanyID = BaseParameter.CompanyID;
                        WarehouseInventory.MaterialID = MaterialID;
                        WarehouseInventory.Note = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.MaterialID == WarehouseInventory.MaterialID && !string.IsNullOrEmpty(o.OriginalEquipmentManufacturer)).Select(o => o.OriginalEquipmentManufacturer).Distinct().ToList());
                        WarehouseInventory.Quantity01 = ListWarehouseInputDetailBarcode.Where(o => o.MaterialID == WarehouseInventory.MaterialID).Sum(o => o.QuantityInventory);

                        var ListTraceabilityHistory000 = new List<TraceabilityHistory>();
                        var ListTraceabilityHistory001 = ListTraceabilityHistory.Where(o => o.MaterialID == MaterialID).ToList();
                        var ListBarcode = ListTraceabilityHistory001.Select(o => o.Barcode).Distinct().ToList();
                        foreach (var Barcode in ListBarcode)
                        {
                            var TraceabilityHistory = new TraceabilityHistory();
                            TraceabilityHistory.Barcode = Barcode;
                            var ListTraceabilityHistory002 = ListTraceabilityHistory001.Where(o => o.Barcode == Barcode).ToList();
                            if (ListTraceabilityHistory002.Count > 0)
                            {
                                TraceabilityHistory.Quantity = ListTraceabilityHistory002[0].Quantity;
                                TraceabilityHistory.QuantityActual = ListTraceabilityHistory002.Sum(o => o.QuantityActual);
                                TraceabilityHistory.Quantity03 = ListTraceabilityHistory002.Sum(o => o.Quantity03);
                                TraceabilityHistory.QuantityGAP = TraceabilityHistory.Quantity - TraceabilityHistory.QuantityActual - TraceabilityHistory.Quantity03;
                                ListTraceabilityHistory000.Add(TraceabilityHistory);
                            }
                        }
                        WarehouseInventory.Quantity02 = ListTraceabilityHistory000.Sum(o => o.QuantityGAP);

                        WarehouseInventory.Quantity03 = ListInvoiceInputDetail.Where(o => o.MaterialID == WarehouseInventory.MaterialID).Sum(o => o.Quantity);
                        WarehouseInventory.Quantity00 = WarehouseInventory.Quantity01 + WarehouseInventory.Quantity02 + WarehouseInventory.Quantity03;
                        var Material = ListMaterial.Where(o => o.ID == WarehouseInventory.MaterialID).FirstOrDefault();
                        if (Material != null && Material.ID > 0)
                        {
                            WarehouseInventory.MaterialCode = Material.Code;
                            WarehouseInventory.Description = Material.CategoryFamilyName;
                        }
                        var WarehouseInventoryCheck = ListWarehouseInventory.Where(o => o.CompanyID == WarehouseInventory.CompanyID && o.ParentID == WarehouseInventory.ParentID && o.MaterialID == WarehouseInventory.MaterialID).FirstOrDefault();
                        if (WarehouseInventoryCheck == null)
                        {
                            ListWarehouseInventoryAdd.Add(WarehouseInventory);
                        }
                        else
                        {
                            WarehouseInventory.ID = WarehouseInventoryCheck.ID;
                            ListWarehouseInventoryUpdate.Add(WarehouseInventory);
                        }
                    }
                }

                await _WarehouseInventoryRepository.AddRangeAsync(ListWarehouseInventoryAdd);
                await _WarehouseInventoryRepository.UpdateRangeAsync(ListWarehouseInventoryUpdate);
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetWIP20261104ByCompanyIDAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            if (BaseParameter.CompanyID > 0)
            {
                var ParentID = GlobalHelper.WarehouseInventoryCode;
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.ParentID == ParentID).ToListAsync();
                if (BaseParameter.Active == true)
                {
                    result.List = result.List.Where(o => o.Quantity00 > 0).ToList();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetWIP20261206ByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            result.List = new List<WarehouseInventory>();
            if (BaseParameter.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.CategoryDepartmentID = 23;
                switch (BaseParameter.CompanyID)
                {
                    case 17:
                        BaseParameter.CategoryDepartmentID = 188;
                        break;
                }
                BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();

                var ListProductionOrder = await _ProductionOrderRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                var ListProductionOrderID = ListProductionOrder.Select(o => o.ID).Distinct().ToList();
                var ListProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByCondition(o => o.Active == true && ListProductionOrderID.Contains(o.ParentID ?? 0) && o.MaterialCode == BaseParameter.SearchString).ToListAsync();
                var ListProductionOrderProductionPlanID = ListProductionOrderProductionPlan.Select(o => o.ID).Distinct().ToList();
                var ListProductionOrderOutputSchedule = await _ProductionOrderOutputScheduleRepository.GetByCondition(o => o.Active == true && ListProductionOrderProductionPlanID.Contains(o.ProductionOrderProductionPlanID ?? 0) && o.Begin != null && o.Begin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Begin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                var ListWorkOrder = ListProductionOrderOutputSchedule.Select(o => o.Code).Distinct().ToList();

                var ListBOMID = ListProductionOrderProductionPlan.Select(o => o.BOMID).Distinct().ToList();
                var ListBOM = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ID)).ToListAsync();
                if (ListBOM.Count > 0)
                {
                    var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => o.Active == true && ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                    ListBOMDetail = ListBOMDetail.OrderBy(o => o.ParentID).ThenBy(o => o.Code).ThenBy(o => o.Description).ThenBy(o => o.Name).ToList();
                    var ListBOMDetailMaterialID02 = ListBOMDetail.Select(o => o.MaterialID02).Distinct().ToList();

                    var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.DateETD != null && o.DateETD.Value.Date > BaseParameter.DateEnd.Value.Date).ToListAsync();
                    var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).Distinct().ToList();
                    var ListInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o => o.Active == true && ListInvoiceInputID.Contains(o.ParentID ?? 0)).ToListAsync();

                    var ListWarehouseInputDetailBarcodeInput = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListBOMDetailMaterialID02.Contains(o.MaterialID ?? 0) && o.DateScan != null && o.DateScan.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateScan.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    var ListWarehouseInputDetailBarcodeStock = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListBOMDetailMaterialID02.Contains(o.MaterialID ?? 0) && o.QuantityInventory > 0).ToListAsync();

                    var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.IsComplete == true && ListProductionOrderID.Contains(o.ParentID ?? 0) && ListWorkOrder.Contains(o.WorkOrder)).ToListAsync();
                    var ListWarehouseOutputID = ListWarehouseOutput.Select(o => o.ID).Distinct().ToList();
                    var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Quantity > 0 && o.Active == true && ListWarehouseOutputID.Contains(o.ParentID ?? 0) && ListBOMDetailMaterialID02.Contains(o.MaterialID ?? 0)).ToListAsync();
                    var ListWarehouseOutputIsConfirm = ListWarehouseOutput.Where(o => o.IsConfirm == true).ToList();
                    var ListWarehouseOutputIsConfirmID = ListWarehouseOutputIsConfirm.Select(o => o.ID).Distinct().ToList();
                    var ListWarehouseOutputDetailBarcodeIsConfirm = ListWarehouseOutputDetailBarcode.Where(o => ListWarehouseOutputIsConfirmID.Contains(o.ParentID ?? 0)).ToList();

                    var Listtdpdmtim = await _tdpdmtimRepository.GetByCondition(o => ListProductionOrderID.Contains(o.POID ?? 0) && ListWorkOrder.Contains(o.WorkOrder)).ToListAsync();

                    var Listtrackmtim = await _trackmtimRepository.GetByCondition(o => o.RACKCODE == "OUTPUT" && ListProductionOrderID.Contains(o.POID ?? 0) && ListWorkOrder.Contains(o.WorkOrder)).ToListAsync();
                    var ListtrackmtimLEAD_NM = Listtrackmtim.Select(o => o.LEAD_NM).Distinct().ToList();

                    var ListBOMCuttingList = await _BOMRepository.GetByCondition(o => o.Active == true && ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                    var ListBOMCuttingListID = ListBOMCuttingList.Select(o => o.ID).Distinct().ToList();
                    var ListBOMDetailCuttingList = await _BOMDetailRepository.GetByCondition(o => o.Active == true && ListBOMCuttingListID.Contains(o.ParentID ?? 0)).ToListAsync();

                    foreach (var BOMDetail in ListBOMDetail)
                    {

                        var BOM = ListBOM.Where(o => o.ID == BOMDetail.ParentID).FirstOrDefault();
                        if (BOM != null && BOM.ID > 0)
                        {
                            var WarehouseInventory = new WarehouseInventory();
                            WarehouseInventory.ParentID = BOM.ID;
                            WarehouseInventory.ParentName = BOM.MaterialCode;
                            WarehouseInventory.Display = BOM.Code;
                            WarehouseInventory.Note = BOM.Version;
                            WarehouseInventory.FileName = BOM.OriginalEquipmentManufacturer;

                            WarehouseInventory.MaterialID = BOMDetail.MaterialID02;
                            WarehouseInventory.MaterialCode = BOMDetail.MaterialCode02;
                            WarehouseInventory.Name = BOMDetail.Name;
                            WarehouseInventory.Code = BOMDetail.Code;
                            WarehouseInventory.Description = BOMDetail.Description;
                            WarehouseInventory.Quantity01 = BOMDetail.Quantity02;

                            var ListInvoiceInputDetailSub = ListInvoiceInputDetail.Where(o => o.MaterialID == WarehouseInventory.MaterialID).ToList();
                            WarehouseInventory.Quantity02 = ListInvoiceInputDetailSub.Sum(o => o.Quantity);

                            var ListWarehouseInputDetailBarcodeInputSub = ListWarehouseInputDetailBarcodeInput.Where(o => o.MaterialID == WarehouseInventory.MaterialID).ToList();
                            WarehouseInventory.Quantity03 = ListWarehouseInputDetailBarcodeInputSub.Sum(o => o.Quantity);

                            var ListWarehouseInputDetailBarcodeStockSub = ListWarehouseInputDetailBarcodeStock.Where(o => o.MaterialID == WarehouseInventory.MaterialID).ToList();
                            WarehouseInventory.Quantity04 = ListWarehouseInputDetailBarcodeStockSub.Sum(o => o.QuantityInventory);

                            var ListWarehouseOutputDetailBarcodeSub = ListWarehouseOutputDetailBarcode.Where(o => o.MaterialID == WarehouseInventory.MaterialID).ToList();
                            WarehouseInventory.Quantity05 = ListWarehouseOutputDetailBarcodeSub.Sum(o => o.Quantity);

                            var ListWarehouseOutputDetailBarcodeIsConfirmSub = ListWarehouseOutputDetailBarcodeIsConfirm.Where(o => o.MaterialID == WarehouseInventory.MaterialID).ToList();
                            WarehouseInventory.Quantity06 = ListWarehouseOutputDetailBarcodeIsConfirmSub.Sum(o => o.Quantity);

                            WarehouseInventory.Quantity07 = WarehouseInventory.Quantity05 - WarehouseInventory.Quantity06;

                            WarehouseInventory.Quantity08 = 0;
                            WarehouseInventory.Quantity09 = 0;
                            WarehouseInventory.Quantity10 = 0;
                            WarehouseInventory.Quantity11 = 0;
                            var ListtdpdmtimSub = Listtdpdmtim.Where(o => o.BOMID == WarehouseInventory.ParentID).ToList();
                            WarehouseInventory.Quantity09 = ListtdpdmtimSub.Count;
                            var WarehouseInventoryCode = WarehouseInventory.Code ?? GlobalHelper.InitializationString;
                            WarehouseInventoryCode = WarehouseInventoryCode.ToLower();
                            if (WarehouseInventoryCode.Contains("cut"))
                            {
                                var ListBOMCuttingListSub = ListBOMCuttingList.Where(o => o.ParentID == WarehouseInventory.ParentID && o.ParentID01 == null).ToList();
                                foreach (var BOMCuttingList in ListBOMCuttingListSub)
                                {
                                    var ListtrackmtimSub = Listtrackmtim.Where(o => o.BOMID == WarehouseInventory.ParentID && o.LEAD_NM == BOMCuttingList.MaterialCode).ToList();
                                    var BOMDetailCuttingList = new BOMDetail();
                                    if (BOMCuttingList.IsLeadNo == true)
                                    {
                                        BOMDetailCuttingList = ListBOMDetailCuttingList.Where(o => o.ParentID == BOMCuttingList.ID && o.MaterialID02 == WarehouseInventory.MaterialID).FirstOrDefault();
                                        if (BOMDetailCuttingList != null && BOMDetailCuttingList.ID > 0)
                                        {
                                            var Quantity = WarehouseInventory.Quantity01 * BOMCuttingList.Quantity * (decimal)ListtrackmtimSub.Sum(o => o.QTY);
                                            WarehouseInventory.Quantity08 = WarehouseInventory.Quantity08 + Quantity;
                                        }
                                    }
                                    if (BOMCuttingList.IsSPST == true)
                                    {
                                        var ListBOMCuttingListSubSub = ListBOMCuttingList.Where(o => o.ParentID01 == BOMCuttingList.ID && o.IsLeadNo == true).ToList();
                                        foreach (var BOMCuttingListSubSub in ListBOMCuttingListSubSub)
                                        {
                                            BOMDetailCuttingList = ListBOMDetailCuttingList.Where(o => o.ParentID == BOMCuttingListSubSub.ID && o.MaterialID02 == WarehouseInventory.MaterialID).FirstOrDefault();
                                            if (BOMDetailCuttingList != null && BOMDetailCuttingList.ID > 0)
                                            {
                                                var Quantity = WarehouseInventory.Quantity01 * BOMCuttingListSubSub.Quantity * (decimal)ListtrackmtimSub.Sum(o => o.QTY);
                                                WarehouseInventory.Quantity08 = WarehouseInventory.Quantity08 + Quantity;
                                            }
                                        }
                                    }
                                }
                                WarehouseInventory.Quantity10 = WarehouseInventory.Quantity06 - WarehouseInventory.Quantity08;
                            }
                            else
                            {
                                var Quantity = BOMDetail.Quantity02 * ListtdpdmtimSub.Count;
                                WarehouseInventory.Quantity11 = WarehouseInventory.Quantity06 - Quantity;
                            }

                            result.List.Add(WarehouseInventory);
                        }

                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInventory>> GetIQCByCompanyID_Begin_EndToListAsync(BaseParameter<WarehouseInventory> BaseParameter)
        {
            var result = new BaseResult<WarehouseInventory>();
            result.List = new List<WarehouseInventory>();
            result.BaseModel = new WarehouseInventory();
            if (BaseParameter.CompanyID > 0)
            {
                var type = result.BaseModel.GetType();
                BaseParameter.CategoryDepartmentID = 23;
                switch (BaseParameter.CompanyID)
                {
                    case 17:
                        BaseParameter.CategoryDepartmentID = 188;
                        break;
                }
                BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;
                var DayTotalOfMonth = DateTime.DaysInMonth(BaseParameter.DateBegin.Value.Year, BaseParameter.DateBegin.Value.Month);
                var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && o.Active == true && o.IsQC == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.UpdateDate != null && o.UpdateDate.Value.Year == BaseParameter.DateBegin.Value.Year && o.UpdateDate.Value.Month == BaseParameter.DateBegin.Value.Month).ToListAsync();
                var ListMaterialID = ListWarehouseInputDetailBarcode.Select(o => o.MaterialID).Distinct().ToList();


                foreach (var MaterialID in ListMaterialID)
                {
                    var WarehouseInventory = new WarehouseInventory();
                    WarehouseInventory.SortOrder = 10;

                    WarehouseInventory.MaterialID = MaterialID;
                    var ListWarehouseInputDetailBarcodeSub = ListWarehouseInputDetailBarcode.Where(o => o.MaterialID == MaterialID).ToList();
                    if (ListWarehouseInputDetailBarcodeSub.Count > 0)
                    {
                        var WarehouseInputDetailBarcode = ListWarehouseInputDetailBarcodeSub[0];
                        WarehouseInventory.Code = WarehouseInputDetailBarcode.MaterialName;
                        WarehouseInventory.Name = WarehouseInputDetailBarcode.Name;
                        WarehouseInventory.ParentName = string.Join(";", ListWarehouseInputDetailBarcodeSub.Select(o => o.ParentName).Distinct().ToList());
                        WarehouseInventory.Description = string.Join(";", ListWarehouseInputDetailBarcodeSub.Select(o => o.OriginalEquipmentManufacturer).Distinct().ToList());

                        WarehouseInventory.Quantity00 = 0;
                        WarehouseInventory.QuantityInput00 = 0;
                        WarehouseInventory.QuantityOutput00 = 0;
                        WarehouseInventory.QuantityBegin = 0;
                        WarehouseInventory.QuantityEnd = 0;
                        WarehouseInventory.QuantityStock = 0;

                        for (var i = 1; i <= DayTotalOfMonth; i++)
                        {
                            var Day = i.ToString("D2");
                            var Month = BaseParameter.DateBegin.Value.Month.ToString("D2");
                            WarehouseInventory.Display = Day + "/" + Month + "/" + BaseParameter.DateBegin.Value.Year;

                            var InputName = $"Input{i:D2}";
                            var proInput = type.GetProperty(InputName);
                            if (proInput != null && proInput.CanWrite)
                            {
                                proInput.SetValue(WarehouseInventory, WarehouseInventory.Display);
                            }

                            var ListWarehouseInputDetailBarcodeSubSub = new List<WarehouseInputDetailBarcode>();
                            try
                            {
                                var Date = new DateTime(BaseParameter.DateBegin.Value.Year, BaseParameter.DateBegin.Value.Month, i);
                                WarehouseInventory.Note = GlobalHelper.GetDateNameByDateTime(Date);
                                var OutputName = $"Output{i:D2}";
                                var proOutput = type.GetProperty(OutputName);
                                if (proOutput != null && proOutput.CanWrite)
                                {
                                    proOutput.SetValue(WarehouseInventory, WarehouseInventory.Note);
                                }
                                ListWarehouseInputDetailBarcodeSubSub = ListWarehouseInputDetailBarcodeSub.Where(o => o.UpdateDate != null && o.UpdateDate.Value.Date == Date.Date).ToList();
                            }
                            catch
                            {
                            }
                            decimal? Quantity = 0;
                            decimal? QuantityInput = 0;
                            decimal? QuantityOutput = 0;
                            decimal? QuantityBegin = 0;
                            decimal? QuantityEnd = 0;
                            decimal? QuantityStock = 0;

                            var QuantityName = $"Quantity{i:D2}";
                            var proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanWrite)
                            {
                                Quantity = ListWarehouseInputDetailBarcodeSubSub.Count;
                                proQuantity.SetValue(WarehouseInventory, Quantity);
                            }

                            QuantityName = $"QuantityInput{i:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanWrite)
                            {
                                QuantityInput = ListWarehouseInputDetailBarcodeSubSub.Where(o => o.QuantityIQCNG > 0).ToList().Count;
                                proQuantity.SetValue(WarehouseInventory, QuantityInput);
                            }

                            QuantityName = $"QuantityOutput{i:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanWrite)
                            {
                                if (Quantity > 0)
                                {
                                    QuantityOutput = (QuantityInput * 100) / Quantity;
                                }
                                proQuantity.SetValue(WarehouseInventory, QuantityOutput);
                            }

                            QuantityName = $"QuantityBegin{i:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanWrite)
                            {
                                QuantityBegin = ListWarehouseInputDetailBarcodeSubSub.Sum(o => o.Quantity);
                                proQuantity.SetValue(WarehouseInventory, QuantityBegin);
                            }

                            QuantityName = $"QuantityEnd{i:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanWrite)
                            {
                                QuantityEnd = ListWarehouseInputDetailBarcodeSubSub.Sum(o => o.QuantityIQCNG);
                                proQuantity.SetValue(WarehouseInventory, QuantityEnd);
                            }

                            QuantityName = $"QuantityStock{i:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanWrite)
                            {
                                if (QuantityBegin > 0)
                                {
                                    QuantityStock = (QuantityEnd * 100) / QuantityBegin;
                                }
                                proQuantity.SetValue(WarehouseInventory, QuantityStock);
                            }

                            WarehouseInventory.Quantity00 = WarehouseInventory.Quantity00 + Quantity;
                            WarehouseInventory.QuantityInput00 = WarehouseInventory.QuantityInput00 + QuantityInput;
                            WarehouseInventory.QuantityOutput00 = WarehouseInventory.QuantityOutput00 + QuantityOutput;
                            WarehouseInventory.QuantityBegin = WarehouseInventory.QuantityBegin + QuantityBegin;
                            WarehouseInventory.QuantityEnd = WarehouseInventory.QuantityEnd + QuantityEnd;
                            WarehouseInventory.QuantityStock = WarehouseInventory.QuantityStock + QuantityStock;
                        }
                    }
                    result.List.Add(WarehouseInventory);
                }

                result.List01 = new List<WarehouseInventory>();
                if (result.List != null && result.List.Count > 0)
                {
                    var WarehouseInventorySum = new WarehouseInventory();
                    WarehouseInventorySum.SortOrder = 1;
                    WarehouseInventorySum.Code = "SUM";
                    WarehouseInventorySum.Name = "SUM";
                    WarehouseInventorySum.ParentName = "SUM";
                    WarehouseInventorySum.Description = "SUM";
                    WarehouseInventorySum.Quantity00 = result.List.Sum(o => o.Quantity00);
                    WarehouseInventorySum.QuantityInput00 = result.List.Sum(o => o.QuantityInput00);
                    WarehouseInventorySum.QuantityOutput00 = result.List.Sum(o => o.QuantityOutput00);
                    WarehouseInventorySum.QuantityBegin = result.List.Sum(o => o.QuantityBegin);
                    WarehouseInventorySum.QuantityEnd = result.List.Sum(o => o.QuantityEnd);
                    WarehouseInventorySum.QuantityStock = result.List.Sum(o => o.QuantityStock);


                    WarehouseInventorySum.Input01 = result.List[0].Input01;
                    WarehouseInventorySum.Output01 = result.List[0].Output01;
                    WarehouseInventorySum.Quantity01 = result.List.Sum(o => o.Quantity01);
                    WarehouseInventorySum.QuantityInput01 = result.List.Sum(o => o.QuantityInput01);
                    WarehouseInventorySum.QuantityOutput01 = result.List.Sum(o => o.QuantityOutput01);
                    WarehouseInventorySum.QuantityBegin01 = result.List.Sum(o => o.QuantityBegin01);
                    WarehouseInventorySum.QuantityEnd01 = result.List.Sum(o => o.QuantityEnd01);
                    WarehouseInventorySum.QuantityStock01 = result.List.Sum(o => o.QuantityStock01);

                    WarehouseInventorySum.Input02 = result.List[0].Input02;
                    WarehouseInventorySum.Output02 = result.List[0].Output02;
                    WarehouseInventorySum.Quantity02 = result.List.Sum(o => o.Quantity02);
                    WarehouseInventorySum.QuantityInput02 = result.List.Sum(o => o.QuantityInput02);
                    WarehouseInventorySum.QuantityOutput02 = result.List.Sum(o => o.QuantityOutput02);
                    WarehouseInventorySum.QuantityBegin02 = result.List.Sum(o => o.QuantityBegin02);
                    WarehouseInventorySum.QuantityEnd02 = result.List.Sum(o => o.QuantityEnd02);
                    WarehouseInventorySum.QuantityStock02 = result.List.Sum(o => o.QuantityStock02);

                    WarehouseInventorySum.Input03 = result.List[0].Input03;
                    WarehouseInventorySum.Output03 = result.List[0].Output03;
                    WarehouseInventorySum.Quantity03 = result.List.Sum(o => o.Quantity03);
                    WarehouseInventorySum.QuantityInput03 = result.List.Sum(o => o.QuantityInput03);
                    WarehouseInventorySum.QuantityOutput03 = result.List.Sum(o => o.QuantityOutput03);
                    WarehouseInventorySum.QuantityBegin03 = result.List.Sum(o => o.QuantityBegin03);
                    WarehouseInventorySum.QuantityEnd03 = result.List.Sum(o => o.QuantityEnd03);
                    WarehouseInventorySum.QuantityStock03 = result.List.Sum(o => o.QuantityStock03);

                    WarehouseInventorySum.Input04 = result.List[0].Input04;
                    WarehouseInventorySum.Output04 = result.List[0].Output04;
                    WarehouseInventorySum.Quantity04 = result.List.Sum(o => o.Quantity04);
                    WarehouseInventorySum.QuantityInput04 = result.List.Sum(o => o.QuantityInput04);
                    WarehouseInventorySum.QuantityOutput04 = result.List.Sum(o => o.QuantityOutput04);
                    WarehouseInventorySum.QuantityBegin04 = result.List.Sum(o => o.QuantityBegin04);
                    WarehouseInventorySum.QuantityEnd04 = result.List.Sum(o => o.QuantityEnd04);
                    WarehouseInventorySum.QuantityStock04 = result.List.Sum(o => o.QuantityStock04);

                    WarehouseInventorySum.Input05 = result.List[0].Input05;
                    WarehouseInventorySum.Output05 = result.List[0].Output05;
                    WarehouseInventorySum.Quantity05 = result.List.Sum(o => o.Quantity05);
                    WarehouseInventorySum.QuantityInput05 = result.List.Sum(o => o.QuantityInput05);
                    WarehouseInventorySum.QuantityOutput05 = result.List.Sum(o => o.QuantityOutput05);
                    WarehouseInventorySum.QuantityBegin05 = result.List.Sum(o => o.QuantityBegin05);
                    WarehouseInventorySum.QuantityEnd05 = result.List.Sum(o => o.QuantityEnd05);
                    WarehouseInventorySum.QuantityStock05 = result.List.Sum(o => o.QuantityStock05);

                    WarehouseInventorySum.Input06 = result.List[0].Input06;
                    WarehouseInventorySum.Output06 = result.List[0].Output06;
                    WarehouseInventorySum.Quantity06 = result.List.Sum(o => o.Quantity06);
                    WarehouseInventorySum.QuantityInput06 = result.List.Sum(o => o.QuantityInput06);
                    WarehouseInventorySum.QuantityOutput06 = result.List.Sum(o => o.QuantityOutput06);
                    WarehouseInventorySum.QuantityBegin06 = result.List.Sum(o => o.QuantityBegin06);
                    WarehouseInventorySum.QuantityEnd06 = result.List.Sum(o => o.QuantityEnd06);
                    WarehouseInventorySum.QuantityStock06 = result.List.Sum(o => o.QuantityStock06);

                    WarehouseInventorySum.Input07 = result.List[0].Input07;
                    WarehouseInventorySum.Output07 = result.List[0].Output07;
                    WarehouseInventorySum.Quantity07 = result.List.Sum(o => o.Quantity07);
                    WarehouseInventorySum.QuantityInput07 = result.List.Sum(o => o.QuantityInput07);
                    WarehouseInventorySum.QuantityOutput07 = result.List.Sum(o => o.QuantityOutput07);
                    WarehouseInventorySum.QuantityBegin07 = result.List.Sum(o => o.QuantityBegin07);
                    WarehouseInventorySum.QuantityEnd07 = result.List.Sum(o => o.QuantityEnd07);
                    WarehouseInventorySum.QuantityStock07 = result.List.Sum(o => o.QuantityStock07);

                    WarehouseInventorySum.Input08 = result.List[0].Input08;
                    WarehouseInventorySum.Output08 = result.List[0].Output08;
                    WarehouseInventorySum.Quantity08 = result.List.Sum(o => o.Quantity08);
                    WarehouseInventorySum.QuantityInput08 = result.List.Sum(o => o.QuantityInput08);
                    WarehouseInventorySum.QuantityOutput08 = result.List.Sum(o => o.QuantityOutput08);
                    WarehouseInventorySum.QuantityBegin08 = result.List.Sum(o => o.QuantityBegin08);
                    WarehouseInventorySum.QuantityEnd08 = result.List.Sum(o => o.QuantityEnd08);
                    WarehouseInventorySum.QuantityStock08 = result.List.Sum(o => o.QuantityStock08);

                    WarehouseInventorySum.Input09 = result.List[0].Input09;
                    WarehouseInventorySum.Output09 = result.List[0].Output09;
                    WarehouseInventorySum.Quantity09 = result.List.Sum(o => o.Quantity09);
                    WarehouseInventorySum.QuantityInput09 = result.List.Sum(o => o.QuantityInput09);
                    WarehouseInventorySum.QuantityOutput09 = result.List.Sum(o => o.QuantityOutput09);
                    WarehouseInventorySum.QuantityBegin09 = result.List.Sum(o => o.QuantityBegin09);
                    WarehouseInventorySum.QuantityEnd09 = result.List.Sum(o => o.QuantityEnd09);
                    WarehouseInventorySum.QuantityStock09 = result.List.Sum(o => o.QuantityStock09);

                    WarehouseInventorySum.Input10 = result.List[0].Input10;
                    WarehouseInventorySum.Output10 = result.List[0].Output10;
                    WarehouseInventorySum.Quantity10 = result.List.Sum(o => o.Quantity10);
                    WarehouseInventorySum.QuantityInput10 = result.List.Sum(o => o.QuantityInput10);
                    WarehouseInventorySum.QuantityOutput10 = result.List.Sum(o => o.QuantityOutput10);
                    WarehouseInventorySum.QuantityBegin10 = result.List.Sum(o => o.QuantityBegin10);
                    WarehouseInventorySum.QuantityEnd10 = result.List.Sum(o => o.QuantityEnd10);
                    WarehouseInventorySum.QuantityStock10 = result.List.Sum(o => o.QuantityStock10);

                    WarehouseInventorySum.Input11 = result.List[0].Input11;
                    WarehouseInventorySum.Output11 = result.List[0].Output11;
                    WarehouseInventorySum.Quantity11 = result.List.Sum(o => o.Quantity11);
                    WarehouseInventorySum.QuantityInput11 = result.List.Sum(o => o.QuantityInput11);
                    WarehouseInventorySum.QuantityOutput11 = result.List.Sum(o => o.QuantityOutput11);
                    WarehouseInventorySum.QuantityBegin11 = result.List.Sum(o => o.QuantityBegin11);
                    WarehouseInventorySum.QuantityEnd11 = result.List.Sum(o => o.QuantityEnd11);
                    WarehouseInventorySum.QuantityStock11 = result.List.Sum(o => o.QuantityStock11);

                    WarehouseInventorySum.Input12 = result.List[0].Input12;
                    WarehouseInventorySum.Output12 = result.List[0].Output12;
                    WarehouseInventorySum.Quantity12 = result.List.Sum(o => o.Quantity12);
                    WarehouseInventorySum.QuantityInput12 = result.List.Sum(o => o.QuantityInput12);
                    WarehouseInventorySum.QuantityOutput12 = result.List.Sum(o => o.QuantityOutput12);
                    WarehouseInventorySum.QuantityBegin12 = result.List.Sum(o => o.QuantityBegin12);
                    WarehouseInventorySum.QuantityEnd12 = result.List.Sum(o => o.QuantityEnd12);
                    WarehouseInventorySum.QuantityStock12 = result.List.Sum(o => o.QuantityStock12);

                    WarehouseInventorySum.Input13 = result.List[0].Input13;
                    WarehouseInventorySum.Output13 = result.List[0].Output13;
                    WarehouseInventorySum.Quantity13 = result.List.Sum(o => o.Quantity13);
                    WarehouseInventorySum.QuantityInput13 = result.List.Sum(o => o.QuantityInput13);
                    WarehouseInventorySum.QuantityOutput13 = result.List.Sum(o => o.QuantityOutput13);
                    WarehouseInventorySum.QuantityBegin13 = result.List.Sum(o => o.QuantityBegin13);
                    WarehouseInventorySum.QuantityEnd13 = result.List.Sum(o => o.QuantityEnd13);
                    WarehouseInventorySum.QuantityStock13 = result.List.Sum(o => o.QuantityStock13);

                    WarehouseInventorySum.Input14 = result.List[0].Input14;
                    WarehouseInventorySum.Output14 = result.List[0].Output14;
                    WarehouseInventorySum.Quantity14 = result.List.Sum(o => o.Quantity14);
                    WarehouseInventorySum.QuantityInput14 = result.List.Sum(o => o.QuantityInput14);
                    WarehouseInventorySum.QuantityOutput14 = result.List.Sum(o => o.QuantityOutput14);
                    WarehouseInventorySum.QuantityBegin14 = result.List.Sum(o => o.QuantityBegin14);
                    WarehouseInventorySum.QuantityEnd14 = result.List.Sum(o => o.QuantityEnd14);
                    WarehouseInventorySum.QuantityStock14 = result.List.Sum(o => o.QuantityStock14);

                    WarehouseInventorySum.Input15 = result.List[0].Input15;
                    WarehouseInventorySum.Output15 = result.List[0].Output15;
                    WarehouseInventorySum.Quantity15 = result.List.Sum(o => o.Quantity15);
                    WarehouseInventorySum.QuantityInput15 = result.List.Sum(o => o.QuantityInput15);
                    WarehouseInventorySum.QuantityOutput15 = result.List.Sum(o => o.QuantityOutput15);
                    WarehouseInventorySum.QuantityBegin15 = result.List.Sum(o => o.QuantityBegin15);
                    WarehouseInventorySum.QuantityEnd15 = result.List.Sum(o => o.QuantityEnd15);
                    WarehouseInventorySum.QuantityStock15 = result.List.Sum(o => o.QuantityStock15);

                    WarehouseInventorySum.Input16 = result.List[0].Input16;
                    WarehouseInventorySum.Output16 = result.List[0].Output16;
                    WarehouseInventorySum.Quantity16 = result.List.Sum(o => o.Quantity16);
                    WarehouseInventorySum.QuantityInput16 = result.List.Sum(o => o.QuantityInput16);
                    WarehouseInventorySum.QuantityOutput16 = result.List.Sum(o => o.QuantityOutput16);
                    WarehouseInventorySum.QuantityBegin16 = result.List.Sum(o => o.QuantityBegin16);
                    WarehouseInventorySum.QuantityEnd16 = result.List.Sum(o => o.QuantityEnd16);
                    WarehouseInventorySum.QuantityStock16 = result.List.Sum(o => o.QuantityStock16);

                    WarehouseInventorySum.Input17 = result.List[0].Input17;
                    WarehouseInventorySum.Output17 = result.List[0].Output17;
                    WarehouseInventorySum.Quantity17 = result.List.Sum(o => o.Quantity17);
                    WarehouseInventorySum.QuantityInput17 = result.List.Sum(o => o.QuantityInput17);
                    WarehouseInventorySum.QuantityOutput17 = result.List.Sum(o => o.QuantityOutput17);
                    WarehouseInventorySum.QuantityBegin17 = result.List.Sum(o => o.QuantityBegin17);
                    WarehouseInventorySum.QuantityEnd17 = result.List.Sum(o => o.QuantityEnd17);
                    WarehouseInventorySum.QuantityStock17 = result.List.Sum(o => o.QuantityStock17);

                    WarehouseInventorySum.Input18 = result.List[0].Input18;
                    WarehouseInventorySum.Output18 = result.List[0].Output18;
                    WarehouseInventorySum.Quantity18 = result.List.Sum(o => o.Quantity18);
                    WarehouseInventorySum.QuantityInput18 = result.List.Sum(o => o.QuantityInput18);
                    WarehouseInventorySum.QuantityOutput18 = result.List.Sum(o => o.QuantityOutput18);
                    WarehouseInventorySum.QuantityBegin18 = result.List.Sum(o => o.QuantityBegin18);
                    WarehouseInventorySum.QuantityEnd18 = result.List.Sum(o => o.QuantityEnd18);
                    WarehouseInventorySum.QuantityStock18 = result.List.Sum(o => o.QuantityStock18);

                    WarehouseInventorySum.Input19 = result.List[0].Input19;
                    WarehouseInventorySum.Output19 = result.List[0].Output19;
                    WarehouseInventorySum.Quantity19 = result.List.Sum(o => o.Quantity19);
                    WarehouseInventorySum.QuantityInput19 = result.List.Sum(o => o.QuantityInput19);
                    WarehouseInventorySum.QuantityOutput19 = result.List.Sum(o => o.QuantityOutput19);
                    WarehouseInventorySum.QuantityBegin19 = result.List.Sum(o => o.QuantityBegin19);
                    WarehouseInventorySum.QuantityEnd19 = result.List.Sum(o => o.QuantityEnd19);
                    WarehouseInventorySum.QuantityStock19 = result.List.Sum(o => o.QuantityStock19);

                    WarehouseInventorySum.Input20 = result.List[0].Input20;
                    WarehouseInventorySum.Output20 = result.List[0].Output20;
                    WarehouseInventorySum.Quantity20 = result.List.Sum(o => o.Quantity20);
                    WarehouseInventorySum.QuantityInput20 = result.List.Sum(o => o.QuantityInput20);
                    WarehouseInventorySum.QuantityOutput20 = result.List.Sum(o => o.QuantityOutput20);
                    WarehouseInventorySum.QuantityBegin20 = result.List.Sum(o => o.QuantityBegin20);
                    WarehouseInventorySum.QuantityEnd20 = result.List.Sum(o => o.QuantityEnd20);
                    WarehouseInventorySum.QuantityStock20 = result.List.Sum(o => o.QuantityStock20);

                    WarehouseInventorySum.Input21 = result.List[0].Input21;
                    WarehouseInventorySum.Output21 = result.List[0].Output21;
                    WarehouseInventorySum.Quantity21 = result.List.Sum(o => o.Quantity21);
                    WarehouseInventorySum.QuantityInput21 = result.List.Sum(o => o.QuantityInput21);
                    WarehouseInventorySum.QuantityOutput21 = result.List.Sum(o => o.QuantityOutput21);
                    WarehouseInventorySum.QuantityBegin21 = result.List.Sum(o => o.QuantityBegin21);
                    WarehouseInventorySum.QuantityEnd21 = result.List.Sum(o => o.QuantityEnd21);
                    WarehouseInventorySum.QuantityStock21 = result.List.Sum(o => o.QuantityStock21);

                    WarehouseInventorySum.Input22 = result.List[0].Input22;
                    WarehouseInventorySum.Output22 = result.List[0].Output22;
                    WarehouseInventorySum.Quantity22 = result.List.Sum(o => o.Quantity22);
                    WarehouseInventorySum.QuantityInput22 = result.List.Sum(o => o.QuantityInput22);
                    WarehouseInventorySum.QuantityOutput22 = result.List.Sum(o => o.QuantityOutput22);
                    WarehouseInventorySum.QuantityBegin22 = result.List.Sum(o => o.QuantityBegin22);
                    WarehouseInventorySum.QuantityEnd22 = result.List.Sum(o => o.QuantityEnd22);
                    WarehouseInventorySum.QuantityStock22 = result.List.Sum(o => o.QuantityStock22);

                    WarehouseInventorySum.Input23 = result.List[0].Input23;
                    WarehouseInventorySum.Output23 = result.List[0].Output23;
                    WarehouseInventorySum.Quantity23 = result.List.Sum(o => o.Quantity23);
                    WarehouseInventorySum.QuantityInput23 = result.List.Sum(o => o.QuantityInput23);
                    WarehouseInventorySum.QuantityOutput23 = result.List.Sum(o => o.QuantityOutput23);
                    WarehouseInventorySum.QuantityBegin23 = result.List.Sum(o => o.QuantityBegin23);
                    WarehouseInventorySum.QuantityEnd23 = result.List.Sum(o => o.QuantityEnd23);
                    WarehouseInventorySum.QuantityStock23 = result.List.Sum(o => o.QuantityStock23);

                    WarehouseInventorySum.Input24 = result.List[0].Input24;
                    WarehouseInventorySum.Output24 = result.List[0].Output24;
                    WarehouseInventorySum.Quantity24 = result.List.Sum(o => o.Quantity24);
                    WarehouseInventorySum.QuantityInput24 = result.List.Sum(o => o.QuantityInput24);
                    WarehouseInventorySum.QuantityOutput24 = result.List.Sum(o => o.QuantityOutput24);
                    WarehouseInventorySum.QuantityBegin24 = result.List.Sum(o => o.QuantityBegin24);
                    WarehouseInventorySum.QuantityEnd24 = result.List.Sum(o => o.QuantityEnd24);
                    WarehouseInventorySum.QuantityStock24 = result.List.Sum(o => o.QuantityStock24);

                    WarehouseInventorySum.Input25 = result.List[0].Input25;
                    WarehouseInventorySum.Output25 = result.List[0].Output25;
                    WarehouseInventorySum.Quantity25 = result.List.Sum(o => o.Quantity25);
                    WarehouseInventorySum.QuantityInput25 = result.List.Sum(o => o.QuantityInput25);
                    WarehouseInventorySum.QuantityOutput25 = result.List.Sum(o => o.QuantityOutput25);
                    WarehouseInventorySum.QuantityBegin25 = result.List.Sum(o => o.QuantityBegin25);
                    WarehouseInventorySum.QuantityEnd25 = result.List.Sum(o => o.QuantityEnd25);
                    WarehouseInventorySum.QuantityStock25 = result.List.Sum(o => o.QuantityStock25);

                    WarehouseInventorySum.Input26 = result.List[0].Input26;
                    WarehouseInventorySum.Output26 = result.List[0].Output26;
                    WarehouseInventorySum.Quantity26 = result.List.Sum(o => o.Quantity26);
                    WarehouseInventorySum.QuantityInput26 = result.List.Sum(o => o.QuantityInput26);
                    WarehouseInventorySum.QuantityOutput26 = result.List.Sum(o => o.QuantityOutput26);
                    WarehouseInventorySum.QuantityBegin26 = result.List.Sum(o => o.QuantityBegin26);
                    WarehouseInventorySum.QuantityEnd26 = result.List.Sum(o => o.QuantityEnd26);
                    WarehouseInventorySum.QuantityStock26 = result.List.Sum(o => o.QuantityStock26);

                    WarehouseInventorySum.Input27 = result.List[0].Input27;
                    WarehouseInventorySum.Output27 = result.List[0].Output27;
                    WarehouseInventorySum.Quantity27 = result.List.Sum(o => o.Quantity27);
                    WarehouseInventorySum.QuantityInput27 = result.List.Sum(o => o.QuantityInput27);
                    WarehouseInventorySum.QuantityOutput27 = result.List.Sum(o => o.QuantityOutput27);
                    WarehouseInventorySum.QuantityBegin27 = result.List.Sum(o => o.QuantityBegin27);
                    WarehouseInventorySum.QuantityEnd27 = result.List.Sum(o => o.QuantityEnd27);
                    WarehouseInventorySum.QuantityStock27 = result.List.Sum(o => o.QuantityStock27);

                    WarehouseInventorySum.Input28 = result.List[0].Input28;
                    WarehouseInventorySum.Output28 = result.List[0].Output28;
                    WarehouseInventorySum.Quantity28 = result.List.Sum(o => o.Quantity28);
                    WarehouseInventorySum.QuantityInput28 = result.List.Sum(o => o.QuantityInput28);
                    WarehouseInventorySum.QuantityOutput28 = result.List.Sum(o => o.QuantityOutput28);
                    WarehouseInventorySum.QuantityBegin28 = result.List.Sum(o => o.QuantityBegin28);
                    WarehouseInventorySum.QuantityEnd28 = result.List.Sum(o => o.QuantityEnd28);
                    WarehouseInventorySum.QuantityStock28 = result.List.Sum(o => o.QuantityStock28);

                    WarehouseInventorySum.Input29 = result.List[0].Input29;
                    WarehouseInventorySum.Output29 = result.List[0].Output29;
                    WarehouseInventorySum.Quantity29 = result.List.Sum(o => o.Quantity29);
                    WarehouseInventorySum.QuantityInput29 = result.List.Sum(o => o.QuantityInput29);
                    WarehouseInventorySum.QuantityOutput29 = result.List.Sum(o => o.QuantityOutput29);
                    WarehouseInventorySum.QuantityBegin29 = result.List.Sum(o => o.QuantityBegin29);
                    WarehouseInventorySum.QuantityEnd29 = result.List.Sum(o => o.QuantityEnd29);
                    WarehouseInventorySum.QuantityStock29 = result.List.Sum(o => o.QuantityStock29);

                    WarehouseInventorySum.Input30 = result.List[0].Input30;
                    WarehouseInventorySum.Output30 = result.List[0].Output30;
                    WarehouseInventorySum.Quantity30 = result.List.Sum(o => o.Quantity30);
                    WarehouseInventorySum.QuantityInput30 = result.List.Sum(o => o.QuantityInput30);
                    WarehouseInventorySum.QuantityOutput30 = result.List.Sum(o => o.QuantityOutput30);
                    WarehouseInventorySum.QuantityBegin30 = result.List.Sum(o => o.QuantityBegin30);
                    WarehouseInventorySum.QuantityEnd30 = result.List.Sum(o => o.QuantityEnd30);
                    WarehouseInventorySum.QuantityStock30 = result.List.Sum(o => o.QuantityStock30);

                    WarehouseInventorySum.Input31 = result.List[0].Input31;
                    WarehouseInventorySum.Output31 = result.List[0].Output31;
                    WarehouseInventorySum.Quantity31 = result.List.Sum(o => o.Quantity31);
                    WarehouseInventorySum.QuantityInput31 = result.List.Sum(o => o.QuantityInput31);
                    WarehouseInventorySum.QuantityOutput31 = result.List.Sum(o => o.QuantityOutput31);
                    WarehouseInventorySum.QuantityBegin31 = result.List.Sum(o => o.QuantityBegin31);
                    WarehouseInventorySum.QuantityEnd31 = result.List.Sum(o => o.QuantityEnd31);
                    WarehouseInventorySum.QuantityStock31 = result.List.Sum(o => o.QuantityStock31);
                    result.List.Add(WarehouseInventorySum);





                    var Anchor = 1;
                    var No = 0;
                    for (var i = 1; i <= DayTotalOfMonth; i++)
                    {
                        var OutputName = $"Output{i:D2}";
                        var proOutput = type.GetProperty(OutputName);
                        if (proOutput != null && proOutput.CanRead)
                        {
                            var Output = proOutput.GetValue(WarehouseInventorySum);
                            if (Output != null)
                            {
                                var Output00 = (string)Output;
                                Output00 = Output00.ToLower();
                                if (Output00 == "monday")
                                {
                                    No = No + 1;
                                    var WarehouseInventoryWeek = new WarehouseInventory();
                                    WarehouseInventoryWeek.SortOrder = 1;
                                    WarehouseInventoryWeek.Quantity00 = 0;
                                    WarehouseInventoryWeek.QuantityInput00 = 0;
                                    WarehouseInventoryWeek.QuantityOutput00 = 0;
                                    WarehouseInventoryWeek.QuantityBegin = 0;
                                    WarehouseInventoryWeek.QuantityEnd = 0;
                                    WarehouseInventoryWeek.QuantityStock = 0;
                                    WarehouseInventoryWeek.Code = "WEEK " + $"{No:D2}";
                                    WarehouseInventoryWeek.Name = "";


                                    var InputName = $"Input{Anchor:D2}";
                                    var proInput = type.GetProperty(InputName);
                                    if (proInput != null && proInput.CanRead)
                                    {
                                        var Input = proInput.GetValue(WarehouseInventorySum);
                                        if (Input != null)
                                        {
                                            var Input00 = (string)Input;
                                            WarehouseInventoryWeek.Name = WarehouseInventoryWeek.Name + Input00;
                                        }
                                    }

                                    var i00 = i - 1;
                                    InputName = $"Input{i00:D2}";
                                    proInput = type.GetProperty(InputName);
                                    if (proInput != null && proInput.CanRead)
                                    {
                                        var Input = proInput.GetValue(WarehouseInventorySum);
                                        if (Input != null)
                                        {
                                            var Input00 = (string)Input;
                                            WarehouseInventoryWeek.Name = WarehouseInventoryWeek.Name + " ~ " + Input00;
                                        }
                                    }

                                    for (var j = Anchor; j < i; j++)
                                    {
                                        var QuantityName = $"Quantity{j:D2}";
                                        var proQuantity = type.GetProperty(QuantityName);
                                        if (proQuantity != null && proQuantity.CanRead)
                                        {
                                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                            if (Quantity != null)
                                            {
                                                WarehouseInventoryWeek.Quantity00 = WarehouseInventoryWeek.Quantity00 + (decimal)Quantity;
                                            }
                                        }
                                        QuantityName = $"QuantityInput{j:D2}";
                                        proQuantity = type.GetProperty(QuantityName);
                                        if (proQuantity != null && proQuantity.CanRead)
                                        {
                                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                            if (Quantity != null)
                                            {
                                                WarehouseInventoryWeek.QuantityInput00 = WarehouseInventoryWeek.QuantityInput00 + (decimal)Quantity;
                                            }
                                        }
                                        QuantityName = $"QuantityOutput{j:D2}";
                                        proQuantity = type.GetProperty(QuantityName);
                                        if (proQuantity != null && proQuantity.CanRead)
                                        {
                                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                            if (Quantity != null)
                                            {
                                                WarehouseInventoryWeek.QuantityOutput00 = WarehouseInventoryWeek.QuantityOutput00 + (decimal)Quantity;
                                            }
                                        }
                                        QuantityName = $"QuantityBegin{j:D2}";
                                        proQuantity = type.GetProperty(QuantityName);
                                        if (proQuantity != null && proQuantity.CanRead)
                                        {
                                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                            if (Quantity != null)
                                            {
                                                WarehouseInventoryWeek.QuantityBegin = WarehouseInventoryWeek.QuantityBegin + (decimal)Quantity;
                                            }
                                        }
                                        QuantityName = $"QuantityEnd{j:D2}";
                                        proQuantity = type.GetProperty(QuantityName);
                                        if (proQuantity != null && proQuantity.CanRead)
                                        {
                                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                            if (Quantity != null)
                                            {
                                                WarehouseInventoryWeek.QuantityEnd = WarehouseInventoryWeek.QuantityEnd + (decimal)Quantity;
                                            }
                                        }
                                        QuantityName = $"QuantityStock{j:D2}";
                                        proQuantity = type.GetProperty(QuantityName);
                                        if (proQuantity != null && proQuantity.CanRead)
                                        {
                                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                            if (Quantity != null)
                                            {
                                                WarehouseInventoryWeek.QuantityStock = WarehouseInventoryWeek.QuantityStock + (decimal)Quantity;
                                            }
                                        }
                                    }
                                    result.List01.Add(WarehouseInventoryWeek);
                                    Anchor = i;
                                }
                            }
                        }
                    }
                    if (Anchor < DayTotalOfMonth)
                    {
                        No = No + 1;
                        var WarehouseInventoryWeek = new WarehouseInventory();
                        WarehouseInventoryWeek.SortOrder = 1;
                        WarehouseInventoryWeek.Quantity00 = 0;
                        WarehouseInventoryWeek.QuantityInput00 = 0;
                        WarehouseInventoryWeek.QuantityOutput00 = 0;
                        WarehouseInventoryWeek.QuantityBegin = 0;
                        WarehouseInventoryWeek.QuantityEnd = 0;
                        WarehouseInventoryWeek.QuantityStock = 0;
                        WarehouseInventoryWeek.Code = "WEEK " + $"{No:D2}";
                        WarehouseInventoryWeek.Name = "";
                        var InputName = $"Input{Anchor:D2}";
                        var proInput = type.GetProperty(InputName);
                        if (proInput != null && proInput.CanRead)
                        {
                            var Input = proInput.GetValue(WarehouseInventorySum);
                            if (Input != null)
                            {
                                var Input00 = (string)Input;
                                WarehouseInventoryWeek.Name = WarehouseInventoryWeek.Name + Input00;
                            }
                        }

                        InputName = $"Input{DayTotalOfMonth:D2}";
                        proInput = type.GetProperty(InputName);
                        if (proInput != null && proInput.CanRead)
                        {
                            var Input = proInput.GetValue(WarehouseInventorySum);
                            if (Input != null)
                            {
                                var Input00 = (string)Input;
                                WarehouseInventoryWeek.Name = WarehouseInventoryWeek.Name + " ~ " + Input00;
                            }
                        }
                        for (var j = Anchor; j < DayTotalOfMonth; j++)
                        {
                            var QuantityName = $"Quantity{j:D2}";
                            var proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanRead)
                            {
                                var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                if (Quantity != null)
                                {
                                    WarehouseInventoryWeek.Quantity00 = WarehouseInventoryWeek.Quantity00 + (decimal)Quantity;
                                }
                            }
                            QuantityName = $"QuantityInput{j:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanRead)
                            {
                                var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                if (Quantity != null)
                                {
                                    WarehouseInventoryWeek.QuantityInput00 = WarehouseInventoryWeek.QuantityInput00 + (decimal)Quantity;
                                }
                            }
                            QuantityName = $"QuantityOutput{j:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanRead)
                            {
                                var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                if (Quantity != null)
                                {
                                    WarehouseInventoryWeek.QuantityOutput00 = WarehouseInventoryWeek.QuantityOutput00 + (decimal)Quantity;
                                }
                            }
                            QuantityName = $"QuantityBegin{j:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanRead)
                            {
                                var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                if (Quantity != null)
                                {
                                    WarehouseInventoryWeek.QuantityBegin = WarehouseInventoryWeek.QuantityBegin + (decimal)Quantity;
                                }
                            }
                            QuantityName = $"QuantityEnd{j:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanRead)
                            {
                                var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                if (Quantity != null)
                                {
                                    WarehouseInventoryWeek.QuantityEnd = WarehouseInventoryWeek.QuantityEnd + (decimal)Quantity;
                                }
                            }
                            QuantityName = $"QuantityStock{j:D2}";
                            proQuantity = type.GetProperty(QuantityName);
                            if (proQuantity != null && proQuantity.CanRead)
                            {
                                var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                                if (Quantity != null)
                                {
                                    WarehouseInventoryWeek.QuantityStock = WarehouseInventoryWeek.QuantityStock + (decimal)Quantity;
                                }
                            }
                        }
                        result.List01.Add(WarehouseInventoryWeek);
                    }

                    result.BaseModel = WarehouseInventorySum;
                    result.List02 = new List<WarehouseInventory>();
                    for (var i = 1; i <= DayTotalOfMonth; i++)
                    {
                        var WarehouseInventoryChart = new WarehouseInventory();
                        var QuantityName = $"QuantityBegin{i:D2}";
                        var proQuantity = type.GetProperty(QuantityName);
                        if (proQuantity != null && proQuantity.CanRead)
                        {
                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                            if (Quantity != null)
                            {                               
                                WarehouseInventoryChart.QuantityBegin = (decimal)Quantity;
                            }
                        }

                        QuantityName = $"QuantityEnd{i:D2}";
                        proQuantity = type.GetProperty(QuantityName);
                        if (proQuantity != null && proQuantity.CanRead)
                        {
                            var Quantity = proQuantity.GetValue(WarehouseInventorySum);
                            if (Quantity != null)
                            {
                                //WarehouseInventoryChart.QuantityEnd = (decimal)Quantity;
                                var random = new Random();
                                WarehouseInventoryChart.QuantityEnd = random.Next(0, 100);
                            }
                        }

                        var InputName = $"Input{i:D2}";
                        var proInput = type.GetProperty(InputName);
                        if (proInput != null && proInput.CanRead)
                        {
                            var Input = proInput.GetValue(WarehouseInventorySum);
                            if (Input != null)
                            {
                                var Input00 = (string)Input;
                                WarehouseInventoryChart.Name = Input00;
                            }
                        }

                                          
                        result.List02.Add(WarehouseInventoryChart);
                    }
                }
                result.List = result.List.OrderBy(o => o.SortOrder).OrderByDescending(o => o.Quantity00).ToList();
            }
            return result;
        }
    }
}

