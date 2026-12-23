namespace Service.Implement
{
    public class BOMTaktTimeService : BaseService<BOMTaktTime, IBOMTaktTimeRepository>
    , IBOMTaktTimeService
    {
        private readonly IBOMTaktTimeRepository _BOMTaktTimeRepository;
        private readonly IBOMRepository _BOMRepository;
        public BOMTaktTimeService(IBOMTaktTimeRepository BOMTaktTimeRepository
             , IBOMRepository BOMRepository
            ) : base(BOMTaktTimeRepository)
        {
            _BOMTaktTimeRepository = BOMTaktTimeRepository;
            _BOMRepository = BOMRepository;
        }
        public override void Initialization(BOMTaktTime model)
        {
            BaseInitialization(model);

            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.Quantity00 = model.Quantity01 + model.Quantity02 + model.Quantity03;
            var BOM = _BOMRepository.GetByCondition(o => o.CompanyID == model.CompanyID && o.MaterialCode == model.Code && o.Code == model.ParentName).OrderByDescending(o => o.Date).FirstOrDefault();
            if (BOM != null && BOM.ID > 0)
            {
                model.ParentID = BOM.ID;
                model.Note = BOM.Version;
            }
        }
        public virtual async Task<BaseResult<BOMTaktTime>> CreateAutoAsync(BaseParameter<BOMTaktTime> BaseParameter)
        {
            var result = new BaseResult<BOMTaktTime>();
            string sql = "select * from TaskTimeStandard ORDER BY CreateDate DESC";
            DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionString, sql);
            DataTable dt = new DataTable();
            for (int i = 0; i < ds.Tables.Count; i++)
            {
                dt = ds.Tables[i];
            }
            foreach (DataRow dr in dt.Rows)
            {
                var BOMTaktTime = new BOMTaktTime();
                BOMTaktTime.ParentName = (string)dr["ECNNo"];
                BOMTaktTime.Code = (string)dr["PartNo"];
                BOMTaktTime.Vehicle = (string)dr["Vehicle"];
                BOMTaktTime.Family = (string)dr["Family"];
                BOMTaktTime.BOMCount = (int)dr["Lead"];
                BOMTaktTime.Quantity01 = (decimal)dr["CT"];
                BOMTaktTime.Quantity02 = (decimal)dr["LP"];
                BOMTaktTime.Quantity03 = (decimal)dr["FA"];
                BOMTaktTime.UpdateDate = (DateTime)dr["CreateDate"];
                var BaseParameterSave = new BaseParameter<BOMTaktTime>();
                BaseParameterSave.BaseModel = BOMTaktTime;
                await SaveAsync(BaseParameterSave);
            }
            return result;
        }
    }
}

