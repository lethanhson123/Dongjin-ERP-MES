namespace Service.Implement
{
    public class torderlistService : BaseService<BOM, IBOMRepository>
    , ItorderlistService
    {
        private readonly IBOMRepository _BOMRepository;
        private readonly ItorderlistRepository _torderlistRepository;
        private readonly Itorder_barcodeRepository _torder_barcodeRepository;
        private readonly ITraceabilityHistoryRepository _TraceabilityHistoryRepository;

        public torderlistService(IBOMRepository bOMRepository
            , ItorderlistRepository torderlistRepository
            , Itorder_barcodeRepository torder_barcodeRepository
            , ITraceabilityHistoryRepository traceabilityHistoryRepository



            ) : base(bOMRepository)
        {
            _BOMRepository = bOMRepository;
            _torderlistRepository = torderlistRepository;
            _torder_barcodeRepository = torder_barcodeRepository;
            _TraceabilityHistoryRepository = traceabilityHistoryRepository;
        }
        public virtual async Task<BaseResult<torderlist>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<torderlist> BaseParameter)
        {
            var result = new BaseResult<torderlist>();
            result.List = new List<torderlist>();
            if (BaseParameter.CompanyID > 0)
            {
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    long? ORDER_IDX = 0;
                    if (BaseParameter.SearchString.Contains("$$"))
                    {
                        var torder_barcode = new torder_barcode();
                        switch (BaseParameter.CompanyID)
                        {
                            case 16:
                                torder_barcode = await _torder_barcodeRepository.GetByCondition(o => o.TORDER_BARCODENM == BaseParameter.SearchString).FirstOrDefaultAsync();
                                break;
                            case 17:
                                var Listtorder_barcode = new List<torder_barcode>();
                                string sql = @"select * from torder_barcode where TORDER_BARCODENM=" + BaseParameter.SearchString;
                                DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                                for (int i = 0; i < ds.Tables.Count; i++)
                                {
                                    DataTable dt = ds.Tables[i];
                                    Listtorder_barcode.AddRange(SQLHelper.ToList<torder_barcode>(dt));
                                }
                                if (Listtorder_barcode.Count > 0)
                                {
                                    torder_barcode = Listtorder_barcode[0];
                                }
                                break;
                        }
                        if (torder_barcode == null)
                        {
                            var TraceabilityHistory = await _TraceabilityHistoryRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Barcode == BaseParameter.SearchString).FirstOrDefaultAsync();
                            if (TraceabilityHistory != null)
                            {
                                ORDER_IDX = TraceabilityHistory.ParentID;
                            }
                        }
                        if (torder_barcode != null)
                        {
                            ORDER_IDX = torder_barcode.ORDER_IDX;
                        }
                    }
                    else
                    {
                        try
                        {
                            ORDER_IDX = long.Parse(BaseParameter.SearchString);
                        }
                        catch (Exception ex)
                        {
                            var mes = ex.Message;
                        }
                    }
                    if (ORDER_IDX > 0)
                    {
                        switch (BaseParameter.CompanyID)
                        {
                            case 16:
                                result.List = await _torderlistRepository.GetByCondition(o => o.ORDER_IDX == ORDER_IDX).ToListAsync();
                                break;
                            case 17:
                                string sql = @"select * from torderlist where ORDER_IDX=" + ORDER_IDX;
                                DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                                for (int i = 0; i < ds.Tables.Count; i++)
                                {
                                    DataTable dt = ds.Tables[i];
                                    result.List.AddRange(SQLHelper.ToList<torderlist>(dt));
                                }
                                break;
                        }
                    }
                }
                else
                {
                    BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                    BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;
                    switch (BaseParameter.CompanyID)
                    {
                        case 16:
                            try
                            {
                                result.List = await _torderlistRepository.GetByCondition(o => o.DT != null && o.DT.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DT.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                            }
                            catch (Exception ex)
                            {
                                string mes = ex.Message;
                            }                            
                            break;
                        case 17:
                            string sql = @"select * from torderlist where DT BETWEEN '" + BaseParameter.DateBegin.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + BaseParameter.DateEnd.Value.ToString("yyyy-MM-dd 23:59:59") + "'";
                            DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                            for (int i = 0; i < ds.Tables.Count; i++)
                            {
                                DataTable dt = ds.Tables[i];
                                result.List.AddRange(SQLHelper.ToList<torderlist>(dt));
                            }
                            break;
                    }
                    switch (BaseParameter.Action)
                    {
                        case 1:
                            result.List = result.List.Where(o => o.CONDITION == "Stay").ToList();
                            break;
                        case 2:
                            result.List = result.List.Where(o => o.CONDITION == "Working").ToList();
                            break;
                        case 3:
                            result.List = result.List.Where(o => o.CONDITION == "Complete").ToList();
                            break;
                        case 4:
                            result.List = result.List.Where(o => o.CONDITION == "Close").ToList();
                            break;
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<torderlist>> GetByCompanyID_IDToListAsync(BaseParameter<torderlist> BaseParameter)
        {
            var result = new BaseResult<torderlist>();
            result.List = new List<torderlist>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.ID > 0)
            {
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                switch (BaseParameter.CompanyID)
                {
                    case 16:
                        result.List = await _torderlistRepository.GetByCondition(o => o.ORDER_IDX == BaseParameter.ID).ToListAsync();
                        break;
                    case 17:
                        string sql = @"select * from torderlist where ORDER_IDX=" + BaseParameter.ID;
                        DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            DataTable dt = ds.Tables[i];
                            result.List.AddRange(SQLHelper.ToList<torderlist>(dt));
                        }
                        break;
                }
            }
            return result;
        }
    }
}

