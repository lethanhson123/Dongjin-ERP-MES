namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class TransactionController : Controller
    {
        private readonly string _connectionString;

        public TransactionController(IConfiguration config)
        {
            _connectionString = config["AppSettings:RD_MariaDBConectionString"]
                ?? config["AppSettings:ERP_MariaDBConectionString"]
                ?? "";
        }

        [HttpPost]
        [Route("GetAllToListAsync")]
        public async Task<object> GetAllToListAsync()
        {
            try
            {
                using var conn = new MySqlConnector.MySqlConnection(_connectionString);
                await conn.OpenAsync();

                var sql = @"
                    SELECT t.id, t.date, t.type, t.asset_id, t.giver_user_id, t.receiver_user_id,
                           t.department, t.location_id, t.reason, t.condition_notes,
                           t.generated_document_link, t.email_queued, t.created_at,
                           a.asset_code, a.name AS asset_name
                    FROM EAM_transactions t
                    LEFT JOIN EAM_assets a ON a.ID = t.asset_id
                    ORDER BY t.created_at DESC";

                using var cmd = new MySqlConnector.MySqlCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync();

                var list = new List<object>();
                while (await reader.ReadAsync())
                {
                    list.Add(new
                    {
                        ID = reader.GetInt64("id"),
                        Code = reader.GetInt64("id").ToString(),
                        Name = reader.GetString("type"),
                        TransactionDate = reader.GetString("date"),
                        TransactionType = reader.GetString("type"),
                        AssetCode = reader.IsDBNull(reader.GetOrdinal("asset_code")) ? "" : reader.GetString("asset_code"),
                        AssetName = reader.IsDBNull(reader.GetOrdinal("asset_name")) ? "" : reader.GetString("asset_name"),
                        FromEmployee = reader.IsDBNull(reader.GetOrdinal("giver_user_id")) ? "" : reader.GetString("giver_user_id"),
                        ToEmployee = reader.IsDBNull(reader.GetOrdinal("receiver_user_id")) ? "" : reader.GetString("receiver_user_id"),
                        Department = reader.IsDBNull(reader.GetOrdinal("department")) ? "" : reader.GetString("department"),
                        ToLocation = reader.IsDBNull(reader.GetOrdinal("location_id")) ? "" : reader.GetString("location_id"),
                        ConditionNotes = reader.IsDBNull(reader.GetOrdinal("condition_notes")) ? "" : reader.GetString("condition_notes"),
                        Notes = reader.IsDBNull(reader.GetOrdinal("reason")) ? "" : reader.GetString("reason"),
                        GeneratedDocumentLink = reader.IsDBNull(reader.GetOrdinal("generated_document_link")) ? null : reader.GetString("generated_document_link"),
                        EmailQueued = !reader.IsDBNull(reader.GetOrdinal("email_queued")) && reader.GetBoolean("email_queued"),
                        Active = true,
                        SortOrder = 0
                    });
                }

                return new { StatusCode = 200, List = list };
            }
            catch (Exception ex)
            {
                return new { StatusCode = 500, List = new List<object>(), Message = ex.Message };
            }
        }
    }
}
