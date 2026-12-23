namespace Service.Implement
{
    public class TraceabilityDetailService : BaseService<TraceabilityDetail, ITraceabilityDetailRepository>
    , ITraceabilityDetailService
    {

        private readonly ITraceabilityDetailRepository _TraceabilityDetailRepository;
        private readonly ITraceabilityRepository _TraceabilityRepository;
        private readonly ITraceabilityHistoryRepository _TraceabilityHistoryRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IWarehouseInputDetailBarcodeMaterialRepository _WarehouseInputDetailBarcodeMaterialRepository;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMDetailRepository _BOMDetailRepository;

        public TraceabilityDetailService(ITraceabilityDetailRepository TraceabilityDetailRepository
            , ITraceabilityRepository TraceabilityRepository
            , ITraceabilityHistoryRepository TraceabilityHistoryRepository
            , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository
            , IWarehouseInputDetailBarcodeMaterialRepository WarehouseInputDetailBarcodeMaterialRepository
            , IBOMRepository BOMRepository
            , IBOMDetailRepository BOMDetailRepository
            ) : base(TraceabilityDetailRepository)
        {
            _TraceabilityDetailRepository = TraceabilityDetailRepository;
            _TraceabilityRepository = TraceabilityRepository;
            _TraceabilityHistoryRepository = TraceabilityHistoryRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
            _WarehouseInputDetailBarcodeMaterialRepository = WarehouseInputDetailBarcodeMaterialRepository;
            _BOMRepository = BOMRepository;
            _BOMDetailRepository = BOMDetailRepository;

        }
        public override async Task<BaseResult<TraceabilityDetail>> SaveAsync(BaseParameter<TraceabilityDetail> BaseParameter)
        {
            var result = new BaseResult<TraceabilityDetail>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.Code == BaseParameter.BaseModel.Code).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }

        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            await SyncTraceabilityDetailMaterialAsync(BaseParameter);
            await SyncTraceabilityDetailKOMAXAsync(BaseParameter);
            await SyncTraceabilityDetailLPAsync(BaseParameter);
            await SyncTraceabilityDetailSWAsync(BaseParameter);
            await SyncTraceabilityDetailSPSTAsync(BaseParameter);
            await SyncTraceabilityDetailLeadNoLPAsync(BaseParameter);
            await SyncTraceabilityDetailLeadNoSWAsync(BaseParameter);
            await SyncTraceabilityDetailLeadNoSPSTAsync(BaseParameter);
            await SyncTraceabilityDetailFinishGoodsAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailMaterialAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;
                                var ListBOMDetail = new List<BOMDetail>();
                                if (BaseParameter.BaseModel.BOMID > 0)
                                {
                                    ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => o.ParentID == BaseParameter.BaseModel.BOMID).ToListAsync();
                                }

                                var ListWarehouseInputDetailBarcodeMaterial = await _WarehouseInputDetailBarcodeMaterialRepository.GetByCondition(o => o.WarehouseInputDetailBarcodeID == BaseParameter.BaseModel.ParentID).ToListAsync();
                                for (var i = 0; i < ListWarehouseInputDetailBarcodeMaterial.Count; i++)
                                {
                                    if (string.IsNullOrEmpty(ListWarehouseInputDetailBarcodeMaterial[i].Barcode))
                                    {
                                        if (!string.IsNullOrEmpty(ListWarehouseInputDetailBarcodeMaterial[i].Display))
                                        {
                                            var TraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => o.ParentID == ListWarehouseInputDetailBarcodeMaterial[i].ORDER_IDX && o.MaterialID == ListWarehouseInputDetailBarcodeMaterial[i].MaterialID).FirstOrDefaultAsync();
                                            if (TraceabilityHistory == null)
                                            {
                                                TraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => o.ParentID == ListWarehouseInputDetailBarcodeMaterial[i].ORDER_IDX && o.MaterialCode == ListWarehouseInputDetailBarcodeMaterial[i].MaterialName).FirstOrDefaultAsync();
                                            }
                                            if (TraceabilityHistory != null && TraceabilityHistory.ID > 0)
                                            {
                                                ListWarehouseInputDetailBarcodeMaterial[i].Barcode = TraceabilityHistory.Barcode;
                                                ListWarehouseInputDetailBarcodeMaterial[i].Date = TraceabilityHistory.Date;
                                                ListWarehouseInputDetailBarcodeMaterial[i].UpdateUserCode = TraceabilityHistory.UpdateUserCode;
                                            }

                                            if (!string.IsNullOrEmpty(ListWarehouseInputDetailBarcodeMaterial[i].Barcode))
                                            {
                                                long? CategoryDepartmentID = 23;
                                                if (ListWarehouseInputDetailBarcodeMaterial[i].CompanyID == 17)
                                                {
                                                    CategoryDepartmentID = 188;
                                                }
                                                var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.Barcode == ListWarehouseInputDetailBarcodeMaterial[i].Barcode && o.CategoryDepartmentID == CategoryDepartmentID).FirstOrDefaultAsync();
                                                if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0)
                                                {
                                                    ListWarehouseInputDetailBarcodeMaterial[i].CategoryDepartmentID = WarehouseInputDetailBarcode.CategoryDepartmentID;
                                                    ListWarehouseInputDetailBarcodeMaterial[i].WarehouseInputDetailBarcodeIDMaterial = WarehouseInputDetailBarcode.ID;
                                                    ListWarehouseInputDetailBarcodeMaterial[i].InvoiceInputID = WarehouseInputDetailBarcode.ParentID;
                                                    ListWarehouseInputDetailBarcodeMaterial[i].InvoiceInputName = WarehouseInputDetailBarcode.ParentName;
                                                }
                                            }
                                        }
                                    }
                                }
                                await _WarehouseInputDetailBarcodeMaterialRepository.UpdateRangeAsync(ListWarehouseInputDetailBarcodeMaterial);
                                JSON01 = System.Text.Json.JsonSerializer.Serialize(ListBOMDetail, options);
                                JSON02 = System.Text.Json.JsonSerializer.Serialize(ListWarehouseInputDetailBarcodeMaterial, options);

                                var TraceabilityDetail = new TraceabilityDetail();
                                TraceabilityDetail = new TraceabilityDetail();
                                TraceabilityDetail.Active = true;
                                TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                TraceabilityDetail.Code = "Material";
                                TraceabilityDetail.ListBOM = JSON01;
                                TraceabilityDetail.ListProduction = JSON02;
                                var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                await SaveAsync(BaseParameterTraceabilityDetail);
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailKOMAXAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;

                                List<torderlist> Listtorderlist = new List<torderlist>();
                                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.BaseModel.CompanyID.Value);
                                string sql = @"SELECT * FROM torderlist WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                if (ds.Tables.Count > 0)
                                {
                                    Listtorderlist.AddRange(SQLHelper.ToList<torderlist>(ds.Tables[0]));
                                }
                                if (Listtorderlist.Count > 0)
                                {
                                    List<torderinspection> Listtorderinspection = new List<torderinspection>();
                                    sql = @"SELECT * FROM torderinspection WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                    if (ds.Tables.Count > 0)
                                    {
                                        Listtorderinspection.AddRange(SQLHelper.ToList<torderinspection>(ds.Tables[0]));
                                    }
                                    Listtorderlist = Listtorderlist.OrderBy(o => o.CREATE_DTM).ToList();
                                    Listtorderinspection = Listtorderinspection.OrderBy(o => o.CREATE_DTM).ToList();
                                    JSON01 = System.Text.Json.JsonSerializer.Serialize(Listtorderlist, options);
                                    JSON02 = System.Text.Json.JsonSerializer.Serialize(Listtorderinspection, options);

                                    var TraceabilityDetail = new TraceabilityDetail();
                                    TraceabilityDetail.Active = true;
                                    TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                    TraceabilityDetail.Code = "KOMAX";
                                    TraceabilityDetail.ListBOM = JSON01;
                                    TraceabilityDetail.ListProduction = JSON02;
                                    var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                    BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                    await SaveAsync(BaseParameterTraceabilityDetail);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailLPAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;

                                List<torderlist_lp> Listtorderlist_lp = new List<torderlist_lp>();
                                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.BaseModel.CompanyID.Value);
                                string sql = @"SELECT * FROM torderlist_lp WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                if (ds.Tables.Count > 0)
                                {
                                    Listtorderlist_lp.AddRange(SQLHelper.ToList<torderlist_lp>(ds.Tables[0]));
                                }
                                if (Listtorderlist_lp.Count > 0)
                                {
                                    List<torderinspection_lp> Listtorderinspection_lp = new List<torderinspection_lp>();
                                    sql = @"SELECT * FROM torderinspection_lp WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                    if (ds.Tables.Count > 0)
                                    {
                                        Listtorderinspection_lp.AddRange(SQLHelper.ToList<torderinspection_lp>(ds.Tables[0]));
                                    }
                                    Listtorderlist_lp = Listtorderlist_lp.OrderBy(o => o.CREATE_DTM).ToList();
                                    Listtorderinspection_lp = Listtorderinspection_lp.OrderBy(o => o.CREATE_DTM).ToList();
                                    JSON01 = System.Text.Json.JsonSerializer.Serialize(Listtorderlist_lp, options);
                                    JSON02 = System.Text.Json.JsonSerializer.Serialize(Listtorderinspection_lp, options);

                                    var TraceabilityDetail = new TraceabilityDetail();
                                    TraceabilityDetail.Active = true;
                                    TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                    TraceabilityDetail.Code = "LP";
                                    TraceabilityDetail.ListBOM = JSON01;
                                    TraceabilityDetail.ListProduction = JSON02;
                                    var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                    BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                    await SaveAsync(BaseParameterTraceabilityDetail);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailSWAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;


                                List<torderlist_sw> Listtorderlist_sw = new List<torderlist_sw>();
                                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.BaseModel.CompanyID.Value);
                                string sql = @"SELECT * FROM torderlist_sw WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                if (ds.Tables.Count > 0)
                                {
                                    Listtorderlist_sw.AddRange(SQLHelper.ToList<torderlist_sw>(ds.Tables[0]));
                                }
                                if (Listtorderlist_sw.Count > 0)
                                {
                                    List<torderinspection_sw> Listtorderinspection_sw = new List<torderinspection_sw>();
                                    sql = @"SELECT * FROM torderinspection_sw WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                    if (ds.Tables.Count > 0)
                                    {
                                        Listtorderinspection_sw.AddRange(SQLHelper.ToList<torderinspection_sw>(ds.Tables[0]));
                                    }
                                    Listtorderlist_sw = Listtorderlist_sw.OrderBy(o => o.CREATE_DTM).ToList();
                                    Listtorderinspection_sw = Listtorderinspection_sw.OrderBy(o => o.CREATE_DTM).ToList();
                                    JSON01 = System.Text.Json.JsonSerializer.Serialize(Listtorderlist_sw, options);
                                    JSON02 = System.Text.Json.JsonSerializer.Serialize(Listtorderinspection_sw, options);

                                    var TraceabilityDetail = new TraceabilityDetail();
                                    TraceabilityDetail.Active = true;
                                    TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                    TraceabilityDetail.Code = "SW";
                                    TraceabilityDetail.ListBOM = JSON01;
                                    TraceabilityDetail.ListProduction = JSON02;
                                    var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                    BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                    await SaveAsync(BaseParameterTraceabilityDetail);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailSPSTAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;

                                List<torderlist_spst> Listtorderlist_spst = new List<torderlist_spst>();
                                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.BaseModel.CompanyID.Value);
                                string sql = @"SELECT * FROM torderlist_spst WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                if (ds.Tables.Count > 0)
                                {
                                    Listtorderlist_spst.AddRange(SQLHelper.ToList<torderlist_spst>(ds.Tables[0]));
                                }
                                if (Listtorderlist_spst.Count > 0)
                                {
                                    List<torderinspection_spst> Listtorderinspection_spst = new List<torderinspection_spst>();
                                    sql = @"SELECT * FROM torderinspection_spst WHERE ORDER_IDX = " + BaseParameter.BaseModel.MESID;
                                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                    if (ds.Tables.Count > 0)
                                    {
                                        Listtorderinspection_spst.AddRange(SQLHelper.ToList<torderinspection_spst>(ds.Tables[0]));
                                    }
                                    Listtorderlist_spst = Listtorderlist_spst.OrderBy(o => o.CREATE_DTM).ToList();
                                    Listtorderinspection_spst = Listtorderinspection_spst.OrderBy(o => o.CREATE_DTM).ToList();
                                    JSON01 = System.Text.Json.JsonSerializer.Serialize(Listtorderlist_spst, options);
                                    JSON02 = System.Text.Json.JsonSerializer.Serialize(Listtorderinspection_spst, options);

                                    var TraceabilityDetail = new TraceabilityDetail();
                                    TraceabilityDetail.Active = true;
                                    TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                    TraceabilityDetail.Code = "SPST";
                                    TraceabilityDetail.ListBOM = JSON01;
                                    TraceabilityDetail.ListProduction = JSON02;
                                    var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                    BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                    await SaveAsync(BaseParameterTraceabilityDetail);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailLeadNoLPAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;


                                var ListTraceabilityHistoryRepository = await _TraceabilityHistoryRepository.GetByCondition(o => o.Name == BaseParameter.BaseModel.Barcode && o.ParentID == BaseParameter.BaseModel.MESID && o.Code == "LP").ToListAsync();
                                if (ListTraceabilityHistoryRepository.Count > 0)
                                {
                                    ListTraceabilityHistoryRepository = ListTraceabilityHistoryRepository.OrderBy(o => o.Date).ToList();
                                    JSON02 = System.Text.Json.JsonSerializer.Serialize(ListTraceabilityHistoryRepository, options);
                                    var TraceabilityDetail = new TraceabilityDetail();
                                    TraceabilityDetail.Active = true;
                                    TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                    TraceabilityDetail.Code = "LeadNoLP";
                                    TraceabilityDetail.ListProduction = JSON02;
                                    var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                    BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                    await SaveAsync(BaseParameterTraceabilityDetail);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailLeadNoSWAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;


                                var ListTraceabilityHistoryRepository = await _TraceabilityHistoryRepository.GetByCondition(o => o.Name == BaseParameter.BaseModel.Barcode && o.ParentID == BaseParameter.BaseModel.MESID && o.Code == "SW").ToListAsync();
                                if (ListTraceabilityHistoryRepository.Count > 0)
                                {
                                    ListTraceabilityHistoryRepository = ListTraceabilityHistoryRepository.OrderBy(o => o.Date).ToList();
                                    JSON02 = System.Text.Json.JsonSerializer.Serialize(ListTraceabilityHistoryRepository, options);
                                    var TraceabilityDetail = new TraceabilityDetail();
                                    TraceabilityDetail.Active = true;
                                    TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                    TraceabilityDetail.Code = "LeadNoSW";
                                    TraceabilityDetail.ListProduction = JSON02;
                                    var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                    BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                    await SaveAsync(BaseParameterTraceabilityDetail);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailLeadNoSPSTAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;

                                var ListTraceabilityHistoryRepository = await _TraceabilityHistoryRepository.GetByCondition(o => o.Name == BaseParameter.BaseModel.Barcode && o.ParentID == BaseParameter.BaseModel.MESID && o.Code == "SPST").ToListAsync();
                                if (ListTraceabilityHistoryRepository.Count > 0)
                                {
                                    ListTraceabilityHistoryRepository = ListTraceabilityHistoryRepository.OrderBy(o => o.Date).ToList();
                                    JSON02 = System.Text.Json.JsonSerializer.Serialize(ListTraceabilityHistoryRepository, options);
                                    var TraceabilityDetail = new TraceabilityDetail();
                                    TraceabilityDetail.Active = true;
                                    TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                    TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                    TraceabilityDetail.Code = "LeadNoSPST";
                                    TraceabilityDetail.ListProduction = JSON02;
                                    var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                    BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                    await SaveAsync(BaseParameterTraceabilityDetail);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Traceability>> SyncTraceabilityDetailFinishGoodsAsync(BaseParameter<Traceability> BaseParameter)
        {
            var result = new BaseResult<Traceability>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.CompanyID > 0)
                        {
                            if (BaseParameter.BaseModel.MESID > 0)
                            {
                                var options = new JsonSerializerOptions { WriteIndented = true };
                                string JSON01 = GlobalHelper.InitializationString;
                                string JSON02 = GlobalHelper.InitializationString;
                                string JSON03 = GlobalHelper.InitializationString;

                                if (BaseParameter.BaseModel.IsFinishGoods == true)
                                {
                                    if (BaseParameter.BaseModel.BOMID > 0)
                                    {
                                        if (BaseParameter.BaseModel.CategoryDepartmentID > 0)
                                        {
                                            var ListBOM = await _BOMRepository.GetByCondition(o => o.ParentID == BaseParameter.BaseModel.BOMID).ToListAsync();
                                            for (int i = 0; i < ListBOM.Count; i++)
                                            {
                                                ListBOM[i].UpdateDate = null;
                                                var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.QuantityInventory > 0 && o.MaterialID == ListBOM[i].MaterialID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.BOMID == ListBOM[i].ID).OrderByDescending(o => o.DateScan).FirstOrDefaultAsync();
                                                if (WarehouseInputDetailBarcode == null)
                                                {
                                                    WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.QuantityInventory > 0 && o.MaterialID == ListBOM[i].MaterialID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID).OrderByDescending(o => o.DateScan).FirstOrDefaultAsync();
                                                }
                                                if (WarehouseInputDetailBarcode == null)
                                                {
                                                    WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.QuantityInventory > 0 && o.MaterialID == ListBOM[i].MaterialID && o.BOMID == ListBOM[i].ID).OrderByDescending(o => o.DateScan).FirstOrDefaultAsync();
                                                }
                                                if (WarehouseInputDetailBarcode == null)
                                                {
                                                    WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.QuantityInventory > 0 && o.MaterialID == ListBOM[i].MaterialID).OrderByDescending(o => o.DateScan).FirstOrDefaultAsync();
                                                }
                                                if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0)
                                                {
                                                    ListBOM[i].Note = WarehouseInputDetailBarcode.Barcode;
                                                    ListBOM[i].UpdateDate = WarehouseInputDetailBarcode.Date;

                                                    WarehouseInputDetailBarcode.QuantityOutput = WarehouseInputDetailBarcode.QuantityOutput + ListBOM[i].Quantity;
                                                    WarehouseInputDetailBarcode.QuantityInventory = WarehouseInputDetailBarcode.Quantity + WarehouseInputDetailBarcode.QuantityOutput;
                                                    await _WarehouseInputDetailBarcodeRepository.UpdateAsync(WarehouseInputDetailBarcode);
                                                }
                                            }

                                            JSON01 = System.Text.Json.JsonSerializer.Serialize(ListBOM, options);
                                            var TraceabilityDetail = new TraceabilityDetail();
                                            TraceabilityDetail.Active = true;
                                            TraceabilityDetail.CompanyID = BaseParameter.BaseModel.CompanyID;
                                            TraceabilityDetail.ParentID = BaseParameter.BaseModel.ID;
                                            TraceabilityDetail.Code = "FinishGoods";
                                            TraceabilityDetail.ListBOM = JSON01;
                                            var BaseParameterTraceabilityDetail = new BaseParameter<TraceabilityDetail>();
                                            BaseParameterTraceabilityDetail.BaseModel = TraceabilityDetail;
                                            await SaveAsync(BaseParameterTraceabilityDetail);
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
        public virtual async Task<BaseResult<TraceabilityDetailModelTranfer>> GetByParentIDAndActiveToListModelTranferAsync(BaseParameter<TraceabilityDetailModelTranfer> BaseParameter)
        {
            var result = new BaseResult<TraceabilityDetailModelTranfer>();
            result.List = new List<TraceabilityDetailModelTranfer>();
            if (BaseParameter.ParentID > 0)
            {
                var Traceability = await _TraceabilityRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                if (Traceability.ID > 0)
                {
                    var List = await _TraceabilityDetailRepository.GetByParentIDAndActiveToListAsync(BaseParameter.ParentID.Value, true);
                    foreach (var TraceabilityDetail in List)
                    {
                        var TraceabilityDetailModelTranfer = new TraceabilityDetailModelTranfer();
                        TraceabilityDetailModelTranfer.TraceabilityDetail = TraceabilityDetail;
                        switch (TraceabilityDetailModelTranfer.TraceabilityDetail.Code)
                        {
                            case "Material":
                                try
                                {
                                    TraceabilityDetailModelTranfer.ListBOMDetail = JsonConvert.DeserializeObject<List<BOMDetail>>(TraceabilityDetail.ListBOM);
                                    TraceabilityDetailModelTranfer.ListWarehouseInputDetailBarcodeMaterial = JsonConvert.DeserializeObject<List<WarehouseInputDetailBarcodeMaterial>>(TraceabilityDetail.ListProduction);

                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                }
                                break;
                            case "KOMAX":
                                try
                                {
                                    TraceabilityDetailModelTranfer.Listtorderlist = JsonConvert.DeserializeObject<List<torderlist>>(TraceabilityDetail.ListBOM);
                                    TraceabilityDetailModelTranfer.Listtorderinspection = JsonConvert.DeserializeObject<List<torderinspection>>(TraceabilityDetail.ListProduction);
                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                }
                                break;
                            case "LP":
                                try
                                {
                                    TraceabilityDetailModelTranfer.Listtorderlist_lp = JsonConvert.DeserializeObject<List<torderlist_lp>>(TraceabilityDetail.ListBOM);
                                    TraceabilityDetailModelTranfer.Listtorderinspection_lp = JsonConvert.DeserializeObject<List<torderinspection_lp>>(TraceabilityDetail.ListProduction);
                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                }
                                break;
                            case "SPST":
                                try
                                {
                                    TraceabilityDetailModelTranfer.Listtorderlist_spst = JsonConvert.DeserializeObject<List<torderlist_spst>>(TraceabilityDetail.ListBOM);
                                    TraceabilityDetailModelTranfer.Listtorderinspection_spst = JsonConvert.DeserializeObject<List<torderinspection_spst>>(TraceabilityDetail.ListProduction);
                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                }
                                break;
                            case "SW":
                                try
                                {
                                    TraceabilityDetailModelTranfer.Listtorderlist_sw = JsonConvert.DeserializeObject<List<torderlist_sw>>(TraceabilityDetail.ListBOM);
                                    TraceabilityDetailModelTranfer.Listtorderinspection_sw = JsonConvert.DeserializeObject<List<torderinspection_sw>>(TraceabilityDetail.ListProduction);
                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                }
                                break;
                            case "LeadNoSPST":
                                try
                                {
                                    TraceabilityDetailModelTranfer.ListTraceabilityHistory = JsonConvert.DeserializeObject<List<TraceabilityHistory>>(TraceabilityDetail.ListProduction);
                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                }
                                break;
                            case "FinishGoods":
                                try
                                {
                                    TraceabilityDetailModelTranfer.ListBOM = JsonConvert.DeserializeObject<List<BOM>>(TraceabilityDetail.ListBOM);
                                    TraceabilityDetailModelTranfer.ListBOM = ListSort2026(TraceabilityDetailModelTranfer.ListBOM);
                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                }
                                break;
                        }


                        result.List.Add(TraceabilityDetailModelTranfer);
                    }
                }
            }
            return result;
        }
        private List<BOM> ListSort2026(List<BOM> list)
        {
            List<BOM> ListBOMReturn = new List<BOM>();
            var ListBOM = list.Where(o => o.ParentID01 == null).OrderBy(o => o.MaterialCode).ToList();
            ListBOM = ListBOM.OrderByDescending(o => o.IsSPST).ThenBy(o => o.MaterialCode).ToList();
            foreach (var BOM in ListBOM)
            {
                ListBOMReturn.Add(BOM);
                var ListBOM01 = list.Where(o => o.ParentID01 == BOM.ID && o.ParentID02 == null).ToList();
                ListBOM01 = ListBOM01.OrderBy(o => o.MaterialCode).ToList();
                foreach (var BOM01 in ListBOM01)
                {
                    ListBOMReturn.Add(BOM01);
                    var ListBOM02 = list.Where(o => o.ParentID02 == BOM01.ID && o.ParentID03 == null).ToList();
                    ListBOM02 = ListBOM02.OrderBy(o => o.MaterialCode).ToList();
                    foreach (var BOM02 in ListBOM02)
                    {
                        ListBOMReturn.Add(BOM02);
                        var ListBOM03 = list.Where(o => o.ParentID03 == BOM02.ID && o.ParentID04 == null).ToList();
                        ListBOM03 = ListBOM03.OrderBy(o => o.MaterialCode).ToList();
                        foreach (var BOM03 in ListBOM03)
                        {
                            ListBOMReturn.Add(BOM03);
                            var ListBOM04 = list.Where(o => o.ParentID04 == BOM03.ID).ToList();
                            ListBOM04 = ListBOM04.OrderBy(o => o.MaterialCode).ToList();
                            foreach (var BOM04 in ListBOM04)
                            {
                                ListBOMReturn.Add(BOM04);
                            }
                        }
                    }
                }
            }
            return ListBOMReturn;
        }
    }
}

