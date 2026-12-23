namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMTransactionController : BaseController<EAMTransaction, IEAMTransactionService>
    {
        private readonly IEAMTransactionService _EAMTransactionService;
        private readonly IEAMAssetImageService _EAMAssetImageService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly Context.Context.Context _context;
        public EAMTransactionController(IEAMTransactionService EAMTransactionService, IEAMAssetImageService EAMAssetImageService,
            IWebHostEnvironment WebHostEnvironment, Context.Context.Context context)
            : base(EAMTransactionService, WebHostEnvironment)
        {
            _EAMTransactionService = EAMTransactionService;
            _EAMAssetImageService = EAMAssetImageService;
            _WebHostEnvironment = WebHostEnvironment;
            _context = context;
        }

        [HttpPost]
        [Route("GetAllToListAsync")]
        public override async Task<BaseResult<EAMTransaction>> GetAllToListAsync()
        {
            var result = new BaseResult<EAMTransaction>();
            try
            {
                // Use raw SQL because EAMTransaction model has string? for GiverUserID/ReceiverUserID
                // but DB columns are INT — EF Core can't cast INT→string
                var connStr = _context.Database.GetConnectionString();
                using var conn = new MySqlConnector.MySqlConnection(connStr);
                await conn.OpenAsync();

                var sql = @"
                    SELECT t.ID, t.Code, t.Name, t.Active, t.Type, t.Date, t.AssetID, t.AssetName,
                           t.GiverUserID, t.GiverUserName, t.ReceiverUserID, t.ReceiverUserName,
                           t.Department, t.LocationID, t.LocationName,
                           t.Description, t.Note, t.GeneratedDocumentLink, t.FileName,
                           t.CreateDate, t.UpdateDate, t.CompanyID, t.CompanyName,
                           a.AssetCode
                    FROM EAMTransaction t
                    LEFT JOIN EAMAsset a ON a.ID = t.AssetID
                    WHERE t.Active = 1
                      AND (@CompanyID IS NULL OR @CompanyID <= 0 OR t.CompanyID = @CompanyID)
                    ORDER BY t.CreateDate DESC";

                using var cmd = new MySqlConnector.MySqlCommand(sql, conn);
                // FIX (multi-tenant leak): only return transactions of the logged-in company.
                long? companyId = GlobalHelper.CompanyID;
                try
                {
                    var bp = JsonConvert.DeserializeObject<BaseParameter<EAMTransaction>>(Request?.Form?["BaseParameter"]);
                    if (bp?.CompanyID != null && bp.CompanyID > 0) companyId = bp.CompanyID;
                }
                catch { /* body missing/opaque -> fall back to configured CompanyID */ }
                var companyIdParam = cmd.CreateParameter();
                companyIdParam.ParameterName = "@CompanyID";
                companyIdParam.Value = (object?)companyId ?? DBNull.Value;
                cmd.Parameters.Add(companyIdParam);
                using var reader = await cmd.ExecuteReaderAsync();

                var list = new List<EAMTransaction>();
                while (await reader.ReadAsync())
                {
                    var tx = new EAMTransaction
                    {
                        ID = reader.GetInt32("ID"),
                        Code = reader.IsDBNull(reader.GetOrdinal("Code")) ? null : reader.GetString("Code"),
                        Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString("Name"),
                        Active = true,
                        Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? null : reader.GetString("Type"),
                        Date = reader.IsDBNull(reader.GetOrdinal("Date")) ? null : reader.GetDateTime("Date"),
                        AssetID = reader.IsDBNull(reader.GetOrdinal("AssetID")) ? (long?)null : (long?)reader.GetInt32("AssetID"),
                        AssetName = reader.IsDBNull(reader.GetOrdinal("AssetName")) ? null : reader.GetString("AssetName"),
                        GiverUserID = reader.IsDBNull(reader.GetOrdinal("GiverUserID")) ? null : reader.GetString("GiverUserID"),
                        GiverUserName = reader.IsDBNull(reader.GetOrdinal("GiverUserName")) ? null : reader.GetString("GiverUserName"),
                        ReceiverUserID = reader.IsDBNull(reader.GetOrdinal("ReceiverUserID")) ? null : reader.GetString("ReceiverUserID"),
                        ReceiverUserName = reader.IsDBNull(reader.GetOrdinal("ReceiverUserName")) ? null : reader.GetString("ReceiverUserName"),
                        Department = reader.IsDBNull(reader.GetOrdinal("Department")) ? null : reader.GetString("Department"),
                        LocationID = reader.IsDBNull(reader.GetOrdinal("LocationID")) ? (long?)null : (long?)reader.GetInt32("LocationID"),
                        LocationName = reader.IsDBNull(reader.GetOrdinal("LocationName")) ? null : reader.GetString("LocationName"),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString("Description"),
                        Note = reader.IsDBNull(reader.GetOrdinal("Note")) ? null : reader.GetString("Note"),
                        GeneratedDocumentLink = reader.IsDBNull(reader.GetOrdinal("GeneratedDocumentLink")) ? null : reader.GetString("GeneratedDocumentLink"),
                        FileName = reader.IsDBNull(reader.GetOrdinal("FileName")) ? null : reader.GetString("FileName"),
                        CreateDate = reader.IsDBNull(reader.GetOrdinal("CreateDate")) ? null : reader.GetDateTime("CreateDate"),
                        UpdateDate = reader.IsDBNull(reader.GetOrdinal("UpdateDate")) ? null : reader.GetDateTime("UpdateDate"),
                        CompanyID = reader.IsDBNull(reader.GetOrdinal("CompanyID")) ? null : reader.GetInt32("CompanyID"),
                        CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader.GetString("CompanyName"),
                    };

                    // Use AssetCode as AssetName if AssetName is empty
                    if (string.IsNullOrEmpty(tx.AssetName))
                    {
                        var assetCode = reader.IsDBNull(reader.GetOrdinal("AssetCode")) ? null : reader.GetString("AssetCode");
                        tx.AssetName = assetCode;
                    }

                    list.Add(tx);
                }

                // Employee names from ContactPerson via raw SQL
                var empIds = new List<string>();
                empIds.AddRange(list.Where(t => !string.IsNullOrEmpty(t.GiverUserID)).Select(t => t.GiverUserID!));
                empIds.AddRange(list.Where(t => !string.IsNullOrEmpty(t.ReceiverUserID)).Select(t => t.ReceiverUserID!));
                empIds = empIds.Distinct().ToList();

                var empNames = new Dictionary<string, string>();
                try
                {
                    empNames = GetEmployeeNamesByCodes(empIds);
                }
                catch { /* ignore employee name lookup errors */ }

                foreach (var tx in list)
                {
                    if (!string.IsNullOrEmpty(tx.GiverUserID))
                    {
                        if (empNames.ContainsKey(tx.GiverUserID)) tx.GiverUserName = empNames[tx.GiverUserID];
                    }
                    if (!string.IsNullOrEmpty(tx.ReceiverUserID))
                    {
                        if (empNames.ContainsKey(tx.ReceiverUserID)) tx.ReceiverUserName = empNames[tx.ReceiverUserID];
                    }
                }

                result.List = list;
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetPaged")]
        public virtual async Task<BaseResult<EAMTransaction>> GetPaged()
        {
            var result = new BaseResult<EAMTransaction>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMTransaction>>(Request.Form["BaseParameter"]);
                if (bp == null) bp = new BaseParameter<EAMTransaction>();

                // Build base query
                var query = _context.EAMTransaction.Where(t => t.Active == true);

                // Search filter
                if (!string.IsNullOrEmpty(bp.SearchString))
                {
                    var search = bp.SearchString.ToLower();
                    query = query.Where(t =>
                        (t.AssetName != null && t.AssetName.ToLower().Contains(search)) ||
                        (t.GiverUserName != null && t.GiverUserName.ToLower().Contains(search)) ||
                        (t.ReceiverUserName != null && t.ReceiverUserName.ToLower().Contains(search)) ||
                        (t.Description != null && t.Description.ToLower().Contains(search)) ||
                        (t.Department != null && t.Department.ToLower().Contains(search)) ||
                        (t.LocationName != null && t.LocationName.ToLower().Contains(search))
                    );
                }

                // Type filter
                if (!string.IsNullOrEmpty(bp.BaseModel.Type))
                {
                    var type = bp.BaseModel.Type.ToLower();
                    query = query.Where(t => t.Type != null && t.Type.ToLower() == type);
                }

                // Department filter — resolve via ContactPerson → ContactDetail → ContactDepartment
                if (!string.IsNullOrEmpty(bp.BaseModel.Department))
                {
                    var deptCode = bp.BaseModel.Department;
                    var empCodes = GetEmployeeCodesByDepartmentCode(deptCode);
                    if (empCodes.Count > 0)
                    {
                        var matchedIds = query
                            .Where(t => t.GiverUserID != null || t.ReceiverUserID != null)
                            .Select(t => new { t.ID, Giver = t.GiverUserID, Receiver = t.ReceiverUserID })
                            .AsEnumerable()
                            .Where(t => empCodes.Contains(t.Giver!) || empCodes.Contains(t.Receiver!))
                            .Select(t => t.ID)
                            .ToList();
                        query = query.Where(t => matchedIds.Contains(t.ID));
                    }
                    else
                    {
                        query = query.Where(t => false);
                    }
                }

                // Location filter — Angular sends lookup item ID
                if (!string.IsNullOrEmpty(bp.BaseModel.LocationName) && int.TryParse(bp.BaseModel.LocationName, out var locId))
                {
                    var locName = _context.EAMLookupItem
                        .Where(li => li.ID == locId && li.Category == "location")
                        .Select(li => li.Name)
                        .FirstOrDefault();
                    if (!string.IsNullOrEmpty(locName))
                        query = query.Where(t => t.LocationName == locName);
                    else
                        query = query.Where(t => false);
                }

                // Count
                result.Count = query.Count();

                // Page
                var page = bp.Page ?? 0;
                var pageSize = bp.PageSize ?? 10;
                var list = query.OrderByDescending(t => t.CreateDate)
                    .Skip(page * pageSize).Take(pageSize).ToList();

                // Enrich with employee names via Service
                var empIds = new HashSet<string>();
                foreach (var t in list)
                {
                    if (!string.IsNullOrEmpty(t.GiverUserID)) empIds.Add(t.GiverUserID);
                    if (!string.IsNullOrEmpty(t.ReceiverUserID)) empIds.Add(t.ReceiverUserID);
                }
                var empNames = new Dictionary<string, string>();
                if (empIds.Count > 0)
                {
                    var codes = empIds.ToList();
                    empNames = GetEmployeeNamesByCodes(codes);
                }
                foreach (var t in list)
                {
                    if (!string.IsNullOrEmpty(t.GiverUserID) && empNames.ContainsKey(t.GiverUserID))
                        t.GiverUserName = empNames[t.GiverUserID];
                    if (!string.IsNullOrEmpty(t.ReceiverUserID) && empNames.ContainsKey(t.ReceiverUserID))
                        t.ReceiverUserName = empNames[t.ReceiverUserID];
                }

                result.List = list;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetFilteredKpi")]
        public virtual object GetFilteredKpi()
        {
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMTransaction>>(Request.Form["BaseParameter"]);
                if (bp == null) bp = new BaseParameter<EAMTransaction>();

                // Reuse GetPaged logic for filtering (without pagination)
                var tempResult = GetPagedPagedInternal(bp);
                var all = tempResult;

                return new
                {
                    StatusCode = 200,
                    TotalTransactions = all.Count,
                    Allocations = all.Count(t => (t.Type ?? "").ToLower() == "allocation"),
                    Revocations = all.Count(t => (t.Type ?? "").ToLower() == "revocation"),
                    Intakes = all.Count(t => (t.Type ?? "").ToLower() == "intake"),
                    Maintenance = all.Count(t => (t.Type ?? "").ToLower() == "maintenance"),
                };
            }
            catch (Exception ex)
            {
                return new { StatusCode = 500, Message = ex.Message };
            }
        }

        private List<EAMTransaction> GetPagedPagedInternal(BaseParameter<EAMTransaction> bp)
        {
            var query = _context.EAMTransaction.Where(t => t.Active == true);

            if (!string.IsNullOrEmpty(bp.SearchString))
            {
                var search = bp.SearchString.ToLower();
                query = query.Where(t =>
                    (t.AssetName != null && t.AssetName.ToLower().Contains(search)) ||
                    (t.GiverUserName != null && t.GiverUserName.ToLower().Contains(search)) ||
                    (t.ReceiverUserName != null && t.ReceiverUserName.ToLower().Contains(search)) ||
                    (t.Description != null && t.Description.ToLower().Contains(search)) ||
                    (t.Department != null && t.Department.ToLower().Contains(search)) ||
                    (t.LocationName != null && t.LocationName.ToLower().Contains(search))
                );
            }

            if (!string.IsNullOrEmpty(bp.BaseModel.Type))
            {
                var type = bp.BaseModel.Type.ToLower();
                query = query.Where(t => t.Type != null && t.Type.ToLower() == type);
            }

            if (!string.IsNullOrEmpty(bp.BaseModel.Department))
            {
                var deptCode = bp.BaseModel.Department;
                var empCodes = GetEmployeeCodesByDepartmentCode(deptCode);
                if (empCodes.Count > 0)
                {
                    var matchedIds = query
                        .Where(t => t.GiverUserID != null || t.ReceiverUserID != null)
                        .Select(t => new { t.ID, Giver = t.GiverUserID, Receiver = t.ReceiverUserID })
                        .AsEnumerable()
                        .Where(t => empCodes.Contains(t.Giver!) || empCodes.Contains(t.Receiver!))
                        .Select(t => t.ID)
                        .ToList();
                    query = query.Where(t => matchedIds.Contains(t.ID));
                }
                else
                {
                    query = query.Where(t => false);
                }
            }

            if (!string.IsNullOrEmpty(bp.BaseModel.LocationName) && int.TryParse(bp.BaseModel.LocationName, out var locId))
            {
                var locName = _context.EAMLookupItem
                    .Where(li => li.ID == locId && li.Category == "location")
                    .Select(li => li.Name)
                    .FirstOrDefault();
                if (!string.IsNullOrEmpty(locName))
                    query = query.Where(t => t.LocationName == locName);
                else
                    query = query.Where(t => false);
            }

            return query.OrderByDescending(t => t.CreateDate).ToList();
        }

        [HttpPost]
        [Route("CreateAllocation")]
        [RequestSizeLimit(50 * 1024 * 1024)]
        public virtual async Task<BaseResult<EAMTransaction>> CreateAllocation()
        {
            var result = new BaseResult<EAMTransaction>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMTransaction>>(Request.Form["BaseParameter"]);
                result = await _EAMTransactionService.CreateAllocationAsync(BaseParameter);
                if (result.StatusCode == 200 && result.BaseModel != null && result.BaseModel.ID > 0
                    && Request.Form.Files.Count > 0)
                {
                    await SaveTransactionPhotosAsync(result.BaseModel, "TxAlloc", result.BaseModel.AssetID);
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("CreateRevocation")]
        [RequestSizeLimit(50 * 1024 * 1024)]
        public virtual async Task<BaseResult<EAMTransaction>> CreateRevocation()
        {
            var result = new BaseResult<EAMTransaction>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMTransaction>>(Request.Form["BaseParameter"]);
                result = await _EAMTransactionService.CreateRevocationAsync(BaseParameter);
                if (result.StatusCode == 200 && result.BaseModel != null && result.BaseModel.ID > 0
                    && Request.Form.Files.Count > 0)
                {
                    await SaveTransactionPhotosAsync(result.BaseModel, "TxRev", result.BaseModel.AssetID);
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("SaveAsync")]
        [RequestSizeLimit(50 * 1024 * 1024)]
        public override async Task<BaseResult<EAMTransaction>> SaveAsync()
        {
            var result = await base.SaveAsync();
            try
            {
                // Attach uploaded photos (e.g. intake) to the transaction so they show in the asset timeline
                if (result.BaseModel != null && result.BaseModel.ID > 0 && Request.Form.Files.Count > 0)
                {
                    await SaveTransactionPhotosAsync(result.BaseModel, "Tx", result.BaseModel.AssetID);
                }
            }
            catch { /* photo attach failure should not break the save */ }
            return result;
        }

        /// <summary>
        /// Save uploaded photos to wwwroot/Upload/EAMTransaction and store URLs (semicolon-joined) in tx.FileName
        /// </summary>
        private async Task SaveTransactionPhotosAsync(EAMTransaction tx, string filePrefix, long? assetId)
        {
            if (tx == null || Request.Form.Files.Count == 0) return;
            var folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, "Upload", "EAMTransaction");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileUrls = new List<string>();
            for (int i = 0; i < Request.Form.Files.Count; i++)
            {
                var file = Request.Form.Files[i];
                if (file != null && file.Length > 0)
                {
                    string ext = Path.GetExtension(file.FileName);
                    string fileName = $"{filePrefix}_{tx.ID}_{GlobalHelper.InitializationDateTimeCode0001}_{i}{ext}";
                    string physicalPath = Path.Combine(folderPath, fileName);
                    await using (var stream = new FileStream(physicalPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    var fileUrl = GetPublicSiteUrl() + "/Upload/EAMTransaction/" + fileName;
                    fileUrls.Add(fileUrl);
                    if (assetId != null && assetId > 0)
                    {
                        await _EAMAssetImageService.AddAsync(new BaseParameter<EAMAssetImage> { BaseModel = new EAMAssetImage
                        {
                            AssetID = assetId,
                            AssetName = tx.AssetName,
                            TransactionID = tx.ID,
                            FileName = fileUrl,
                            Name = file.FileName,
                            Code = fileName,
                            Active = true,
                            SortOrder = i + 1,
                            CreateDate = DateTime.Now,
                            UpdateDate = DateTime.Now
                        }});
                    }
                }
            }
            if (fileUrls.Count > 0)
            {
                tx.FileName = string.IsNullOrEmpty(tx.FileName)
                    ? string.Join(";", fileUrls)
                    : tx.FileName + ";" + string.Join(";", fileUrls);
                await _EAMTransactionService.UpdateAsync(new BaseParameter<EAMTransaction> { BaseModel = tx });
            }
        }

        private string GetPublicSiteUrl()
        {
            var configuredUrl = GlobalHelper.URLSite?.TrimEnd('/');
            var requestHost = $"{Request.Scheme}://{Request.Host}".TrimEnd('/');
            if (string.IsNullOrWhiteSpace(configuredUrl)
                || (configuredUrl.Contains("localhost", StringComparison.OrdinalIgnoreCase)
                    && !Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    && !Request.Host.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase)))
            {
                return requestHost;
            }
            return configuredUrl;
        }

        private Dictionary<string, string> GetEmployeeNamesByCodes(List<string> codes)
        {
            var result = new Dictionary<string, string>();
            if (codes == null || codes.Count == 0) return result;
            try
            {
                var inClause = string.Join("','", codes.Select(c => c.Replace("'", "''")));
                string sql = "SELECT EmployeeCode, FullName FROM ContactPerson WHERE EmployeeCode IN ('" + inClause + "')";
                DataSet ds = MySQLHelper.FillDataSetBySQL(GlobalHelper.RD_MariaDBConectionString, sql);
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        var code = row["EmployeeCode"]?.ToString();
                        var name = row["FullName"]?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(code))
                            result[code] = name;
                    }
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        private List<string> GetEmployeeCodesByDepartmentCode(string deptCode)
        {
            var result = new List<string>();
            try
            {
                string sql = @"SELECT DISTINCT cp.EmployeeCode
                    FROM ContactPerson cp
                    INNER JOIN ContactDetail cd ON cp.Id = cd.ContactPersonId
                    INNER JOIN ContactDepartment cdp ON cd.ContactDepartmentId = cdp.Id
                    WHERE cdp.Code = '" + deptCode + "'";
                DataSet ds = MySQLHelper.FillDataSetBySQL(GlobalHelper.RD_MariaDBConectionString, sql);
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        var code = row["EmployeeCode"]?.ToString();
                        if (!string.IsNullOrEmpty(code))
                            result.Add(code);
                    }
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
