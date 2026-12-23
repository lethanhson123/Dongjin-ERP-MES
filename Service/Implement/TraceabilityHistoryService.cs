namespace Service.Implement
{
    public class TraceabilityHistoryService : BaseService<TraceabilityHistory, ITraceabilityHistoryRepository>
    , ITraceabilityHistoryService
    {

        private readonly ITraceabilityHistoryRepository _TraceabilityHistoryRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IWarehouseOutputDetailBarcodeRepository _WarehouseOutputDetailBarcodeRepository;
        private readonly IWarehouseOutputRepository _WarehouseOutputRepository;
        private readonly IProductionOrderOutputScheduleRepository _ProductionOrderOutputScheduleRepository;
        private readonly ItorderlistRepository _torderlistRepository;
        private readonly Itorder_lead_bomRepository _torder_lead_bomRepository;
        private readonly ItspartRepository _tspartRepository;
        private readonly IScrapCuttingRepository _ScrapCuttingRepository;

        public TraceabilityHistoryService(ITraceabilityHistoryRepository TraceabilityHistoryRepository
            , IMaterialRepository MaterialRepository
            , IWarehouseOutputDetailBarcodeRepository WarehouseOutputDetailBarcodeRepository
            , IWarehouseOutputRepository WarehouseOutputRepository
            , IProductionOrderOutputScheduleRepository productionOrderOutputScheduleRepository
            , ItorderlistRepository torderlistRepository
            , Itorder_lead_bomRepository torder_lead_bomRepository
            , ItspartRepository tspartRepository
            , IScrapCuttingRepository scrapCuttingRepository







            ) : base(TraceabilityHistoryRepository)
        {
            _TraceabilityHistoryRepository = TraceabilityHistoryRepository;
            _MaterialRepository = MaterialRepository;
            _WarehouseOutputDetailBarcodeRepository = WarehouseOutputDetailBarcodeRepository;
            _WarehouseOutputRepository = WarehouseOutputRepository;
            _ProductionOrderOutputScheduleRepository = productionOrderOutputScheduleRepository;
            _torderlistRepository = torderlistRepository;
            _torder_lead_bomRepository = torder_lead_bomRepository;
            _tspartRepository = tspartRepository;
            _ScrapCuttingRepository = scrapCuttingRepository;
        }
        public override void Initialization(TraceabilityHistory model)
        {
            BaseInitialization(model);
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            if (model.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(model.Barcode))
                {
                    if (model.Barcode.Contains("$$"))
                    {
                        model.MaterialCode = model.Barcode.Split('$')[0];
                        var Material = _MaterialRepository.GetByDescription(model.MaterialCode, model.CompanyID);
                        model.MaterialID = Material.ID;
                        model.MaterialCode = Material.Code;

                        model.CategoryDepartmentID = 23;
                        switch (model.CompanyID)
                        {
                            case 17:
                                model.CategoryDepartmentID = 188;
                                break;
                        }
                        var WarehouseOutputDetailBarcode = _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && o.Active == true && o.CategoryDepartmentID == model.CategoryDepartmentID && o.Barcode == model.Barcode && o.DateScan != null && o.DateScan.Value.Date == model.Date.Value.Date).OrderByDescending(o => o.DateScan).FirstOrDefault();
                        if (WarehouseOutputDetailBarcode == null)
                        {
                            WarehouseOutputDetailBarcode = _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && o.Active == true && o.CategoryDepartmentID == model.CategoryDepartmentID && o.Barcode == model.Barcode).OrderByDescending(o => o.DateScan).FirstOrDefault();
                        }
                        if (WarehouseOutputDetailBarcode != null && WarehouseOutputDetailBarcode.ID > 0)
                        {
                            model.Quantity = WarehouseOutputDetailBarcode.Quantity;
                            model.WarehouseOutputDetailBarcodeID = WarehouseOutputDetailBarcode.ID;
                            model.WarehouseOutputID = WarehouseOutputDetailBarcode.ParentID;
                            if (model.WarehouseOutputID > 0)
                            {
                                var WarehouseOutput = _WarehouseOutputRepository.GetByID(model.WarehouseOutputID.Value);
                                if (WarehouseOutput != null && WarehouseOutput.ID > 0)
                                {
                                    if (WarehouseOutput.ProductionOrderOutputScheduleID > 0)
                                    {
                                        var ProductionOrderOutputSchedule = _ProductionOrderOutputScheduleRepository.GetByID(WarehouseOutput.ProductionOrderOutputScheduleID.Value);
                                        if (ProductionOrderOutputSchedule != null && ProductionOrderOutputSchedule.ID > 0)
                                        {
                                            model.POID = ProductionOrderOutputSchedule.ParentID;
                                            model.POCode = ProductionOrderOutputSchedule.ParentName;
                                            model.BOMID = ProductionOrderOutputSchedule.BOMID;
                                            model.BOMECN = ProductionOrderOutputSchedule.BOMECN;
                                            model.BOMCode = ProductionOrderOutputSchedule.MaterialCode;
                                            model.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
                                            model.WorkOrder = ProductionOrderOutputSchedule.Code;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                model.MaterialCode = model.MaterialCode ?? GlobalHelper.InitializationString;
                if (model.ParentID > 0)
                {
                    var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(model.CompanyID.Value);
                    var torderlist = new torderlist();
                    var torder_lead_bom = new torder_lead_bom();
                    var tspart = new tspart();
                    switch (model.CompanyID)
                    {
                        case 16:
                            {
                                int? orderId = model.ParentID.Value <= int.MaxValue
                                    ? (int?)model.ParentID.Value
                                    : null;
                                // Trước đây so sánh int? với long? trực tiếp, có thể khiến truy vấn cast cột ORDER_IDX.
                                // torderlist = _torderlistRepository.GetByCondition(o => o.ORDER_IDX == model.ParentID).FirstOrDefault();
                                torderlist = _torderlistRepository.GetByCondition(order => order.ORDER_IDX == orderId).FirstOrDefault();
                                break;
                            }
                        case 17:
                            var Listtorderlist = new List<torderlist>();
                            string sql = @"select * from torderlist where ORDER_IDX=" + model.ParentID;
                            DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                            for (int i = 0; i < ds.Tables.Count; i++)
                            {
                                DataTable dt = ds.Tables[i];
                                Listtorderlist.AddRange(SQLHelper.ToList<torderlist>(dt));
                            }
                            if (Listtorderlist.Count > 0)
                            {
                                torderlist = Listtorderlist[0];
                            }
                            break;
                    }
                    if (torderlist != null && torderlist.ORDER_IDX > 0)
                    {
                        model.Name = torderlist.LEAD_NO;
                        model.Display = torderlist.MC2 ?? torderlist.MC;
                        torderlist.POID = model.POID;
                        torderlist.POCode = model.POCode;
                        torderlist.BOMID = model.BOMID;
                        torderlist.BOMCode = model.BOMCode;
                        torderlist.BOMECN = model.BOMECN;
                        torderlist.ProductionOrderOutputScheduleID = model.ProductionOrderOutputScheduleID;
                        torderlist.WorkOrder = model.WorkOrder;

                        if (!string.IsNullOrEmpty(torderlist.LEAD_NO))
                        {
                            switch (model.CompanyID)
                            {
                                case 16:
                                    torder_lead_bom = _torder_lead_bomRepository.GetByCondition(o => o.LEAD_PN == torderlist.LEAD_NO).FirstOrDefault();
                                    break;
                                case 17:
                                    var Listtorder_lead_bom = new List<torder_lead_bom>();
                                    string sql = @"select * from torder_lead_bom where LEAD_PN=" + torderlist.LEAD_NO;
                                    DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                                    for (int i = 0; i < ds.Tables.Count; i++)
                                    {
                                        DataTable dt = ds.Tables[i];
                                        Listtorder_lead_bom.AddRange(SQLHelper.ToList<torder_lead_bom>(dt));
                                    }
                                    if (Listtorder_lead_bom.Count > 0)
                                    {
                                        torder_lead_bom = Listtorder_lead_bom[0];
                                    }
                                    break;
                            }
                            if (torder_lead_bom != null && torder_lead_bom.LEAD_INDEX > 0 && torder_lead_bom.W_PN_IDX > 0)
                            {
                                switch (model.CompanyID)
                                {
                                    case 16:
                                        tspart = _tspartRepository.GetByCondition(o => o.PART_IDX == torder_lead_bom.W_PN_IDX).FirstOrDefault();
                                        break;
                                    case 17:
                                        var Listtspart = new List<tspart>();
                                        string sql = @"select * from tspart where PART_IDX=" + torder_lead_bom.W_PN_IDX;
                                        DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                                        for (int i = 0; i < ds.Tables.Count; i++)
                                        {
                                            DataTable dt = ds.Tables[i];
                                            Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                                        }
                                        if (Listtspart.Count > 0)
                                        {
                                            tspart = Listtspart[0];
                                        }
                                        break;
                                }
                                if (tspart != null && tspart.PART_IDX > 0)
                                {
                                    tspart.PART_NO = tspart.PART_NO ?? GlobalHelper.InitializationString;
                                    if (model.MaterialCode.ToUpper().Contains(tspart.PART_NO.ToUpper()) || tspart.PART_NO.ToUpper().Contains(model.MaterialCode.ToUpper()))
                                    {
                                        model.Quantity01 = (decimal)torder_lead_bom.W_Length;
                                        model.Quantity05 = 1000;
                                    }
                                }
                            }
                        }
                    }
                    switch (model.CompanyID)
                    {
                        case 16:
                            _torderlistRepository.UpdateAsync(torderlist);
                            break;
                        case 17:

                            break;
                    }
                }
            }

            model.Quantity = model.Quantity ?? 0;
            model.Quantity01 = model.Quantity01 ?? 1;
            model.Quantity05 = model.Quantity05 ?? 1;
            model.Quantity02 = model.Quantity02 ?? 0;
            model.QuantityActual = model.QuantityActual ?? 0;
            model.Quantity03 = model.Quantity03 ?? 0;
            model.Quantity04 = model.Quantity01 * model.Quantity02;
            model.QuantityActual = model.Quantity04 / model.Quantity05;
            model.Quantity03 = model.Quantity03 / model.Quantity05;
            model.QuantityGAP = model.Quantity - model.QuantityActual - model.Quantity03;
        }
        public override async Task<BaseResult<TraceabilityHistory>> SaveAsync(BaseParameter<TraceabilityHistory> BaseParameter)
        {
            var result = new BaseResult<TraceabilityHistory>();
            // Initialization được gọi trong AddAsync hoặc UpdateAsync bên dưới.
            // Initialization(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.Barcode == BaseParameter.BaseModel.Barcode).FirstOrDefaultAsync();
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
            return result;
        }
        public virtual async Task<BaseResult<TraceabilityHistory>> SyncAsync(BaseParameter<TraceabilityHistory> BaseParameter)
        {
            var result = new BaseResult<TraceabilityHistory>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.CompanyID > 0)
                    {
                        if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Barcode))
                        {
                            var CategoryDepartmentID = 23;
                            switch (BaseParameter.BaseModel.CompanyID)
                            {
                                case 17:
                                    CategoryDepartmentID = 188;
                                    break;
                            }
                            BaseParameter.BaseModel.Barcode = BaseParameter.BaseModel.Barcode.Trim();
                            var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == CategoryDepartmentID && o.Barcode == BaseParameter.BaseModel.Barcode).ToListAsync();
                            if (ListWarehouseOutputDetailBarcode.Count > 0)
                            {
                                var ListWarehouseOutputDetailBarcodeParentID = ListWarehouseOutputDetailBarcode.Select(o => o.ParentID).Distinct().ToList();
                                var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.ProductionOrderOutputScheduleID > 0 && ListWarehouseOutputDetailBarcodeParentID.Contains(o.ParentID ?? 0)).ToListAsync();
                                if (ListWarehouseOutput.Count > 0)
                                {
                                    var ListProductionOrderOutputScheduleID = ListWarehouseOutput.Select(o => o.ProductionOrderOutputScheduleID).Distinct().ToList();
                                    var TraceabilityHistoryAdd = new List<TraceabilityHistory>();
                                    foreach (var ProductionOrderOutputScheduleID in ListProductionOrderOutputScheduleID)
                                    {
                                        BaseParameter.BaseModel.ID = 0;
                                        BaseParameter.BaseModel.ParentID = ProductionOrderOutputScheduleID;
                                        TraceabilityHistoryAdd.Add(BaseParameter.BaseModel);
                                    }
                                    await _TraceabilityHistoryRepository.AddRangeAsync(TraceabilityHistoryAdd);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<TraceabilityHistory>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<TraceabilityHistory> BaseParameter)
        {
            var result = new BaseResult<TraceabilityHistory>();
            result.List = new List<TraceabilityHistory>();
            if (BaseParameter.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.ParentID > 0 && o.ParentID.ToString() == BaseParameter.SearchString).ToListAsync();
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && !string.IsNullOrEmpty(o.Barcode) && o.Barcode.Contains(BaseParameter.SearchString)).ToListAsync();
                    }
                }
                else
                {
                    if (BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<TraceabilityHistory>> GetStockByCompanyID_MaterialIDToListAsync(BaseParameter<TraceabilityHistory> BaseParameter)
        {
            var result = new BaseResult<TraceabilityHistory>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.MaterialID > 0)
            {
                result.List = await _TraceabilityHistoryRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Code == "Material" && o.Note == null && !string.IsNullOrEmpty(o.Barcode) && o.Barcode.Contains("$$") && o.MaterialID == BaseParameter.MaterialID && o.Quantity > 0 && o.QuantityGAP != 0).ToListAsync();
                var ListBarcode = result.List.Select(o => o.Barcode).Distinct().ToList();
                result.ListFilter = new List<TraceabilityHistory>();
                foreach (var Barcode in ListBarcode)
                {
                    var TraceabilityHistory = new TraceabilityHistory();
                    TraceabilityHistory.Barcode = Barcode;
                    TraceabilityHistory.CompanyID = BaseParameter.CompanyID;
                    var ListTraceabilityHistory = result.List.Where(o => o.Barcode == TraceabilityHistory.Barcode).ToList();
                    if (ListTraceabilityHistory.Count > 0)
                    {
                        TraceabilityHistory.Quantity = ListTraceabilityHistory[0].Quantity;
                        TraceabilityHistory.QuantityActual = ListTraceabilityHistory.Sum(o => o.QuantityActual);
                        TraceabilityHistory.Quantity03 = ListTraceabilityHistory.Sum(o => o.Quantity03);
                        TraceabilityHistory.QuantityGAP = TraceabilityHistory.Quantity - TraceabilityHistory.QuantityActual - TraceabilityHistory.Quantity03;
                        result.ListFilter.Add(TraceabilityHistory);
                    }
                }
            }
            return result;
        }

        public virtual async Task<BaseResult<TraceabilityHistory>> CreateAutoAsync(BaseParameter<TraceabilityHistory> BaseParameter)
        {
            var result = new BaseResult<TraceabilityHistory>();
            BaseParameter.CompanyID = 17;
            BaseParameter.Date = new DateTime(2026, 11, 5);
            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Code == "Material" && o.Note == null).OrderBy(o => o.ParentID).ToListAsync();
            //result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Code == "Material" && o.Note == null && o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).OrderBy(o => o.ParentID).ToListAsync();
            var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Year == BaseParameter.Date.Value.Year).ToListAsync();
            var ListWarehouseOutputID = ListWarehouseOutput.Select(o => o.ID).Distinct().ToList();
            var ListProductionOrderOutputScheduleID = ListWarehouseOutput.Select(o => o.ProductionOrderOutputScheduleID).Distinct().ToList();
            var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Active == true && ListWarehouseOutputID.Contains(o.ParentID ?? 0)).ToListAsync();
            var ListProductionOrderOutputSchedule = await _ProductionOrderOutputScheduleRepository.GetByCondition(o => ListProductionOrderOutputScheduleID.Contains(o.ID)).ToListAsync();
            var ListORDER_IDX = result.List.Select(o => o.ParentID).Distinct().ToList();
            var Listtorderlist = await _torderlistRepository.GetByCondition(o => ListORDER_IDX.Contains(o.ORDER_IDX)).ToListAsync();
            var ListLEAD_NO = Listtorderlist.Select(o => o.LEAD_NO).Distinct().ToList();
            var Listtorder_lead_bom = await _torder_lead_bomRepository.GetByCondition(o => ListLEAD_NO.Contains(o.LEAD_PN)).ToListAsync();
            var Listtspart = await _tspartRepository.GetAllToListAsync();
            var ListScrapCutting = await _ScrapCuttingRepository.GetByCondition(o => ListORDER_IDX.Contains(o.ORDER_IDX)).ToListAsync();
            var ListtorderlistUpdate = new List<torderlist>();
            for (var i = 0; i < result.List.Count; i++)
            {
                try
                {
                    result.List[i] = Initialization20261105(result.List[i], ListWarehouseOutputDetailBarcode, ListWarehouseOutput, ListProductionOrderOutputSchedule, Listtorderlist, Listtorder_lead_bom, Listtspart, ListtorderlistUpdate, ListScrapCutting);
                }
                catch (Exception ex)
                {
                    var mes = ex.Message;
                }
            }
            await _TraceabilityHistoryRepository.UpdateRangeAsync(result.List);
            await _torderlistRepository.UpdateRangeAsync(ListtorderlistUpdate);

            return result;
        }
        public virtual TraceabilityHistory Initialization20261105(TraceabilityHistory model, List<WarehouseOutputDetailBarcode> ListWarehouseOutputDetailBarcode, List<WarehouseOutput> ListWarehouseOutput, List<ProductionOrderOutputSchedule> ListProductionOrderOutputSchedule, List<torderlist> Listtorderlist, List<torder_lead_bom> Listtorder_lead_bom, List<tspart> Listtspart, List<torderlist> ListtorderlistUpdate, List<ScrapCutting> ListScrapCutting)
        {
            BaseInitialization(model);
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            if (model.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(model.Barcode))
                {
                    if (model.Barcode.Contains("$$"))
                    {
                        model.MaterialCode = model.Barcode.Split('$')[0];
                        var Material = _MaterialRepository.GetByDescription(model.MaterialCode, model.CompanyID);
                        model.MaterialID = Material.ID;
                        model.MaterialCode = Material.Code;

                        model.CategoryDepartmentID = 23;
                        switch (model.CompanyID)
                        {
                            case 17:
                                model.CategoryDepartmentID = 188;
                                break;
                        }
                        var WarehouseOutputDetailBarcode = ListWarehouseOutputDetailBarcode.Where(o => o.ParentID > 0 && o.Active == true && o.CategoryDepartmentID == model.CategoryDepartmentID && o.Barcode == model.Barcode && o.DateScan != null && o.DateScan.Value.Date == model.Date.Value.Date).OrderByDescending(o => o.DateScan).FirstOrDefault();
                        if (WarehouseOutputDetailBarcode == null)
                        {
                            WarehouseOutputDetailBarcode = ListWarehouseOutputDetailBarcode.Where(o => o.ParentID > 0 && o.Active == true && o.CategoryDepartmentID == model.CategoryDepartmentID && o.Barcode == model.Barcode).OrderByDescending(o => o.DateScan).FirstOrDefault();
                        }
                        if (WarehouseOutputDetailBarcode != null && WarehouseOutputDetailBarcode.ID > 0)
                        {
                            model.Quantity = WarehouseOutputDetailBarcode.Quantity;
                            model.WarehouseOutputDetailBarcodeID = WarehouseOutputDetailBarcode.ID;
                            model.WarehouseOutputID = WarehouseOutputDetailBarcode.ParentID;
                            if (model.WarehouseOutputID > 0)
                            {
                                var WarehouseOutput = ListWarehouseOutput.Where(o => o.ID == model.WarehouseOutputID).FirstOrDefault();
                                if (WarehouseOutput != null && WarehouseOutput.ID > 0)
                                {
                                    if (WarehouseOutput.ProductionOrderOutputScheduleID > 0)
                                    {
                                        var ProductionOrderOutputSchedule = ListProductionOrderOutputSchedule.Where(o => o.ID == WarehouseOutput.ProductionOrderOutputScheduleID).FirstOrDefault();
                                        if (ProductionOrderOutputSchedule != null && ProductionOrderOutputSchedule.ID > 0)
                                        {
                                            model.POID = ProductionOrderOutputSchedule.ParentID;
                                            model.POCode = ProductionOrderOutputSchedule.ParentName;
                                            model.BOMID = ProductionOrderOutputSchedule.BOMID;
                                            model.BOMECN = ProductionOrderOutputSchedule.BOMECN;
                                            model.BOMCode = ProductionOrderOutputSchedule.MaterialCode;
                                            model.ProductionOrderOutputScheduleID = ProductionOrderOutputSchedule.ID;
                                            model.WorkOrder = ProductionOrderOutputSchedule.Code;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                model.MaterialCode = model.MaterialCode ?? GlobalHelper.InitializationString;
                if (model.ParentID > 0)
                {
                    var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(model.CompanyID.Value);
                    var torderlist = new torderlist();
                    var torder_lead_bom = new torder_lead_bom();
                    var tspart = new tspart();
                    torderlist = Listtorderlist.Where(o => o.ORDER_IDX == model.ParentID).FirstOrDefault();
                    if (torderlist != null && torderlist.ORDER_IDX > 0)
                    {
                        torderlist.PERFORMN = torderlist.PERFORMN ?? 0;
                        model.Quantity02 = (decimal)torderlist.PERFORMN;
                        model.Name = torderlist.LEAD_NO;
                        model.Display = torderlist.MC2 ?? torderlist.MC;
                        torderlist.POID = model.POID;
                        torderlist.POCode = model.POCode;
                        torderlist.BOMID = model.BOMID;
                        torderlist.BOMCode = model.BOMCode;
                        torderlist.BOMECN = model.BOMECN;
                        torderlist.ProductionOrderOutputScheduleID = model.ProductionOrderOutputScheduleID;
                        torderlist.WorkOrder = model.WorkOrder;

                        if (!string.IsNullOrEmpty(torderlist.LEAD_NO))
                        {
                            torder_lead_bom = Listtorder_lead_bom.Where(o => o.LEAD_PN == torderlist.LEAD_NO).FirstOrDefault();
                            if (torder_lead_bom != null && torder_lead_bom.LEAD_INDEX > 0 && torder_lead_bom.W_PN_IDX > 0)
                            {
                                tspart = Listtspart.Where(o => o.PART_IDX == torder_lead_bom.W_PN_IDX).FirstOrDefault();
                                if (tspart != null && tspart.PART_IDX > 0)
                                {
                                    tspart.PART_NO = tspart.PART_NO ?? GlobalHelper.InitializationString;
                                    if (model.MaterialCode.ToUpper().Contains(tspart.PART_NO.ToUpper()) || tspart.PART_NO.ToUpper().Contains(model.MaterialCode.ToUpper()))
                                    {
                                        torder_lead_bom.W_Length = torder_lead_bom.W_Length ?? 0;
                                        model.Quantity01 = (decimal)torder_lead_bom.W_Length;
                                        model.Quantity05 = 1000;
                                    }
                                }
                            }
                        }
                        var torderlistCheck = ListtorderlistUpdate.Where(o => o.ORDER_IDX == model.ParentID).FirstOrDefault();
                        if (torderlistCheck == null)
                        {
                            ListtorderlistUpdate.Add(torderlist);
                        }
                    }

                    var ListScrapCutting001 = ListScrapCutting.Where(o => o.ORDER_IDX == model.ParentID).ToList();
                    if (!string.IsNullOrEmpty(model.MaterialCode) && ListScrapCutting001.Count > 0)
                    {
                        bool IsCheck = false;
                        var ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Term1) && o.Term1 == model.MaterialCode).ToList();
                        if (ListScrapCuttingSub.Count == 0)
                        {
                            ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Term1) && o.Term1.Contains(model.MaterialCode)).ToList();
                        }
                        if (ListScrapCuttingSub.Count == 0)
                        {
                            ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Term1) && model.MaterialCode.Contains(o.Term1)).ToList();
                        }
                        if (ListScrapCuttingSub.Count > 0)
                        {
                            model.Quantity03 = ListScrapCuttingSub.Count;
                            IsCheck = true;
                        }

                        if (IsCheck == false)
                        {
                            ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Term2) && o.Term2 == model.MaterialCode).ToList();
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Term2) && o.Term2.Contains(model.MaterialCode)).ToList();
                            }
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Term2) && model.MaterialCode.Contains(o.Term2)).ToList();
                            }
                            if (ListScrapCuttingSub.Count > 0)
                            {
                                model.Quantity03 = ListScrapCuttingSub.Count;
                                IsCheck = true;
                            }
                        }

                        if (IsCheck == false)
                        {
                            ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Seal1) && o.Seal1 == model.MaterialCode).ToList();
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Seal1) && o.Seal1.Contains(model.MaterialCode)).ToList();
                            }
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Seal1) && model.MaterialCode.Contains(o.Seal1)).ToList();
                            }
                            if (ListScrapCuttingSub.Count > 0)
                            {
                                model.Quantity03 = ListScrapCuttingSub.Count;
                                IsCheck = true;
                            }
                        }

                        if (IsCheck == false)
                        {
                            ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Seal2) && o.Seal2 == model.MaterialCode).ToList();
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Seal2) && o.Seal2.Contains(model.MaterialCode)).ToList();
                            }
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.Seal2) && model.MaterialCode.Contains(o.Seal2)).ToList();
                            }
                            if (ListScrapCuttingSub.Count > 0)
                            {
                                model.Quantity03 = ListScrapCuttingSub.Count;
                                IsCheck = true;
                            }
                        }

                        if (IsCheck == false)
                        {
                            ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.WireCode) && o.WireCode == model.MaterialCode).ToList();
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.WireCode) && o.WireCode.Contains(model.MaterialCode)).ToList();
                            }
                            if (ListScrapCuttingSub.Count == 0)
                            {
                                ListScrapCuttingSub = ListScrapCutting001.Where(o => !string.IsNullOrEmpty(o.WireCode) && model.MaterialCode.Contains(o.WireCode)).ToList();
                            }
                            if (ListScrapCuttingSub.Count > 0)
                            {
                                model.Quantity03 = ListScrapCuttingSub.Sum(o => o.WireLenght);
                                IsCheck = true;
                            }
                        }
                    }
                }
            }

            model.Quantity = model.Quantity ?? 0;
            model.Quantity01 = model.Quantity01 ?? 1;
            model.Quantity05 = model.Quantity05 ?? 1;
            model.Quantity02 = model.Quantity02 ?? 0;
            model.QuantityActual = model.QuantityActual ?? 0;
            model.Quantity03 = model.Quantity03 ?? 0;
            model.Quantity04 = model.Quantity01 * model.Quantity02;
            model.QuantityActual = model.Quantity04 / model.Quantity05;
            model.Quantity03 = model.Quantity03 / model.Quantity05;
            model.QuantityGAP = model.Quantity - model.QuantityActual - model.Quantity03;

            return model;
        }
        public virtual async Task<BaseResult<TraceabilityHistory>> SaveWorkOrderFromERPAsync(BaseParameter<TraceabilityHistory> BaseParameter)
        {
            var result = new BaseResult<TraceabilityHistory>();
            try
            {
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        if (BaseParameter.ParentID > 0)
                        {
                            var WarehouseOutput = await _WarehouseOutputRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                            if (WarehouseOutput.ID > 0)
                            {
                                if (WarehouseOutput.ProductionOrderOutputScheduleID > 0)
                                {
                                    var TraceabilityHistory = new TraceabilityHistory();
                                    TraceabilityHistory.Note = "WorkOrder";
                                    TraceabilityHistory.Code = BaseParameter.Code;
                                    TraceabilityHistory.CompanyID = BaseParameter.CompanyID;
                                    TraceabilityHistory.Barcode = BaseParameter.Barcode;
                                    TraceabilityHistory.UpdateUserID = BaseParameter.MembershipID;
                                    TraceabilityHistory.UpdateUserCode = BaseParameter.UserName;
                                    TraceabilityHistory.UpdateDate = GlobalHelper.InitializationDateTime;
                                    TraceabilityHistory.ParentID = WarehouseOutput.ProductionOrderOutputScheduleID;
                                    var BaseParameterWarehouseRequestDetail = new BaseParameter<TraceabilityHistory>();
                                    BaseParameterWarehouseRequestDetail.BaseModel = TraceabilityHistory;
                                    await SaveAsync(BaseParameterWarehouseRequestDetail);
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
    }
}

