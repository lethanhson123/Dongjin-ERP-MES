using Service.Interface;
using Service.Model;

namespace Service.Implement
{
    public sealed class MESMaintenanceHistoryService : IMESMaintenanceHistoryService
    {
        private readonly Context.Context.Context _erpContext;

        public MESMaintenanceHistoryService(Context.Context.Context erpContext)
        {
            _erpContext = erpContext;
        }

        public async Task<MESMaintenanceHistoryResult> GetByAssetAsync(
            long assetId,
            long? companyId,
            DateTime? fromDate,
            DateTime? toDate,
            string? keyword,
            int page,
            int pageSize)
        {
            page = Math.Max(0, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var result = new MESMaintenanceHistoryResult
            {
                AssetID = assetId,
                Page = page,
                PageSize = pageSize
            };

            var asset = await _erpContext.EAMAsset
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.ID == assetId);

            if (asset == null)
            {
                result.StatusCode = 404;
                result.Message = "Không tìm thấy tài sản.";
                return result;
            }

            // Company của user đang đăng nhập là chuẩn để chọn kết nối MES.
            // asset.CompanyID chỉ dùng làm fallback khi user không truyền company.
            var effectiveCompanyId = (companyId.HasValue && companyId.Value > 0)
                ? companyId.Value
                : (asset.CompanyID ?? GlobalHelper.CompanyID ?? 16);

            result.AssetCode = FirstNonEmpty(asset.AssetCode, asset.Code);

            if (string.IsNullOrWhiteSpace(result.AssetCode))
            {
                result.Message = "Tài sản chưa có mã để liên kết với MES.";
                return result;
            }

            var mesConnectionString = GlobalHelper.MESConectionStringByCompanyID(effectiveCompanyId);

            if (string.IsNullOrWhiteSpace(mesConnectionString))
            {
                result.StatusCode = 500;
                result.Message = "Chưa cấu hình kết nối MES cho công ty của tài sản.";
                return result;
            }

            await using var connection = new MySqlConnection(mesConnectionString);
            await connection.OpenAsync();

            var toolShop = await FindToolShopAsync(connection, result.AssetCode);
            if (toolShop == null)
            {
                result.Message = "Không tìm thấy máy tương ứng trong MES.";
                return result;
            }

            result.Matched = true;
            result.ToolShopID = toolShop.Value.ID;
            result.ToolShopCode = toolShop.Value.Code;
            result.ToolShopSubCode = toolShop.Value.SubCode;

            var filters = @"
                FROM MaintenanceHistory mh
                WHERE mh.ToolShopID = @toolShopId
                  AND mh.IsActive = 1
                  AND (@fromDate IS NULL OR (mh.StartDate IS NOT NULL AND mh.StartDate >= @fromDate))
                  AND (@toDateExclusive IS NULL OR (mh.StartDate IS NOT NULL AND mh.StartDate < @toDateExclusive))
                  AND (
                      @keywordPattern = ''
                      OR mh.ToolShopSubCode LIKE @keywordPattern
                      OR mh.CurrentStatus LIKE @keywordPattern
                      OR mh.Reason LIKE @keywordPattern
                      OR mh.Solution LIKE @keywordPattern
                      OR mh.SparePartsUsed LIKE @keywordPattern
                      OR mh.MaintenedBy LIKE @keywordPattern
                      OR mh.Notes LIKE @keywordPattern
                  )";

            await using (var countCommand = new MySqlCommand($"SELECT COUNT(*) {filters}", connection))
            {
                AddFilterParameters(countCommand, toolShop.Value.ID, fromDate, toDate, keyword);
                result.Count = Convert.ToInt32(await countCommand.ExecuteScalarAsync());
            }

            await using (var listCommand = new MySqlCommand($@"
                SELECT mh.ID,
                       mh.ToolShopID,
                       mh.ToolShopSubCode,
                       mh.MaintenanceType,
                       mh.CurrentStatus,
                       mh.Reason,
                       mh.Solution,
                       mh.SparePartsUsed,
                       mh.MaintenedBy,
                       mh.StartDate,
                       mh.EndDate,
                       mh.DurationMinutes,
                       mh.Cost,
                       mh.Notes,
                       mh.CreateDate,
                       mh.CreateUser,
                       mh.UpdateDate,
                       mh.UpdateUser,
                       mh.IsActive
                {filters}
                ORDER BY COALESCE(mh.StartDate, mh.CreateDate) DESC, mh.ID DESC
                LIMIT @pageSize OFFSET @offset", connection))
            {
                AddFilterParameters(listCommand, toolShop.Value.ID, fromDate, toDate, keyword);
                listCommand.Parameters.AddWithValue("@pageSize", pageSize);
                listCommand.Parameters.AddWithValue("@offset", page * pageSize);

                await using var reader = await listCommand.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.List.Add(new MESMaintenanceHistoryDto
                    {
                        ID = reader.GetInt64("ID"),
                        ToolShopID = reader.GetInt64("ToolShopID"),
                        ToolShopSubCode = GetString(reader, "ToolShopSubCode"),
                        MaintenanceType = GetString(reader, "MaintenanceType"),
                        CurrentStatus = GetString(reader, "CurrentStatus"),
                        Reason = GetString(reader, "Reason"),
                        Solution = GetString(reader, "Solution"),
                        SparePartsUsed = GetString(reader, "SparePartsUsed"),
                        MaintenedBy = GetString(reader, "MaintenedBy"),
                        StartDate = GetDateTime(reader, "StartDate"),
                        EndDate = GetDateTime(reader, "EndDate"),
                        DurationMinutes = GetDecimal(reader, "DurationMinutes"),
                        Cost = GetDecimal(reader, "Cost"),
                        Notes = GetString(reader, "Notes"),
                        CreateDate = GetDateTime(reader, "CreateDate"),
                        CreateUser = GetString(reader, "CreateUser"),
                        UpdateDate = GetDateTime(reader, "UpdateDate"),
                        UpdateUser = GetString(reader, "UpdateUser"),
                        IsActive = !reader.IsDBNull(reader.GetOrdinal("IsActive")) && reader.GetBoolean("IsActive")
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// Đếm lịch sử bảo trì MES cho một lô tài sản: mở 1 kết nối MES, ánh xạ
        /// AssetCode → ToolShop, rồi đếm MaintenanceHistory theo từng ToolShopID.
        /// </summary>
        public async Task<MESMaintenanceHistoryCountResult> GetCountsByAssetsAsync(
            IReadOnlyCollection<long> assetIds,
            long? companyId)
        {
            var result = new MESMaintenanceHistoryCountResult();

            var ids = assetIds?.Where(id => id > 0).Distinct().ToList() ?? new List<long>();
            if (ids.Count == 0)
                return result;

            var assets = await _erpContext.EAMAsset
                .AsNoTracking()
                .Where(item => ids.Contains(item.ID))
                .ToListAsync();

            if (assets.Count == 0)
                return result;

            var effectiveCompanyId = (companyId.HasValue && companyId.Value > 0)
                ? companyId.Value
                : (assets.FirstOrDefault(a => a.CompanyID.HasValue)?.CompanyID ?? GlobalHelper.CompanyID ?? 16);

            var mesConnectionString = GlobalHelper.MESConectionStringByCompanyID(effectiveCompanyId);
            if (string.IsNullOrWhiteSpace(mesConnectionString))
            {
                result.StatusCode = 500;
                result.Message = "Chưa cấu hình kết nối MES cho công ty của tài sản.";
                return result;
            }

            // AssetCode (fallback Code) → AssetID
            var codeToAssetIds = new Dictionary<string, List<long>>(StringComparer.OrdinalIgnoreCase);
            foreach (var asset in assets)
            {
                var code = FirstNonEmpty(asset.AssetCode, asset.Code);
                if (string.IsNullOrWhiteSpace(code)) continue;
                var key = code.Trim();
                if (!codeToAssetIds.TryGetValue(key, out var list))
                {
                    list = new List<long>();
                    codeToAssetIds[key] = list;
                }
                list.Add(asset.ID);
            }

            if (codeToAssetIds.Count == 0)
                return result;

            await using var connection = new MySqlConnection(mesConnectionString);
            await connection.OpenAsync();

            // 1) Map code → ToolShopID (một lần cho cả lô)
            var toolShopIdsByCode = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            var codeParameters = codeToAssetIds.Keys.Select((_, index) => $"@code{index}").ToArray();
            await using (var command = new MySqlCommand($@"
                SELECT ID, Code, Sub_Code
                FROM ToolShop
                WHERE (Active = 1 OR Active IS NULL)
                  AND (Code IN ({string.Join(",", codeParameters)}) OR Sub_Code IN ({string.Join(",", codeParameters)}))
                ORDER BY CASE WHEN Code IN ({string.Join(",", codeParameters)}) THEN 0 ELSE 1 END, ID", connection))
            {
                foreach (var (code, index) in codeToAssetIds.Keys.Select((code, index) => (code, index)))
                    command.Parameters.AddWithValue(codeParameters[index], code);
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var id = reader.GetInt64("ID");
                    var code = GetString(reader, "Code");
                    var subCode = GetString(reader, "Sub_Code");
                    if (!string.IsNullOrWhiteSpace(code) && codeToAssetIds.ContainsKey(code.Trim())
                        && !toolShopIdsByCode.ContainsKey(code.Trim()))
                    {
                        toolShopIdsByCode[code.Trim()] = id;
                    }
                    if (!string.IsNullOrWhiteSpace(subCode) && codeToAssetIds.ContainsKey(subCode.Trim())
                        && !toolShopIdsByCode.ContainsKey(subCode.Trim()))
                    {
                        toolShopIdsByCode[subCode.Trim()] = id;
                    }
                }
            }

            if (toolShopIdsByCode.Count == 0)
                return result;

            // 2) Đếm MaintenanceHistory theo ToolShopID
            var countsByToolShopId = new Dictionary<long, int>();
            var toolShopIds = toolShopIdsByCode.Values.Distinct().ToList();
            var toolShopParameters = toolShopIds.Select((_, index) => $"@toolShop{index}").ToArray();
            await using (var command = new MySqlCommand($@"
                SELECT ToolShopID, COUNT(*) AS Total
                FROM MaintenanceHistory
                WHERE IsActive = 1 AND ToolShopID IN ({string.Join(",", toolShopParameters)})
                GROUP BY ToolShopID", connection))
            {
                foreach (var (toolShopId, index) in toolShopIds.Select((id, index) => (id, index)))
                    command.Parameters.AddWithValue(toolShopParameters[index], toolShopId);
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    countsByToolShopId[reader.GetInt64("ToolShopID")] = reader.GetInt32("Total");
                }
            }

            // 3) Gán count về từng asset (một mã có thể khớp nhiều tài sản)
            foreach (var (code, assetIdList) in codeToAssetIds)
            {
                var count = toolShopIdsByCode.TryGetValue(code, out var toolShopId)
                    && countsByToolShopId.TryGetValue(toolShopId, out var toolShopCount)
                        ? toolShopCount
                        : 0;
                foreach (var assetId in assetIdList)
                {
                    result.Counts[assetId] = count;
                }
            }

            // Asset không có mã → count 0
            foreach (var asset in assets)
            {
                if (!result.Counts.ContainsKey(asset.ID))
                    result.Counts[asset.ID] = 0;
            }

            return result;
        }

        private static async Task<(long ID, string? Code, string? SubCode)?> FindToolShopAsync(
            MySqlConnection connection,
            string? assetCode)
        {
            await using var command = new MySqlCommand(@"
                SELECT ID, Code, Sub_Code
                FROM ToolShop
                WHERE (Active = 1 OR Active IS NULL)
                  AND (Code = @assetCode OR Sub_Code = @assetCode)
                ORDER BY CASE WHEN Code = @assetCode THEN 0 ELSE 1 END, ID
                LIMIT 1", connection);
            command.Parameters.AddWithValue("@assetCode", assetCode?.Trim() ?? string.Empty);

            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return (
                reader.GetInt64("ID"),
                GetString(reader, "Code"),
                GetString(reader, "Sub_Code"));
        }

        private static void AddFilterParameters(
            MySqlCommand command,
            long toolShopId,
            DateTime? fromDate,
            DateTime? toDate,
            string? keyword)
        {
            command.Parameters.AddWithValue("@toolShopId", toolShopId);
            command.Parameters.AddWithValue("@fromDate", fromDate.HasValue ? fromDate.Value.Date : DBNull.Value);
            command.Parameters.AddWithValue(
                "@toDateExclusive",
                toDate.HasValue ? toDate.Value.Date.AddDays(1) : DBNull.Value);
            command.Parameters.AddWithValue(
                "@keywordPattern",
                string.IsNullOrWhiteSpace(keyword) ? string.Empty : $"%{keyword.Trim()}%");
        }

        private static string? FirstNonEmpty(params string?[] values)
            => values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

        private static string? GetString(MySqlDataReader reader, string name)
            => reader.IsDBNull(reader.GetOrdinal(name)) ? null : reader.GetString(name);

        private static DateTime? GetDateTime(MySqlDataReader reader, string name)
            => reader.IsDBNull(reader.GetOrdinal(name)) ? null : reader.GetDateTime(name);

        private static decimal? GetDecimal(MySqlDataReader reader, string name)
            => reader.IsDBNull(reader.GetOrdinal(name)) ? null : reader.GetDecimal(name);
    }
}
