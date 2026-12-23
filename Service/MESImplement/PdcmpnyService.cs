namespace Service.Implement
{
    public class PdcmpnyService : IPdcmpnyService
    {
        public async Task<List<pdcmpny>> GetAllToListAsync()
        {
            var result = new List<pdcmpny>();
            try
            {
                string sql = "SELECT * FROM pdcmpny ORDER BY CMPNY_NM";
                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionString, sql);
                if (ds.Tables.Count > 0)
                {
                    result.AddRange(SQLHelper.ToList<pdcmpny>(ds.Tables[0]));
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        public async Task<pdcmpny?> GetByIDAsync(int cmpnyIdx)
        {
            pdcmpny? result = null;
            try
            {
                string sql = "SELECT * FROM pdcmpny WHERE CMPNY_IDX = " + cmpnyIdx;
                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionString, sql);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    result = SQLHelper.ToList<pdcmpny>(ds.Tables[0]).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        public async Task<List<pdcmpny>> GetBySearchStringToListAsync(string searchString)
        {
            var result = new List<pdcmpny>();
            try
            {
                string sql = "SELECT * FROM pdcmpny WHERE 1=1";
                if (!string.IsNullOrEmpty(searchString))
                {
                    sql += " AND (CMPNY_NM LIKE '%" + searchString + "%' OR CMPNY_NO LIKE '%" + searchString + "%')";
                }
                sql += " ORDER BY CMPNY_NM";
                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionString, sql);
                if (ds.Tables.Count > 0)
                {
                    result.AddRange(SQLHelper.ToList<pdcmpny>(ds.Tables[0]));
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}
