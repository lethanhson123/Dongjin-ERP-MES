namespace Service.Implement
{
    public class BOMTaktTimeHistoryService : BaseService<BOMTaktTimeHistory, IBOMTaktTimeHistoryRepository>
    , IBOMTaktTimeHistoryService
    {
        private readonly IBOMTaktTimeHistoryRepository _BOMTaktTimeHistoryRepository;
        private readonly IBOMTaktTimeRepository _BOMTaskTimeRepository;
        public BOMTaktTimeHistoryService(IBOMTaktTimeHistoryRepository BOMTaktTimeHistoryRepository
             , IBOMTaktTimeRepository BOMTaskTimeRepository
            ) : base(BOMTaktTimeHistoryRepository)
        {
            _BOMTaktTimeHistoryRepository = BOMTaktTimeHistoryRepository;
            _BOMTaskTimeRepository = BOMTaskTimeRepository;
        }
        public override void Initialization(BOMTaktTimeHistory model)
        {
            BaseInitialization(model);

            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;            
            var BOMTaskTime = _BOMTaskTimeRepository.GetByCondition(o => o.CompanyID == model.CompanyID && o.ParentName == model.ParentName && o.Code == model.Code).FirstOrDefault();
            if (BOMTaskTime != null && BOMTaskTime.ID > 0)
            {
                model.ParentID = BOMTaskTime.ID;
            }
        }
        public virtual async Task<BaseResult<BOMTaktTimeHistory>> CreateAutoAsync(BaseParameter<BOMTaktTimeHistory> BaseParameter)
        {
            var result = new BaseResult<BOMTaktTimeHistory>();
            string sql = "select TaskTimeFA.*, CONCAT(LineList.LineGroup,'-',LineList.LineName,'-',LineList.Family) AS 'CategoryDepartmentName' from TaskTimeFA JOIN LineList ON TaskTimeFA.LineID=LineList.ID ORDER BY TaskTimeFA.CreateDate DESC";
            DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionString, sql);
            DataTable dt = new DataTable();
            for (int i = 0; i < ds.Tables.Count; i++)
            {
                dt = ds.Tables[i];
            }
            foreach (DataRow dr in dt.Rows)
            {
                try
                {    
                    var BOMTaktTimeHistory = new BOMTaktTimeHistory();
                    BOMTaktTimeHistory.ParentName = (string)dr["ECN"];
                    BOMTaktTimeHistory.Code = (string)dr["PartNo"];
                    BOMTaktTimeHistory.CategoryDepartmentName = (string)dr["CategoryDepartmentName"];
                    BOMTaktTimeHistory.Quantity00 = dr["TaskTimeCus"] != DBNull.Value ? (decimal)dr["TaskTimeCus"] : null;
                    BOMTaktTimeHistory.Quantity01 = dr["TaskTimeIE"] != DBNull.Value ? (decimal)dr["TaskTimeIE"] : null;
                    BOMTaktTimeHistory.Quantity02 = dr["TaskTimeIE2"] != DBNull.Value ? (decimal)dr["TaskTimeIE2"] : null;
                    BOMTaktTimeHistory.Quantity03 = dr["TaskTimeIE3"] != DBNull.Value ? (decimal)dr["TaskTimeIE3"] : null;
                    BOMTaktTimeHistory.Quantity04 = dr["TaskTimeIE4"] != DBNull.Value ? (decimal)dr["TaskTimeIE4"] : null;
                    BOMTaktTimeHistory.Active = (bool)dr["Active"];
                    BOMTaktTimeHistory.UpdateDate = (DateTime)dr["CreateDate"];
                    var BaseParameterSave = new BaseParameter<BOMTaktTimeHistory>();
                    BaseParameterSave.BaseModel = BOMTaktTimeHistory;
                    await SaveAsync(BaseParameterSave);
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }

            }
            return result;
        }
    }
}

