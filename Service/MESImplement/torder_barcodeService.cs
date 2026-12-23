namespace Service.Implement
{
    public class torder_barcodeService : BaseService<BOM, IBOMRepository>
    , Itorder_barcodeService
    {
        private readonly IBOMRepository _BOMRepository;
        private readonly Itorder_barcodeRepository _torder_barcodeRepository;

        public torder_barcodeService(IBOMRepository bOMRepository, Itorder_barcodeRepository torder_barcodeRepository) : base(bOMRepository)
        {
            _BOMRepository = bOMRepository;
            _torder_barcodeRepository = torder_barcodeRepository;
        }
        public virtual async Task<BaseResult<torder_barcode>> GetByParentIDToListAsync(BaseParameter<torder_barcode> BaseParameter)
        {
            var result = new BaseResult<torder_barcode>();
            result.List = new List<torder_barcode>();
            if (BaseParameter.ParentID > 0 && BaseParameter.CompanyID > 0)
            {
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                switch (BaseParameter.CompanyID)
                {
                    case 16:
                        result.List = await _torder_barcodeRepository.GetByCondition(o => o.ORDER_IDX == BaseParameter.ParentID).ToListAsync();
                        break;
                    case 17:
                        string sql = @"select * from torder_barcode where ORDER_IDX=" + BaseParameter.ID;
                        DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            DataTable dt = ds.Tables[i];
                            result.List.AddRange(SQLHelper.ToList<torder_barcode>(dt));
                        }
                        break;
                }               
            }
            return result;
        }
    }
}

