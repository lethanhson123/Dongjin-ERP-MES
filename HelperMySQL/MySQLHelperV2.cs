
namespace HelperMySQL
{
    /// <summary>
    /// Tối ưu truy vấn với Database - Giảm RAM, chống leak memory, hỗ trợ transaction
    /// </summary>
    public static class MySQLHelperV2
    {
        #region Constants & Fields

        private const int MAX_CACHE_SIZE = 500;
        private const int CLEANUP_INTERVAL_MINUTES = 60;
        private const int MAX_BATCH_SIZE = 1000;

        // Cache PropertyInfo theo kiểu T
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _propCache = new();

        // Cache Column → Property mapping (có giới hạn kích thước)
        private static readonly ConcurrentDictionary<string, Dictionary<string, PropertyInfo>> _mappingCache = new();

        // Cache cho stored procedures
        private static readonly ConcurrentDictionary<string, MySqlCommand> _commandCache = new();

        // Timer cleanup cache định kỳ
        private static readonly Timer _cleanupTimer;

        // Lock object cho cleanup
        private static readonly object _cleanupLock = new();

        // Flag để kiểm tra đã khởi tạo cleanup chưa
        private static bool _isCleanupInitialized = false;

        #endregion

        #region Constructor & Cleanup

        static MySQLHelperV2()
        {
            _cleanupTimer = new Timer(CleanupCache, null, TimeSpan.FromMinutes(CLEANUP_INTERVAL_MINUTES), TimeSpan.FromMinutes(CLEANUP_INTERVAL_MINUTES));
            _isCleanupInitialized = true;
        }

        /// <summary>
        /// Cleanup cache định kỳ để tránh memory leak
        /// </summary>
        private static void CleanupCache(object state)
        {
            lock (_cleanupLock)
            {
                try
                {
                    // Giới hạn kích thước mapping cache
                    if (_mappingCache.Count > MAX_CACHE_SIZE)
                    {
                        var itemsToRemove = _mappingCache.Take(_mappingCache.Count - MAX_CACHE_SIZE).ToList();
                        foreach (var item in itemsToRemove)
                        {
                            _mappingCache.TryRemove(item.Key, out _);
                        }
                    }

                    // Giới hạn kích thước property cache
                    if (_propCache.Count > MAX_CACHE_SIZE / 2)
                    {
                        var typesToRemove = _propCache.Take(_propCache.Count - MAX_CACHE_SIZE / 2).ToList();
                        foreach (var item in typesToRemove)
                        {
                            _propCache.TryRemove(item.Key, out _);
                        }
                    }

                    // Clean command cache
                    if (_commandCache.Count > MAX_CACHE_SIZE)
                    {
                        var commandsToRemove = _commandCache.Take(_commandCache.Count - MAX_CACHE_SIZE).ToList();
                        foreach (var item in commandsToRemove)
                        {
                            if (_commandCache.TryRemove(item.Key, out var cmd))
                            {
                                cmd?.Dispose();
                            }
                        }
                    }

                    // Force garbage collection nếu memory quá cao (chỉ trong môi trường development)
#if DEBUG
                    if (GC.GetTotalMemory(false) > 1024 * 1024 * 500) // > 500MB
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
#endif
                }
                catch (Exception ex)
                {
                    // Log lỗi nhưng không throw để tránh crash ứng dụng
                    System.Diagnostics.Debug.WriteLine($"Cache cleanup error: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Xóa toàn bộ cache (gọi khi cần reset)
        /// </summary>
        public static void ClearAllCache()
        {
            lock (_cleanupLock)
            {
                _mappingCache.Clear();
                _propCache.Clear();

                foreach (var cmd in _commandCache.Values)
                {
                    cmd?.Dispose();
                }
                _commandCache.Clear();
            }
        }

        /// <summary>
        /// Lấy thông tin cache hiện tại (cho monitoring)
        /// </summary>
        public static (int MappingCacheSize, int PropCacheSize, int CommandCacheSize, long MemoryUsedMB) GetCacheInfo()
        {
            return (
                _mappingCache.Count,
                _propCache.Count,
                _commandCache.Count,
                GC.GetTotalMemory(false) / 1024 / 1024
            );
        }

        #endregion

        #region ExecuteNonQuery

        /// <summary>
        /// Thực thi câu lệnh không trả về dữ liệu (INSERT, UPDATE, DELETE)
        /// </summary>
        public static async Task<int> ExecuteNonQueryAsync(
            string connectionString,
            string sql,
            params MySqlParameter[] parameters)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL cannot be null or empty", nameof(sql));

            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }

        /// <summary>
        /// Thực thi câu lệnh không trả về dữ liệu với timeout tùy chỉnh
        /// </summary>
        public static async Task<int> ExecuteNonQueryAsync(
            string connectionString,
            string sql,
            int commandTimeout,
            params MySqlParameter[] parameters)
        {
            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(sql, conn)
            {
                CommandTimeout = commandTimeout
            };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }

        #endregion

        #region ExecuteScalar

        /// <summary>
        /// Thực thi câu lệnh và trả về giá trị đầu tiên của cột đầu tiên
        /// </summary>
        public static async Task<T> ExecuteScalarAsync<T>(
            string connectionString,
            string sql,
            params MySqlParameter[] parameters)
        {
            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync();
            object result = await cmd.ExecuteScalarAsync();

            if (result == null || result == DBNull.Value)
                return default!;

            return (T)Convert.ChangeType(result, typeof(T));
        }

        /// <summary>
        /// Thực thi câu lệnh và trả về giá trị với default value nếu null
        /// </summary>
        public static async Task<T> ExecuteScalarOrDefaultAsync<T>(
            string connectionString,
            string sql,
            T defaultValue = default!,
            params MySqlParameter[] parameters)
        {
            try
            {
                var result = await ExecuteScalarAsync<T>(connectionString, sql, parameters);
                return result?.Equals(default(T)) == true ? defaultValue : result;
            }
            catch
            {
                return defaultValue;
            }
        }

        #endregion

        #region QueryToList (Optimized)

        /// <summary>
        /// Truy vấn danh sách dữ liệu - Tối ưu RAM, có cache mapping
        /// </summary>
        public static async Task<List<T>> QueryToListAsync<T>(
            string connectionString,
            string sql,
            params MySqlParameter[] parameters) where T : new()
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL cannot be null or empty", nameof(sql));

            var list = new List<T>();

            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);

            // Lấy cache PropertyInfo
            var props = _propCache.GetOrAdd(typeof(T),
                t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance));

            // Tạo cache key an toàn hơn (tránh SQL injection qua GetHashCode)
            string mapKey = $"{typeof(T).FullName}_{sql.GetHashCode()}_{reader.FieldCount}";

            var map = _mappingCache.GetOrAdd(mapKey, _ => BuildColumnMapping(reader, props));

            while (await reader.ReadAsync())
            {
                var obj = new T();
                MapDataToObject(reader, obj, map);
                list.Add(obj);
            }

            return list;
        }

        /// <summary>
        /// Build column mapping từ database reader
        /// </summary>
        private static Dictionary<string, PropertyInfo> BuildColumnMapping(MySqlDataReader reader, PropertyInfo[] props)
        {
            var map = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string colName = reader.GetName(i);
                var prop = props.FirstOrDefault(p =>
                    p.Name.Equals(colName, StringComparison.OrdinalIgnoreCase));

                if (prop != null && prop.CanWrite)
                    map[colName] = prop;
            }

            return map;
        }

        /// <summary>
        /// Map dữ liệu từ reader vào object
        /// </summary>
        private static void MapDataToObject<T>(MySqlDataReader reader, T obj, Dictionary<string, PropertyInfo> map)
        {
            foreach (var kv in map)
            {
                var value = reader[kv.Key];
                if (value == DBNull.Value) continue;

                var prop = kv.Value;
                var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                try
                {
                    object convertedValue;

                    // Tối ưu conversion cho các kiểu phổ biến
                    if (targetType == typeof(int))
                        convertedValue = Convert.ToInt32(value);
                    else if (targetType == typeof(long))
                        convertedValue = Convert.ToInt64(value);
                    else if (targetType == typeof(decimal))
                        convertedValue = Convert.ToDecimal(value);
                    else if (targetType == typeof(double))
                        convertedValue = Convert.ToDouble(value);
                    else if (targetType == typeof(float))
                        convertedValue = Convert.ToSingle(value);
                    else if (targetType == typeof(bool))
                        convertedValue = Convert.ToBoolean(value);
                    else if (targetType == typeof(DateTime))
                        convertedValue = Convert.ToDateTime(value);
                    else if (targetType == typeof(string))
                        convertedValue = value.ToString();
                    else if (targetType == typeof(Guid))
                        convertedValue = Guid.Parse(value.ToString());
                    else if (targetType.IsEnum)
                        convertedValue = Enum.ToObject(targetType, value);
                    else
                        convertedValue = Convert.ChangeType(value, targetType);

                    prop.SetValue(obj, convertedValue);
                }
                catch (Exception ex)
                {
                    // Log lỗi mapping nhưng không throw để tránh mất dữ liệu
                    System.Diagnostics.Debug.WriteLine($"Error mapping column {kv.Key}: {ex.Message}");
                }
            }
        }

        #endregion

        #region QueryToStream (For Large Data)

        /// <summary>
        /// Stream dữ liệu lớn - Không lưu hết vào RAM, tiết kiệm memory tối đa
        /// </summary>
        public static async IAsyncEnumerable<T> QueryToStreamAsync<T>(
            string connectionString,
            string sql,
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default,
            params MySqlParameter[] parameters) where T : new()
        {
            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync(cancellationToken);

            using var reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection,
                cancellationToken);

            var props = _propCache.GetOrAdd(typeof(T),
                t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance));

            string mapKey = $"{typeof(T).FullName}_{sql.GetHashCode()}_{reader.FieldCount}";
            var map = _mappingCache.GetOrAdd(mapKey, _ => BuildColumnMapping(reader, props));

            while (await reader.ReadAsync(cancellationToken))
            {
                var obj = new T();
                MapDataToObject(reader, obj, map);
                yield return obj;
            }
        }

        /// <summary>
        /// Stream dữ liệu lớn với batch processing
        /// </summary>
        public static async Task ProcessInBatchesAsync<T>(
            string connectionString,
            string sql,
            Func<List<T>, Task> batchProcessor,
            int batchSize = 1000,
            CancellationToken cancellationToken = default,
            params MySqlParameter[] parameters) where T : new()
        {
            if (batchSize > MAX_BATCH_SIZE)
                batchSize = MAX_BATCH_SIZE;

            var batch = new List<T>(batchSize);

            await foreach (var item in QueryToStreamAsync<T>(connectionString, sql, cancellationToken, parameters))
            {
                batch.Add(item);

                if (batch.Count >= batchSize)
                {
                    await batchProcessor(batch);
                    batch.Clear();

                    // Giảm memory pressure sau mỗi batch
                    if (batchSize > 500)
                        await Task.Delay(1, cancellationToken);
                }
            }

            // Xử lý batch cuối
            if (batch.Count > 0)
                await batchProcessor(batch);
        }

        #endregion

        #region QuerySingle

        /// <summary>
        /// Truy vấn 1 dòng dữ liệu duy nhất
        /// </summary>
        public static async Task<T> QuerySingleAsync<T>(
            string connectionString,
            string sql,
            params MySqlParameter[] parameters) where T : new()
        {
            var list = await QueryToListAsync<T>(connectionString, sql, parameters);
            return list.FirstOrDefault()!;
        }

        /// <summary>
        /// Truy vấn 1 dòng hoặc null nếu không có
        /// </summary>
        public static async Task<T?> QuerySingleOrDefaultAsync<T>(
            string connectionString,
            string sql,
            params MySqlParameter[] parameters) where T : new()
        {
            var list = await QueryToListAsync<T>(connectionString, sql, parameters);
            return list.FirstOrDefault();
        }

        #endregion

        #region DataTable

        /// <summary>
        /// Fill DataTable - Warning: DataTable nên được dispose sau khi dùng
        /// </summary>
        public static async Task<DataTable> FillDataTableAsync(
            string connectionString,
            string sql,
            params MySqlParameter[] parameters)
        {
            var dt = new DataTable();

            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection);

            // Load schema
            for (int i = 0; i < reader.FieldCount; i++)
            {
                dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
            }

            // Load data row by row
            var values = new object[reader.FieldCount];
            while (await reader.ReadAsync())
            {
                reader.GetValues(values);
                var row = dt.NewRow();

                for (int i = 0; i < values.Length; i++)
                {
                    row[i] = values[i] ?? DBNull.Value;
                }

                dt.Rows.Add(row);
            }

            return dt;
        }

        /// <summary>
        /// Fill DataTable và tự động dispose
        /// </summary>
        public static async Task<DataTable> FillDataTableAndDisposeAsync(
            string connectionString,
            string sql,
            params MySqlParameter[] parameters)
        {
            using var dt = await FillDataTableAsync(connectionString, sql, parameters);
            var result = dt.Copy();
            return result;
        }

        #endregion

        #region Transaction

        /// <summary>
        /// Thực thi transaction với rollback tự động khi có lỗi
        /// </summary>
        public static async Task<bool> ExecuteTransactionAsync(
            string connectionString,
            List<(string sql, MySqlParameter[] param)> commands)
        {
            if (commands == null || commands.Count == 0)
                return false;

            using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            using var trans = await conn.BeginTransactionAsync();

            try
            {
                foreach (var (sql, param) in commands)
                {
                    using var cmd = new MySqlCommand(sql, conn, trans);

                    if (param != null && param.Length > 0)
                        cmd.Parameters.AddRange(param);

                    await cmd.ExecuteNonQueryAsync();
                }

                await trans.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                System.Diagnostics.Debug.WriteLine($"Transaction failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Thực thi transaction với retry logic
        /// </summary>
        public static async Task<bool> ExecuteTransactionWithRetryAsync(
            string connectionString,
            List<(string sql, MySqlParameter[] param)> commands,
            int maxRetries = 3)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                if (await ExecuteTransactionAsync(connectionString, commands))
                    return true;

                if (i < maxRetries - 1)
                    await Task.Delay(1000 * (i + 1)); // Exponential backoff
            }

            return false;
        }

        #endregion

        #region Bulk Operations

        /// <summary>
        /// Bulk insert dữ liệu (tối ưu cho số lượng lớn)
        /// </summary>
        public static async Task<int> BulkInsertAsync<T>(
            string connectionString,
            string tableName,
            IEnumerable<T> data,
            int batchSize = 1000) where T : class
        {
            if (data == null || !data.Any())
                return 0;

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead)
                .ToList();

            if (!props.Any())
                return 0;

            var columns = string.Join(", ", props.Select(p => p.Name));
            var parameters = string.Join(", ", props.Select((p, i) => $"@p{i}"));
            var sql = $"INSERT INTO {tableName} ({columns}) VALUES ({parameters})";

            var dataList = data.ToList();
            var totalInserted = 0;

            for (int i = 0; i < dataList.Count; i += batchSize)
            {
                var batch = dataList.Skip(i).Take(batchSize);
                var tasks = batch.Select(async item =>
                {
                    var paramList = new List<MySqlParameter>();
                    for (int j = 0; j < props.Count; j++)
                    {
                        var value = props[j].GetValue(item) ?? DBNull.Value;
                        paramList.Add(new MySqlParameter($"@p{j}", value));
                    }
                    return await ExecuteNonQueryAsync(connectionString, sql, paramList.ToArray());
                });

                var results = await Task.WhenAll(tasks);
                totalInserted += results.Sum();
            }

            return totalInserted;
        }

        #endregion

        #region Stored Procedure

        /// <summary>
        /// Thực thi stored procedure
        /// </summary>
        public static async Task<MySqlDataReader> ExecuteStoredProcedureAsync(
            string connectionString,
            string procedureName,
            params MySqlParameter[] parameters)
        {
            var conn = new MySqlConnection(connectionString);
            var cmd = new MySqlCommand(procedureName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync();
            return await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);
        }

        /// <summary>
        /// Thực thi stored procedure và trả về list
        /// </summary>
        public static async Task<List<T>> ExecuteStoredProcedureToListAsync<T>(
            string connectionString,
            string procedureName,
            params MySqlParameter[] parameters) where T : new()
        {
            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(procedureName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);
            return await MapReaderToListAsync<T>(reader);
        }

        private static async Task<List<T>> MapReaderToListAsync<T>(MySqlDataReader reader) where T : new()
        {
            var list = new List<T>();
            var props = _propCache.GetOrAdd(typeof(T),
                t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance));
            var map = BuildColumnMapping(reader, props);

            while (await reader.ReadAsync())
            {
                var obj = new T();
                MapDataToObject(reader, obj, map);
                list.Add(obj);
            }

            return list;
        }

        #endregion

        #region Connection Management

        /// <summary>
        /// Kiểm tra kết nối database
        /// </summary>
        public static async Task<bool> TestConnectionAsync(string connectionString)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy thông tin database
        /// </summary>
        public static async Task<Dictionary<string, string>> GetDatabaseInfoAsync(string connectionString)
        {
            var info = new Dictionary<string, string>();

            try
            {
                var version = await ExecuteScalarAsync<string>(connectionString, "SELECT VERSION()");
                info["Version"] = version;

                var database = await ExecuteScalarAsync<string>(connectionString, "SELECT DATABASE()");
                info["Database"] = database;

                var now = await ExecuteScalarAsync<DateTime>(connectionString, "SELECT NOW()");
                info["CurrentTime"] = now.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                info["Error"] = ex.Message;
            }

            return info;
        }

        #endregion
    }
}