namespace Service.Implement
{
    public class ScrapCuttingService : BaseService<BOM, IBOMRepository>
    , IScrapCuttingService
    {
        private readonly IBOMRepository _BOMRepository;
        private readonly IScrapCuttingRepository _ScrapCuttingRepository;

        public ScrapCuttingService(IBOMRepository bOMRepository, IScrapCuttingRepository ScrapCuttingRepository) : base(bOMRepository)
        {
            _BOMRepository = bOMRepository;
            _ScrapCuttingRepository = ScrapCuttingRepository;
        }
        public virtual async Task<BaseResult<ScrapCutting>> GetByParentIDToListAsync(BaseParameter<ScrapCutting> BaseParameter)
        {
            var result = new BaseResult<ScrapCutting>();
            result.List = new List<ScrapCutting>();
            if (BaseParameter.ParentID > 0 && BaseParameter.CompanyID > 0)
            {
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                switch (BaseParameter.CompanyID)
                {
                    case 16:
                        result.List = await _ScrapCuttingRepository.GetByCondition(o => o.ORDER_IDX == BaseParameter.ParentID).ToListAsync();
                        break;
                    case 17:
                        string sql = @"select * from ScrapCutting where ORDER_IDX=" + BaseParameter.ID;
                        DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            DataTable dt = ds.Tables[i];
                            result.List.AddRange(SQLHelper.ToList<ScrapCutting>(dt));
                        }
                        break;
                }
            }
            return result;
        }
    }
}

