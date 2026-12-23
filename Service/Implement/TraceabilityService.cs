namespace Service.Implement
{
    public class TraceabilityService : BaseService<Traceability, ITraceabilityRepository>
    , ITraceabilityService
    {

        private readonly ITraceabilityRepository _TraceabilityRepository;
        private readonly ITraceabilityDetailService _TraceabilityDetailService;
        private readonly ITraceabilityHistoryRepository _TraceabilityHistoryRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IWarehouseInputDetailBarcodeMaterialRepository _WarehouseInputDetailBarcodeMaterialRepository;
        private readonly IWarehouseOutputRepository _WarehouseOutputRepository;
        private readonly IWarehouseOutputDetailBarcodeRepository _WarehouseOutputDetailBarcodeRepository;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly IProductionOrderRepository _ProductionOrderRepository;
        private readonly IProductionOrderDetailRepository _ProductionOrderDetailRepository;
        private readonly IProductionOrderProductionPlanRepository _ProductionOrderProductionPlanRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IMaterialConvertRepository _MaterialConvertRepository;
        public TraceabilityService(ITraceabilityRepository TraceabilityRepository
            , ITraceabilityDetailService TraceabilityDetailService
            , ITraceabilityHistoryRepository TraceabilityHistoryRepository
            , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository
            , IWarehouseInputDetailBarcodeMaterialRepository WarehouseInputDetailBarcodeMaterialRepository
            , IWarehouseOutputRepository WarehouseOutputRepository
            , IWarehouseOutputDetailBarcodeRepository WarehouseOutputDetailBarcodeRepository
            , IBOMRepository BOMRepository
            , IBOMDetailRepository BOMDetailRepository
            , IProductionOrderRepository ProductionOrderRepository
            , IProductionOrderDetailRepository ProductionOrderDetailRepository
            , IProductionOrderProductionPlanRepository ProductionOrderProductionPlanRepository
            , IMaterialRepository MaterialRepository
            , IMaterialConvertRepository MaterialConvertRepository
            ) : base(TraceabilityRepository)
        {
            _TraceabilityRepository = TraceabilityRepository;
            _TraceabilityDetailService = TraceabilityDetailService;
            _TraceabilityHistoryRepository = TraceabilityHistoryRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
            _WarehouseInputDetailBarcodeMaterialRepository = WarehouseInputDetailBarcodeMaterialRepository;
            _WarehouseOutputRepository = WarehouseOutputRepository;
            _WarehouseOutputDetailBarcodeRepository = WarehouseOutputDetailBarcodeRepository;
            _BOMRepository = BOMRepository;
            _BOMDetailRepository = BOMDetailRepository;
            _ProductionOrderRepository = ProductionOrderRepository;
            _ProductionOrderDetailRepository = ProductionOrderDetailRepository;
            _ProductionOrderProductionPlanRepository = ProductionOrderProductionPlanRepository;
            _MaterialRepository = MaterialRepository;
            _MaterialConvertRepository = MaterialConvertRepository;
        }
        public override void InitializationSave(Traceability model)
        {
            if (model.BOMID > 0)
            {
                var BOM = _BOMRepository.GetByID(model.BOMID.Value);
                model.IsFinishGoods = BOM.IsFinishGoods;
                model.IsLeadNo = BOM.IsLeadNo;
                model.IsSPST = BOM.IsSPST;


                model.Code01 = BOM.Code01;
                model.Code02 = BOM.Code02;
                model.Code03 = BOM.Code03;
                model.Code04 = BOM.Code04;
                model.Code05 = BOM.Code05;
                model.Code06 = BOM.Code06;
                model.Code07 = BOM.Code07;
                model.Code08 = BOM.Code08;
                model.Code09 = BOM.Code09;

                model.WorkOrder = GlobalHelper.ProductionOrderWorkOrder(model.ParentID.Value, model.MaterialCode, BOM.Code, BOM.Version, "01", model.Date);
            }

            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;

        }
        public override async Task<BaseResult<Traceability>> SaveAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.CompanyID == BaseParameter.BaseModel.CompanyID && o.Barcode == BaseParameter.BaseModel.Barcode).FirstOrDefaultAsync();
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
        public virtual async Task<BaseResult<Traceability>> SyncAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    await _TraceabilityDetailService.SyncTraceabilityDetailAsync(BaseParameter);
                }
            }
            return result;
        }

        public virtual async Task<BaseResult<Traceability>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.List = new List<Traceability>();
            if (BaseParameter.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.MESID > 0 && o.MESID.ToString() == BaseParameter.SearchString).ToListAsync();
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && !string.IsNullOrEmpty(o.BOMECN) && o.BOMECN == BaseParameter.SearchString).ToListAsync();
                    }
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
        public virtual async Task<BaseResult<Traceability>> SyncSQLAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            StringBuilder ListSQL = new StringBuilder();
            ListSQL.AppendLine("UPDATE Traceability JOIN BOM ON Traceability.BOMID=BOM.ID SET Traceability.IsFinishGoods=BOM.IsFinishGoods WHERE Traceability.IsFinishGoods=0;");
            ListSQL.AppendLine("UPDATE Traceability JOIN BOM ON Traceability.BOMID=BOM.ID SET Traceability.IsLeadNo=BOM.IsLeadNo WHERE Traceability.IsLeadNo=0;");
            ListSQL.AppendLine("UPDATE Traceability JOIN BOM ON Traceability.BOMID=BOM.ID SET Traceability.IsSPST=BOM.IsSPST WHERE Traceability.IsSPST=0;");
            string sql = ListSQL.ToString();
            await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetByRandomToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            BaseParameter.Action = BaseParameter.Action ?? 0;
            await SyncSQLAsync(BaseParameter);

            switch (BaseParameter.Action)
            {
                case 0:
                    result.List = await GetByCondition(o => o.Active == true).OrderByDescending(o => o.ID).Take(20).ToListAsync();
                    break;
                case 1:
                    result.List = await GetByCondition(o => o.IsFinishGoods == true && o.Active == true).OrderByDescending(o => o.ID).Take(20).ToListAsync();
                    break;
                case 2:
                    result.List = await GetByCondition(o => o.IsSPST == true && o.Active == true).OrderByDescending(o => o.ID).Take(20).ToListAsync();
                    break;
                case 3:
                    result.List = await GetByCondition(o => o.IsLeadNo == true && o.Active == true).OrderByDescending(o => o.ID).Take(20).ToListAsync();
                    break;
                case 4:
                    result.List = await GetByCondition(o => (o.IsSPST == true || o.IsLeadNo == true) && o.Active == true).OrderByDescending(o => o.ID).Take(20).ToListAsync();
                    break;
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetByCompanyID_Begin_End_SearchString_ActionToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            BaseParameter.Action = BaseParameter.Action ?? 0;
            //await SyncSQLAsync(BaseParameter);

            result.List = new List<Traceability>();


            if (BaseParameter.CompanyID > 0)
            {
                BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;

                BaseParameter.DateBegin = new DateTime(BaseParameter.DateBegin.Value.Year, BaseParameter.DateBegin.Value.Month, BaseParameter.DateBegin.Value.Day, 0, 0, 0);
                BaseParameter.DateEnd = new DateTime(BaseParameter.DateEnd.Value.Year, BaseParameter.DateEnd.Value.Month, BaseParameter.DateEnd.Value.Day, 23, 59, 59);

                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    if (BaseParameter.SearchString.Contains("$$"))
                    {
                        result.List = await GetByCondition(o => !string.IsNullOrEmpty(o.Barcode) && o.Barcode.ToLower().Contains(BaseParameter.SearchString.ToLower())).OrderByDescending(o => o.Date).ToListAsync();
                        if (result.List.Count == 0)
                        {
                            var CategoryDepartmentID = 23;
                            switch (BaseParameter.CompanyID)
                            {
                                case 17:
                                    CategoryDepartmentID = 188;
                                    break;
                            }
                            var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == CategoryDepartmentID && o.Active == true && o.Barcode == BaseParameter.SearchString).FirstOrDefaultAsync();
                            if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0)
                            {
                                var Traceability = new Traceability();
                                Traceability.SortOrder = 0;
                                Traceability.ID = WarehouseInputDetailBarcode.ID;
                                Traceability.Barcode = WarehouseInputDetailBarcode.Barcode;
                                Traceability.Date = WarehouseInputDetailBarcode.DateScan;
                                result.List.Add(Traceability);
                            }
                        }
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.MaterialCode == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.WorkOrder == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.POCode == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.BOMECN == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code01 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code02 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code03 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code04 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code05 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code06 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code07 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (result.List.Count == 0)
                        {
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd && o.Code08 == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                        }
                    }
                }
                else
                {
                    switch (BaseParameter.Action)
                    {
                        case 0:
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd).OrderByDescending(o => o.Date).ToListAsync();
                            break;
                        case 1:
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.IsFinishGoods == true && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd).OrderByDescending(o => o.Date).ToListAsync();
                            break;
                        case 2:
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.IsSPST == true && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd).OrderByDescending(o => o.Date).ToListAsync();
                            break;
                        case 3:
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.IsLeadNo == true && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd).OrderByDescending(o => o.Date).ToListAsync();
                            break;
                        case 4:
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (o.IsSPST == true || o.IsLeadNo == true) && o.Active == true && o.Date != null && o.Date >= BaseParameter.DateBegin && o.Date <= BaseParameter.DateEnd).OrderByDescending(o => o.Date).ToListAsync();
                            break;
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetBySearchStringAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.BaseModel = new Traceability();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.BaseModel = await GetByCondition(o => o.Active == true && o.Barcode == BaseParameter.SearchString).FirstOrDefaultAsync();
            }
            if (result.BaseModel == null)
            {
                result.BaseModel = new Traceability();
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetBySearchStringViaBarcodeRawMaterialToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.List = new List<Traceability>();
            result.ListFilter = new List<Traceability>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                var ListTraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => o.Barcode == BaseParameter.SearchString).ToListAsync();
                if (ListTraceabilityHistory.Count > 0)
                {
                    var CompanyID = ListTraceabilityHistory[0].CompanyID;
                    var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(CompanyID.Value);
                    var ListTraceabilityHistoryParentID = ListTraceabilityHistory.Select(o => o.ParentID).Distinct().ToList();
                    if (ListTraceabilityHistoryParentID.Count > 0)
                    {
                        var ListTraceabilityHistoryParentIDString = string.Join(',', ListTraceabilityHistoryParentID);
                        string sql = @"select * from torder_barcode WHERE ORDER_IDX IN (" + ListTraceabilityHistoryParentIDString + ")";
                        DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                        List<torder_barcode> Listtorder_barcode = new List<torder_barcode>();
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            DataTable dt = ds.Tables[i];
                            Listtorder_barcode.AddRange(SQLHelper.ToList<torder_barcode>(dt));
                        }
                        var ListBarcode = Listtorder_barcode.Select(o => o.TORDER_BARCODENM).Distinct().ToList();
                        result.List = await GetByCondition(o => o.Active == true && o.CompanyID == CompanyID && ListBarcode.Contains(o.Barcode)).ToListAsync();

                        var ListTraceabilityBarcode = result.List.Select(o => o.Barcode).Distinct().ToList();
                        var Listtorder_barcodeSub = Listtorder_barcode.Where(o => !ListTraceabilityBarcode.Contains(o.TORDER_BARCODENM)).ToList();
                        foreach (var torder_barcode in Listtorder_barcodeSub)
                        {
                            var Traceability = new Traceability();
                            Traceability.Barcode = torder_barcode.TORDER_BARCODENM;
                            Traceability.Date = torder_barcode.CREATE_DTM;
                            result.List.Add(Traceability);
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetByPOIDToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.List = new List<Traceability>();
            result.ListFilter = new List<Traceability>();
            if (BaseParameter.ID > 0)
            {
                result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.POID == BaseParameter.ID).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetBySearchString_ActionToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.List = new List<Traceability>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                switch (BaseParameter.Action)
                {
                    case 1:
                        result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.MaterialCode == BaseParameter.SearchString).ToListAsync();
                        break;
                    case 2:
                        result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.Code03 == BaseParameter.SearchString).ToListAsync();
                        break;
                    case 3:
                        result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.Code05 == BaseParameter.SearchString).ToListAsync();
                        break;
                    case 4:
                        result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.Code07 == BaseParameter.SearchString).ToListAsync();
                        break;
                    case 5:
                        result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.Code08 == BaseParameter.SearchString).ToListAsync();
                        break;
                    case 6:
                        result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.Code01 == BaseParameter.SearchString).ToListAsync();
                        break;
                    case 7:
                        result.List = await GetByCondition(o => o.Active == true && o.IsFinishGoods == true && o.WorkOrder == BaseParameter.SearchString).ToListAsync();
                        break;
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetDashboardByCompanyID_ProductionOrderDetailIDToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.List = new List<Traceability>();
            result.ListFilter = new List<Traceability>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.ID > 0)
            {
                BaseParameter.Date = new DateTime(2026, 9, 17, 0, 0, 0);
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                var ProductionOrderDetail = await _ProductionOrderDetailRepository.GetByIDAsync(BaseParameter.ID);
                if (ProductionOrderDetail.ID > 0)
                {
                    var ProductionOrder = await _ProductionOrderRepository.GetByIDAsync(ProductionOrderDetail.ParentID.Value);
                    ProductionOrder.Date = ProductionOrder.Date ?? GlobalHelper.InitializationDateTime;
                    ProductionOrder.Date = new DateTime(ProductionOrder.Date.Value.Year, ProductionOrder.Date.Value.Month, ProductionOrder.Date.Value.Day, 0, 0, 0);
                    var ListROTestLog = new List<ROTestLog>();
                    var MaterialCode = ProductionOrderDetail.MaterialCode;
                    if (MaterialCode.Contains("-GO") || MaterialCode.Contains("-DO") || MaterialCode.Contains("-PW"))
                    {
                        MaterialCode = MaterialCode.Replace("-", "");
                    }

                    var sql = @"SELECT * FROM ROTestLog WHERE PartNumber='" + MaterialCode + "' AND DateTime>='" + ProductionOrder.Date.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    var ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        ListROTestLog.AddRange(SQLHelper.ToList<ROTestLog>(dt));
                    }
                    result.Count02 = ListROTestLog.Count;

                    sql = "update tdpdmtim JOIN tspart ON tdpdmtim.VLID_PART_IDX = tspart.PART_IDX SET tdpdmtim.MaterialCode = tspart.PART_NO WHERE POID> 0 AND (MaterialCode = '' OR MaterialCode IS NULL)";
                    await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                    var Listtdpdmtim = new List<tdpdmtim>();
                    sql = @"SELECT * FROM tdpdmtim WHERE POID=" + ProductionOrderDetail.ParentID + " AND MaterialCode='" + ProductionOrderDetail.MaterialCode + "'";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtdpdmtim.AddRange(SQLHelper.ToList<tdpdmtim>(dt));
                    }
                    result.List01 = new List<Traceability>();
                    foreach (var tdpdmtim in Listtdpdmtim)
                    {
                        var Traceability = new Traceability();
                        Traceability.Barcode = tdpdmtim.VLID_BARCODE ?? "";
                        Traceability.Date = tdpdmtim.CREATE_DTM;
                        Traceability.Quantity = 1;
                        Traceability.MaterialCode = ProductionOrderDetail.MaterialCode;
                        result.List01.Add(Traceability);
                    }
                    result.List02 = result.List01;
                    sql = @"UPDATE Traceability SET POID=" + ProductionOrderDetail.ParentID + " WHERE POID IS NULL AND MaterialID=" + ProductionOrderDetail.MaterialID + " AND Date>='" + BaseParameter.Date.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                    result.Count01 = result.List01.Count;
                    var ListTraceabilityBarcode = result.List01.Select(o => o.Barcode).ToList();
                    var ListTraceability = await GetByCondition(o => o.Active == true && o.POID == ProductionOrderDetail.ParentID && o.IsFinishGoods == true).ToListAsync();
                    if (result.List01.Count == 0)
                    {
                        result.List01 = ListTraceability;
                        result.List02 = result.List01;
                        result.Count01 = result.List01.Count;
                        result.Count02 = ListROTestLog.Count;
                    }
                    var ListTraceabilityID = ListTraceability.Select(o => o.ID).ToList();
                    var ListTraceabilityDetail = await _TraceabilityDetailService.GetByCondition(o => ListTraceabilityID.Contains(o.ParentID ?? 0)).ToListAsync();
                    var ListBarcode = new List<string>();
                    foreach (var Traceability in ListTraceability)
                    {
                        var ListTraceabilityDetailSub = ListTraceabilityDetail.Where(o => o.ParentID == Traceability.ID).ToList();
                        foreach (var TraceabilityDetail in ListTraceabilityDetailSub)
                        {
                            var TraceabilityDetailModelTranfer = new TraceabilityDetailModelTranfer();
                            TraceabilityDetailModelTranfer.TraceabilityDetail = TraceabilityDetail;
                            switch (TraceabilityDetailModelTranfer.TraceabilityDetail.Code)
                            {
                                case "FinishGoods":
                                    try
                                    {
                                        TraceabilityDetailModelTranfer.ListBOM = JsonConvert.DeserializeObject<List<BOM>>(TraceabilityDetail.ListBOM);
                                        var ListBOM = TraceabilityDetailModelTranfer.ListBOM.Where(o => !string.IsNullOrEmpty(o.Note)).ToList();
                                        var ListBOMNote = ListBOM.Select(o => o.Note).Distinct().ToList();
                                        ListBarcode.AddRange(ListBOMNote);
                                    }
                                    catch (Exception ex)
                                    {
                                        string error = ex.Message;
                                    }
                                    break;
                            }
                        }
                    }
                    var Listtrackmtim = new List<trackmtim>();
                    string ListBarcodeString = string.Join(", ", ListBarcode.Select(b => $"'{b}'"));
                    sql = @"SELECT * FROM trackmtim WHERE BARCODE_NM IN (" + ListBarcodeString + ")";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(dt));
                    }
                    result.List03 = new List<Traceability>();
                    foreach (var trackmtim in Listtrackmtim)
                    {
                        var Traceability = new Traceability();
                        Traceability.Barcode = trackmtim.BARCODE_NM ?? "";
                        Traceability.Date = trackmtim.CREATE_DTM;
                        Traceability.Quantity = (decimal)trackmtim.QTY;
                        Traceability.MaterialCode = Traceability.Barcode.Split('$')[0];
                        result.List03.Add(Traceability);
                    }
                    result.Count03 = result.List03.Sum(o => o.Quantity);

                    ListBarcode = result.List03.Select(o => o.Barcode).Distinct().ToList();
                    result.ListFilter = await GetByCondition(o => o.Active == true && ListBarcode.Contains(o.Barcode ?? "")).ToListAsync();
                    ListTraceabilityID = result.ListFilter.Select(o => o.ID).ToList();
                    ListTraceabilityDetail = await _TraceabilityDetailService.GetByCondition(o => ListTraceabilityID.Contains(o.ParentID ?? 0)).ToListAsync();
                    result.List04 = new List<Traceability>();
                    foreach (var Traceability in result.ListFilter)
                    {
                        var ListTraceabilityDetailSub = ListTraceabilityDetail.Where(o => o.ParentID == Traceability.ID).ToList();
                        foreach (var TraceabilityDetail in ListTraceabilityDetailSub)
                        {
                            var TraceabilityDetailModelTranfer = new TraceabilityDetailModelTranfer();
                            TraceabilityDetailModelTranfer.TraceabilityDetail = TraceabilityDetail;
                            switch (TraceabilityDetailModelTranfer.TraceabilityDetail.Code)
                            {
                                case "Material":
                                    try
                                    {
                                        TraceabilityDetailModelTranfer.ListWarehouseInputDetailBarcodeMaterial = JsonConvert.DeserializeObject<List<WarehouseInputDetailBarcodeMaterial>>(TraceabilityDetail.ListProduction);
                                        foreach (var WarehouseInputDetailBarcodeMaterial in TraceabilityDetailModelTranfer.ListWarehouseInputDetailBarcodeMaterial)
                                        {
                                            var TraceabilityAdd = new Traceability();
                                            TraceabilityAdd.Barcode = WarehouseInputDetailBarcodeMaterial.Barcode;
                                            TraceabilityAdd.Date = WarehouseInputDetailBarcodeMaterial.Date;
                                            TraceabilityAdd.Quantity = WarehouseInputDetailBarcodeMaterial.Quantity;
                                            TraceabilityAdd.MaterialCode = WarehouseInputDetailBarcodeMaterial.MaterialName;
                                            TraceabilityAdd.ParentID = WarehouseInputDetailBarcodeMaterial.InvoiceInputID;
                                            TraceabilityAdd.ParentName = WarehouseInputDetailBarcodeMaterial.InvoiceInputName;
                                            TraceabilityAdd.UpdateUserCode = WarehouseInputDetailBarcodeMaterial.UpdateUserCode;
                                            TraceabilityAdd.ID = WarehouseInputDetailBarcodeMaterial.WarehouseInputDetailBarcodeIDMaterial ?? 0;
                                            result.List04.Add(TraceabilityAdd);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        string error = ex.Message;
                                    }
                                    break;
                            }
                        }
                    }
                    if (result.List04.Count == 0)
                    {
                        var ListWarehouseOutput = await _WarehouseOutputRepository.GetByParentIDAndActiveToListAsync(ProductionOrderDetail.ParentID.Value, true);
                        if (ListWarehouseOutput.Count > 0)
                        {
                            var ListWarehouseOutputID = ListWarehouseOutput.Select(o => o.ID).ToList();
                            var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Active == true && ListWarehouseOutputID.Contains(o.ParentID ?? 0)).ToListAsync();
                            if (ListWarehouseOutputDetailBarcode.Count > 0)
                            {
                                var ListWarehouseOutputDetailBarcodeBarcode = ListWarehouseOutputDetailBarcode.Select(o => o.Barcode).Distinct().ToList();
                                var CategoryDepartmentID = 23;
                                switch (BaseParameter.CompanyID)
                                {
                                    case 17:
                                        CategoryDepartmentID = 188;
                                        break;
                                }
                                var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == CategoryDepartmentID && ListWarehouseOutputDetailBarcodeBarcode.Contains(o.Barcode ?? "")).ToListAsync();
                                foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
                                {
                                    var TraceabilityAdd = new Traceability();
                                    TraceabilityAdd.Barcode = WarehouseInputDetailBarcode.Barcode;
                                    TraceabilityAdd.Date = WarehouseInputDetailBarcode.Date;
                                    TraceabilityAdd.Quantity = WarehouseInputDetailBarcode.Quantity;
                                    TraceabilityAdd.MaterialCode = WarehouseInputDetailBarcode.MaterialName;
                                    TraceabilityAdd.ParentID = WarehouseInputDetailBarcode.ParentID;
                                    TraceabilityAdd.ParentName = WarehouseInputDetailBarcode.ParentName;
                                    TraceabilityAdd.UpdateUserCode = WarehouseInputDetailBarcode.UpdateUserCode;
                                    TraceabilityAdd.ID = WarehouseInputDetailBarcode.ID;
                                    result.List04.Add(TraceabilityAdd);
                                }
                            }
                        }
                    }
                    result.Count04 = result.List04.Count;
                }
            }
            return result;
        }

        public virtual async Task<BaseResult<Traceability>> GetDashboardByCompanyID_Date_ProductionOrderProductionPlanIDToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.List = new List<Traceability>();
            result.ListFilter = new List<Traceability>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.ID > 0)
            {
                var CategoryDepartmentID = 23;
                switch (BaseParameter.CompanyID)
                {
                    case 17:
                        CategoryDepartmentID = 188;
                        break;
                }

                BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                var ProductionOrderProductionPlan = await _ProductionOrderProductionPlanRepository.GetByIDAsync(BaseParameter.ID);
                if (ProductionOrderProductionPlan.ID > 0)
                {
                    var ListROTestLog = new List<ROTestLog>();
                    var MaterialCode = ProductionOrderProductionPlan.MaterialCode ?? GlobalHelper.InitializationString;
                    MaterialCode = MaterialCode.Replace("-", "");

                    var sql = @"SELECT * FROM ROTestLog WHERE REPLACE(PartNumber, '-', '')='" + MaterialCode + "' AND (DateTime BETWEEN '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 23:59:59") + "')";
                    var ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        ListROTestLog.AddRange(SQLHelper.ToList<ROTestLog>(dt));
                    }
                    result.Count02 = ListROTestLog.Count;

                    sql = @"UPDATE tdpdmtim SET WorkOrder = CONCAT(MaterialCode, '-', DATE_FORMAT(`CREATE_DTM`, '%Y%m%d'), '01') WHERE POID>0 AND WorkOrder IS NULL;";
                    await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                    var Listtdpdmtim = new List<tdpdmtim>();
                    sql = @"SELECT * FROM tdpdmtim WHERE POID=" + ProductionOrderProductionPlan.ParentID + " AND MaterialID=" + ProductionOrderProductionPlan.MaterialID + " AND (CREATE_DTM BETWEEN '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 23:59:59") + "')";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtdpdmtim.AddRange(SQLHelper.ToList<tdpdmtim>(dt));
                    }
                    result.List01 = new List<Traceability>();
                    foreach (var tdpdmtim in Listtdpdmtim)
                    {
                        var Traceability = new Traceability();
                        Traceability.Barcode = tdpdmtim.VLID_BARCODE ?? "";
                        Traceability.Date = tdpdmtim.CREATE_DTM;
                        Traceability.Quantity = 1;
                        Traceability.MaterialCode = ProductionOrderProductionPlan.MaterialCode;
                        result.List01.Add(Traceability);
                    }
                    if (result.Count02 > 0)
                    {
                        result.List02 = result.List01;
                    }
                    result.Count01 = result.List01.Count;

                    sql = @"UPDATE Traceability SET POID=" + ProductionOrderProductionPlan.ParentID + " WHERE POID IS NULL AND MaterialID=" + ProductionOrderProductionPlan.MaterialID + " AND Date>='" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 00:00:00") + "'";
                    await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                    var Listtrackmtim = new List<trackmtim>();
                    //sql = @"SELECT * FROM trackmtim WHERE POID=" + ProductionOrderProductionPlan.ParentID + " AND MaterialID=" + ProductionOrderProductionPlan.MaterialID + " AND (RACKOUT_DTM BETWEEN '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 23:59:59") + "')";
                    sql = @"SELECT * FROM trackmtim WHERE POID=" + ProductionOrderProductionPlan.ParentID + " AND MaterialID=" + ProductionOrderProductionPlan.MaterialID;
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(dt));
                    }
                    result.List03 = new List<Traceability>();
                    foreach (var trackmtim in Listtrackmtim)
                    {
                        var Traceability = new Traceability();
                        Traceability.Barcode = trackmtim.BARCODE_NM ?? "";
                        Traceability.Date = trackmtim.CREATE_DTM;
                        Traceability.Quantity = (decimal)trackmtim.QTY;
                        Traceability.MaterialCode = Traceability.Barcode.Split('$')[0];
                        result.List03.Add(Traceability);
                    }
                    result.Count03 = result.List03.Count;

                    var ListBarcode03 = result.List03.Select(o => o.Barcode).Distinct().ToList();
                    string ListBarcode03String = string.Join(", ", ListBarcode03.Select(b => $"'{b}'"));
                    var Listtorder_barcode = new List<torder_barcode>();
                    sql = @"SELECT * FROM torder_barcode WHERE TORDER_BARCODENM IN (" + ListBarcode03String + ")";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtorder_barcode.AddRange(SQLHelper.ToList<torder_barcode>(dt));
                    }

                    var Listtorder_barcode_lp = new List<torder_barcode_lp>();
                    sql = @"SELECT * FROM torder_barcode_lp WHERE TORDER_BARCODENM IN (" + ListBarcode03String + ")";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtorder_barcode_lp.AddRange(SQLHelper.ToList<torder_barcode_lp>(dt));
                    }

                    var Listtorder_barcode_sp = new List<torder_barcode_sp>();
                    sql = @"SELECT * FROM torder_barcode_sp WHERE TORDER_BARCODENM IN (" + ListBarcode03String + ")";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtorder_barcode_sp.AddRange(SQLHelper.ToList<torder_barcode_sp>(dt));
                    }

                    List<long?> Listtorder_barcodeORDER_IDX = Listtorder_barcode.Select(o => (long?)o.ORDER_IDX).Distinct().ToList();
                    List<long?> Listtorder_barcode_lpORDER_IDX = Listtorder_barcode_lp.Select(o => (long?)o.ORDER_IDX).Distinct().ToList();
                    List<long?> Listtorder_barcode_spORDER_IDX = Listtorder_barcode_sp.Select(o => (long?)o.ORDER_IDX).Distinct().ToList();
                    List<long?> ListORDER_IDX = Listtorder_barcodeORDER_IDX.Union(Listtorder_barcode_lpORDER_IDX).Union(Listtorder_barcode_spORDER_IDX).ToList();

                    var ListWarehouseInputDetailBarcodeBarcode = new List<string?>();
                    var ListTraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => ListORDER_IDX.Contains(o.ParentID)).ToListAsync();
                    var ListTraceabilityHistoryBarcode = ListTraceabilityHistory.Select(o => o.Barcode).Distinct().ToList();
                    var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.ParentID == ProductionOrderProductionPlan.ParentID).ToListAsync();
                    var ListWarehouseOutputDetailBarcode = new List<WarehouseOutputDetailBarcode>();
                    if (ListWarehouseOutput.Count > 0)
                    {
                        var ListWarehouseOutputID = ListWarehouseOutput.Select(o => o.ID).Distinct().ToList();
                        ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Active == true && ListWarehouseOutputID.Contains(o.ParentID ?? 0)).ToListAsync();
                        var ListWarehouseOutputDetailBarcodeBarcode = ListWarehouseOutputDetailBarcode.Select(o => o.Barcode).Distinct().ToList();
                        ListWarehouseInputDetailBarcodeBarcode = ListTraceabilityHistoryBarcode.Union(ListWarehouseOutputDetailBarcodeBarcode).ToList();
                    }
                    else
                    {
                        ListWarehouseInputDetailBarcodeBarcode = ListTraceabilityHistoryBarcode;
                    }
                    var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == CategoryDepartmentID && ListWarehouseInputDetailBarcodeBarcode.Contains(o.Barcode ?? "")).ToListAsync();
                    result.List04 = new List<Traceability>();

                    foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
                    {
                        var TraceabilityAdd = new Traceability();
                        TraceabilityAdd.Barcode = WarehouseInputDetailBarcode.Barcode;
                        TraceabilityAdd.Date = WarehouseInputDetailBarcode.Date;
                        TraceabilityAdd.Quantity = WarehouseInputDetailBarcode.Quantity;
                        TraceabilityAdd.MaterialID = WarehouseInputDetailBarcode.MaterialID;
                        TraceabilityAdd.MaterialCode = WarehouseInputDetailBarcode.MaterialName;
                        TraceabilityAdd.ParentID = WarehouseInputDetailBarcode.ParentID;
                        TraceabilityAdd.ParentName = WarehouseInputDetailBarcode.ParentName;
                        TraceabilityAdd.UpdateUserCode = WarehouseInputDetailBarcode.UpdateUserCode;
                        TraceabilityAdd.ID = WarehouseInputDetailBarcode.ID;
                        var WarehouseOutputDetailBarcode = ListWarehouseOutputDetailBarcode.Where(o => o.Barcode == TraceabilityAdd.Barcode).FirstOrDefault();
                        if (WarehouseOutputDetailBarcode != null && WarehouseOutputDetailBarcode.ID > 0)
                        {
                            TraceabilityAdd.Quantity = WarehouseOutputDetailBarcode.Quantity;
                        }
                        var TraceabilityAddCheck = result.List04.Where(o => o.ID == TraceabilityAdd.ID).FirstOrDefault();
                        if (TraceabilityAddCheck == null)
                        {
                            result.List04.Add(TraceabilityAdd);
                        }
                    }
                    result.Count04 = result.List04.Count;

                    result.List05 = new List<Traceability>();
                    result.List06 = new List<Traceability>();
                    result.List07 = new List<Traceability>();
                    result.Count05 = 0;
                    result.Count06 = 0;
                    var ListBOM = await _BOMRepository.GetByCondition(o => o.ParentID == ProductionOrderProductionPlan.BOMID && o.Active == true && o.ParentID01 == null).ToListAsync();
                    if (ListBOM.Count > 0)
                    {
                        var CountCheck = 0;
                        foreach (var BOM in ListBOM)
                        {
                            var Traceability = result.List03.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                            if (Traceability != null)
                            {
                                CountCheck = CountCheck + 1;
                            }
                            var TraceabilityAdd = new Traceability();
                            TraceabilityAdd.MaterialCode = BOM.MaterialCode;
                            TraceabilityAdd.Quantity = result.List03.Where(o => o.MaterialCode == TraceabilityAdd.MaterialCode).Sum(o => o.Quantity);
                            result.List05.Add(TraceabilityAdd);
                        }
                        if (CountCheck == ListBOM.Count)
                        {
                            var List05QuantityMin = result.List05.Min(o => o.Quantity);
                            var ListBOMQuantityMin = ListBOM.Min(o => o.Quantity);
                            result.Count05 = List05QuantityMin / ListBOMQuantityMin;
                        }
                    }
                    var ListBOMDetail = await _BOMDetailRepository.GetByParentIDAndActiveToListAsync(ProductionOrderProductionPlan.BOMID.Value, true);
                    if (ListBOMDetail.Count > 0)
                    {
                        var ListBOMDetailMaterialID = ListBOMDetail.Select(o => o.MaterialID02).Distinct().ToList();
                        var ListMaterialConvert = await _MaterialConvertRepository.GetByCondition(o => ListBOMDetailMaterialID.Contains(o.ParentID)).ToListAsync();
                        var CountCheck = 0;
                        var Quantity = 0;
                        try
                        {
                            foreach (PropertyInfo proProductionOrderProductionPlanDate in ProductionOrderProductionPlan.GetType().GetProperties())
                            {
                                if (proProductionOrderProductionPlanDate.Name.Contains("Date") && !proProductionOrderProductionPlanDate.Name.Contains("DatePO"))
                                {
                                    try
                                    {
                                        var Date = (DateTime?)proProductionOrderProductionPlanDate.GetValue(ProductionOrderProductionPlan) ?? null;
                                        if (Date != null && BaseParameter.Date.Value.Date == Date.Value.Date)
                                        {
                                            var Index = proProductionOrderProductionPlanDate.Name.Substring(4);
                                            var IndexNumber = int.Parse(Index);
                                            var IndexNumberString = IndexNumber.ToString();
                                            if (IndexNumber < 10)
                                            {
                                                IndexNumberString = "0" + IndexNumberString;
                                            }
                                            if (IndexNumber > 0)
                                            {
                                                var ProductionOrderProductionPlanQuantity = "Quantity" + IndexNumberString;
                                                foreach (PropertyInfo proProductionOrderProductionPlanQuantity in ProductionOrderProductionPlan.GetType().GetProperties())
                                                {
                                                    if (proProductionOrderProductionPlanQuantity.Name == ProductionOrderProductionPlanQuantity)
                                                    {
                                                        Quantity = (int)proProductionOrderProductionPlanQuantity.GetValue(ProductionOrderProductionPlan);
                                                        break;
                                                    }
                                                }
                                            }
                                            break;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        string mes = ex.Message;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string mes = ex.Message;
                        }
                        foreach (var BOMDetail in ListBOMDetail)
                        {
                            if (BOMDetail.MaterialCode02 == "KH2000016-21")
                            {

                            }
                            var ListWarehouseInputDetailBarcodeSub = result.List04.Where(o => o.MaterialCode == BOMDetail.MaterialCode02).ToList();
                            if (ListWarehouseInputDetailBarcodeSub.Count == 0)
                            {
                                ListWarehouseInputDetailBarcodeSub = result.List04.Where(o => !string.IsNullOrEmpty(o.MaterialCode) && !string.IsNullOrEmpty(BOMDetail.MaterialCode02) && o.MaterialCode.Contains(BOMDetail.MaterialCode02)).ToList();
                            }
                            var Traceability006 = new Traceability();
                            Traceability006.Description = BOMDetail.Description;
                            Traceability006.MaterialCode = BOMDetail.MaterialCode02;
                            var WarehouseQuantity = ListWarehouseInputDetailBarcodeSub.Sum(o => o.Quantity ?? 0);
                            var PlanQuantity = Quantity;
                            var BOMQuantity = BOMDetail.Quantity02 ?? 0;
                            var RequestQuantity = PlanQuantity * BOMQuantity;
                            var GAPQuantity = WarehouseQuantity - RequestQuantity;
                            Traceability006.Quantity = Math.Ceiling(WarehouseQuantity / BOMQuantity);
                            Traceability006.Code01 = PlanQuantity.ToString("N0");
                            Traceability006.Code02 = BOMQuantity.ToString("N2");
                            Traceability006.Code03 = RequestQuantity.ToString("N2");
                            Traceability006.Code04 = WarehouseQuantity.ToString("N0");
                            Traceability006.Code05 = GAPQuantity.ToString("N2");

                            var Traceability007 = new Traceability();
                            Traceability007.Description = Traceability006.Description;
                            Traceability007.MaterialCode = Traceability006.MaterialCode;
                            Traceability007.Quantity = Traceability006.Quantity;
                            Traceability007.Code01 = Traceability006.Code01;
                            Traceability007.Code02 = Traceability006.Code02;
                            Traceability007.Code03 = Traceability006.Code03;
                            Traceability007.Code04 = Traceability006.Code04;
                            Traceability007.Code05 = Traceability006.Code05;

                            if (WarehouseQuantity > 0)
                            {
                                result.List06.Add(Traceability006);
                                result.List07.Add(Traceability007);
                            }
                        }

                        result.Count06 = result.List06.Min(o => o.Quantity ?? 0);
                    }
                    result.Count07 = result.Count06 - result.Count05;

                    for (int i = 0; i < result.List07.Count; i++)
                    {
                        var QuantityINPUT = result.List07[i].Quantity ?? 0;
                        decimal QuantityOUTPUT = 0;
                        var BOMDetail = ListBOMDetail.Where(o => o.MaterialCode02 == result.List07[i].MaterialCode).FirstOrDefault();
                        if (BOMDetail != null && BOMDetail.ID > 0)
                        {
                            QuantityOUTPUT = (BOMDetail.Quantity02 * result.Count05) ?? 0;
                        }
                        var QuantitySTOCK = QuantityINPUT - QuantityOUTPUT;
                        result.List07[i].Quantity = QuantitySTOCK;
                        result.List07[i].Code01 = QuantityINPUT.ToString("N0");
                        result.List07[i].Code02 = QuantityOUTPUT.ToString("N0");
                        result.List07[i].Code03 = QuantitySTOCK.ToString("N0");
                    }
                    result.List06 = result.List06.Where(o => o.Quantity > 0).ToList();
                    result.List07 = result.List07.Where(o => o.Quantity > 0).ToList();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> GetDashboardByCompanyID_DateToListAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            result.List = new List<Traceability>();
            result.ListFilter = new List<Traceability>();
            if (BaseParameter.CompanyID > 0)
            {
                BaseParameter.Date = BaseParameter.Date ?? new DateTime(2026, 9, 17, 0, 0, 0);
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);

                var ListROTestLog = new List<ROTestLog>();

                var sql = @"SELECT * FROM ROTestLog WHERE (DateTime BETWEEN '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 23:59:59") + "')";
                var ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    ListROTestLog.AddRange(SQLHelper.ToList<ROTestLog>(dt));
                }
                result.Count02 = ListROTestLog.Count;

                var Listtdpdmtim = new List<tdpdmtim>();
                sql = @"SELECT * FROM tdpdmtim WHERE (CREATE_DTM BETWEEN '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + BaseParameter.Date.Value.ToString("yyyy-MM-dd 23:59:59") + "')";
                ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    Listtdpdmtim.AddRange(SQLHelper.ToList<tdpdmtim>(dt));
                }
                result.Count01 = Listtdpdmtim.Count;

                var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
                if (ListWarehouseOutput.Count > 0)
                {
                    var ListWarehouseOutputID = ListWarehouseOutput.Select(o => o.ID).ToList();
                    var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Active == true && ListWarehouseOutputID.Contains(o.ParentID ?? 0)).ToListAsync();
                    if (ListWarehouseOutputDetailBarcode.Count > 0)
                    {
                        var ListWarehouseOutputDetailBarcodeBarcode = ListWarehouseOutputDetailBarcode.Select(o => o.Barcode).Distinct().ToList();
                        var CategoryDepartmentID = 23;
                        switch (BaseParameter.CompanyID)
                        {
                            case 17:
                                CategoryDepartmentID = 188;
                                break;
                        }
                        var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == CategoryDepartmentID && ListWarehouseOutputDetailBarcodeBarcode.Contains(o.Barcode ?? "")).ToListAsync();
                        result.Count04 = ListWarehouseInputDetailBarcode.Count;
                    }
                }


            }
            return result;
        }
    }
}

