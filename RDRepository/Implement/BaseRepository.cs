namespace RDRepository.Implement
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseModel
    {
        private readonly DbContext _context;

        public BaseRepository(DbContext context)
        {
            _context = context;
        }
        public virtual DbSet<T> DbSet()
        {
            return _context.Set<T>();
        }
        public virtual void Initialization(T model)
        {           
        }
        public virtual int Add(T model)
        {
            int result = 0;
            try
            {
                Initialization(model);
                _context.ChangeTracker.Clear();
                _context.Set<T>().Add(model);
                result = _context.SaveChanges();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual async Task<int> AddAsync(T model)
        {
            int result = 0;
            try
            {
                Initialization(model);
                _context.ChangeTracker.Clear();
                _context.Set<T>().Add(model);
                result = await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual int Update(T model)
        {
            int result = 0;
            try
            {
                var existModel = GetByID(model.Id);
                if (existModel != null)
                {
                    existModel = model;
                    Initialization(existModel);                    
                    _context.ChangeTracker.Clear();
                    _context.Set<T>().Update(existModel);
                }
                result = _context.SaveChanges();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual async Task<int> UpdateAsync(T model)
        {
            int result = 0;
            try
            {
                var existModel = await GetByIDAsync(model.Id);
                if (existModel != null)
                {
                    existModel = model;
                    Initialization(existModel);                    
                    _context.ChangeTracker.Clear();
                    _context.Set<T>().Update(existModel);
                    result = await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual int Remove(long ID)
        {
            int result = 0;
            try
            {
                var existModel = GetByID(ID);
                if (existModel != null)
                {
                    _context.ChangeTracker.Clear();
                    _context.Set<T>().Remove(existModel);
                    result = _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual async Task<int> RemoveAsync(long ID)
        {
            int result = 0;
            try
            {
                var existModel = await GetByIDAsync(ID);
                if (existModel != null)
                {
                    _context.ChangeTracker.Clear();
                    _context.Set<T>().Remove(existModel);
                    result = await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual int AddRange(List<T> list)
        {
            int result = 0;
            try
            {
                if (list.Count > 0)
                {
                    _context.Set<T>().AddRange(list);
                    result = _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual async Task<int> AddRangeAsync(List<T> list)
        {
            int result = 0;
            try
            {
                if (list.Count > 0)
                {
                    _context.Set<T>().AddRange(list);
                    result = await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual int UpdateRange(List<T> list)
        {
            int result = 0;
            try
            {
                if (list.Count > 0)
                {
                    _context.Set<T>().UpdateRange(list);
                    result = _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual async Task<int> UpdateRangeAsync(List<T> list)
        {
            int result = 0;
            try
            {
                if (list.Count > 0)
                {
                    _context.Set<T>().UpdateRange(list);
                    result = await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual int RemoveRange(List<T> list)
        {
            int result = 0;
            try
            {
                if (list.Count > 0)
                {
                    _context.Set<T>().RemoveRange(list);
                    result = _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual async Task<int> RemoveRangeAsync(List<T> list)
        {
            int result = 0;
            try
            {
                if (list.Count > 0)
                {
                    _context.Set<T>().RemoveRange(list);
                    result = await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual IQueryable<T> GetByCondition(Expression<Func<T, bool>> whereCondition)
        {
            var result = _context.Set<T>().AsNoTracking().Where(whereCondition);
            return result;
        }
        public virtual T GetByID(long ID)
        {
            var result = (T)Activator.CreateInstance(typeof(T));
            if (ID > 0)
            {
                result = _context.Set<T>().AsNoTracking().FirstOrDefault(model => model.Id == ID);
                if (result == null)
                {
                    result = (T)Activator.CreateInstance(typeof(T));
                }
            }
            return result;
        }
        public virtual async Task<T> GetByIDAsync(long ID)
        {
            var result = (T)Activator.CreateInstance(typeof(T));
            if (ID > 0)
            {
                result = await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(model => model.Id == ID);
                if (result == null)
                {
                    result = (T)Activator.CreateInstance(typeof(T));
                }
            }
            return result;
        }
      
        public virtual List<T> GetAllToList()
        {
            var result = _context.Set<T>().AsNoTracking().ToList();
            return result ?? new List<T>();
        }
        public virtual async Task<List<T>> GetAllToListAsync()
        {
            var result = await _context.Set<T>().AsNoTracking().ToListAsync();
            return result ?? new List<T>();
        }
        public virtual List<T> GetByIDToList(long ID)
        {
            var result = _context.Set<T>().AsNoTracking().Where(item => item.Id == ID).ToList();
            return result ?? new List<T>();
        }
        public virtual async Task<List<T>> GetByIDToListAsync(long ID)
        {
            var result = await _context.Set<T>().AsNoTracking().Where(item => item.Id == ID).ToListAsync();
            return result ?? new List<T>();
        }
        public virtual List<T> GetByListIDToList(List<long> ListID)
        {
            var result = _context.Set<T>().AsNoTracking().Where(item => ListID.Contains(item.Id)).ToList();
            return result ?? new List<T>();
        }
        public virtual async Task<List<T>> GetByListIDToListAsync(List<long> ListID)
        {
            var result = await _context.Set<T>().AsNoTracking().Where(item => ListID.Contains(item.Id)).ToListAsync();
            return result ?? new List<T>();
        }
        
        public virtual List<T> GetByPageAndPageSizeToList(int page, int pageSize)
        {
            var result = _context.Set<T>().AsNoTracking().Skip(page * pageSize).Take(pageSize).ToList();
            return result;
        }
        public virtual async Task<List<T>> GetByPageAndPageSizeToListAsync(int page, int pageSize)
        {
            var result = await _context.Set<T>().AsNoTracking().Skip(page * pageSize).Take(pageSize).ToListAsync();
            return result;
        }
        public virtual string ExecuteNonQueryByStoredProcedure(string storedProcedureName, params SqlParameter[] parameters)
        {
            var result = GlobalHelper.InitializationString;
            try
            {
                result = SQLHelper.ExecuteNonQuery(_context.Database.GetConnectionString(), storedProcedureName, parameters);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }
            return result;
        }
        public virtual async Task<string> ExecuteNonQueryByStoredProcedureAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            var result = GlobalHelper.InitializationString;
            try
            {
                result = await SQLHelper.ExecuteNonQueryAsync(_context.Database.GetConnectionString(), storedProcedureName, parameters);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }
            return result;
        }
        public virtual List<T> GetByStoredProcedureToList(string storedProcedureName, params SqlParameter[] parameters)
        {
            List<T> result = new List<T>();
            try
            {
                DataSet ds = SQLHelper.FillDataSet(_context.Database.GetConnectionString(), storedProcedureName, parameters);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    result.AddRange(SQLHelper.ToList<T>(dt));
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }
            return result;
        }
        public virtual async Task<List<T>> GetByStoredProcedureToListAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            List<T> result = new List<T>();
            try
            {
                DataSet ds = await SQLHelper.FillDataSetAsync(_context.Database.GetConnectionString(), storedProcedureName, parameters);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    result.AddRange(SQLHelper.ToList<T>(dt));
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }
            return result;
        }
        public virtual List<T> GetByStoredProcedureToList(string ConnectionString, string storedProcedureName, params SqlParameter[] parameters)
        {
            List<T> result = new List<T>();
            try
            {
                DataSet ds = SQLHelper.FillDataSet(ConnectionString, storedProcedureName, parameters);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    result.AddRange(SQLHelper.ToList<T>(dt));
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }
            return result;
        }
        public virtual async Task<List<T>> GetByStoredProcedureToListAsync(string ConnectionString, string storedProcedureName, params SqlParameter[] parameters)
        {
            List<T> result = new List<T>();
            try
            {
                DataSet ds = await SQLHelper.FillDataSetAsync(ConnectionString, storedProcedureName, parameters);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    result.AddRange(SQLHelper.ToList<T>(dt));
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }
            return result;
        }

    }
}
