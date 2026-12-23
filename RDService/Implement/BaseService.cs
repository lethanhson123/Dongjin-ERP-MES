namespace RDService.Implement
{
    public class BaseService<T, TRepository> : Interface.IBaseService<T>
        where T : RDData.Model.BaseModel
        where TRepository : RDRepository.Interface.IBaseRepository<T>
    {
        private readonly TRepository _repository;
        public BaseService(TRepository repository)
        {
            _repository = repository;
        }
        public virtual void InitializationSave(T model)
        {
            BaseInitialization(model);
        }
        public virtual void Initialization(T model)
        {
            BaseInitialization(model);
        }
        public virtual void BaseInitialization(T model)
        {
        }
        public virtual T SetModelByModelCheck(T Model, T ModelCheck)
        {
            if (ModelCheck != null)
            {
                if (ModelCheck.Id > 0)
                {
                    Model.Id = ModelCheck.Id;                   
                }
            }
            return Model;
        }
        public virtual BaseResult<T> Save(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            InitializationSave(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.Id > 0)
            {
                result = Update(BaseParameter);
            }
            else
            {
                result = Add(BaseParameter);
            }
            return result;
        }
        public virtual async Task<BaseResult<T>> SaveAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            InitializationSave(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.Id > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }
        public virtual BaseResult<T> Copy(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            long IDOld = BaseParameter.BaseModel.Id;
            BaseParameter.BaseModel.Id = 0;
            result = Add(BaseParameter);
            if (result.BaseModel.Id > 0)
            {
            }
            return result;
        }
        public virtual async Task<BaseResult<T>> CopyAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            long IDOld = BaseParameter.BaseModel.Id;
            BaseParameter.BaseModel.Id = 0;
            result = await AddAsync(BaseParameter);
            if (result.BaseModel.Id > 0)
            {
            }
            return result;
        }
        public virtual BaseResult<T> Add(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            Initialization(BaseParameter.BaseModel);
            result.Count = _repository.Add(BaseParameter.BaseModel);
            result.BaseModel = BaseParameter.BaseModel;
            return result;
        }
        public virtual async Task<BaseResult<T>> AddAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            Initialization(BaseParameter.BaseModel);
            result.Count = await _repository.AddAsync(BaseParameter.BaseModel);
            result.BaseModel = BaseParameter.BaseModel;
            return result;
        }
        public virtual BaseResult<T> Update(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            Initialization(BaseParameter.BaseModel);
            result.Count = _repository.Update(BaseParameter.BaseModel);
            result.BaseModel = BaseParameter.BaseModel;
            return result;
        }
        public virtual async Task<BaseResult<T>> UpdateAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            Initialization(BaseParameter.BaseModel);
            result.Count = await _repository.UpdateAsync(BaseParameter.BaseModel);
            result.BaseModel = BaseParameter.BaseModel;
            return result;
        }
        public virtual BaseResult<T> Remove(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = _repository.Remove(BaseParameter.Id);
            return result;
        }
        public virtual async Task<BaseResult<T>> RemoveAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = await _repository.RemoveAsync(BaseParameter.Id);
            return result;
        }
        public virtual BaseResult<T> AddRange(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = _repository.AddRange(BaseParameter.List);
            result.List = BaseParameter.List;
            return result;
        }
        public virtual async Task<BaseResult<T>> AddRangeAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = await _repository.AddRangeAsync(BaseParameter.List);
            result.List = BaseParameter.List;
            return result;
        }
        public virtual BaseResult<T> UpdateRange(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = _repository.UpdateRange(BaseParameter.List);
            result.List = BaseParameter.List;
            return result;
        }
        public virtual async Task<BaseResult<T>> UpdateRangeAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = await _repository.UpdateRangeAsync(BaseParameter.List);
            result.List = BaseParameter.List;
            return result;
        }
        public virtual BaseResult<T> RemoveRange(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = _repository.RemoveRange(BaseParameter.List);
            return result;
        }
        public virtual async Task<BaseResult<T>> RemoveRangeAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.Count = await _repository.RemoveRangeAsync(BaseParameter.List);
            return result;
        }
        public virtual IQueryable<T> GetByCondition(Expression<Func<T, bool>> whereCondition)
        {
            return _repository.GetByCondition(whereCondition).AsNoTracking();
        }
        public virtual BaseResult<T> GetByID(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.BaseModel = _repository.GetByID(BaseParameter.Id);
            return result;
        }
        public virtual async Task<BaseResult<T>> GetByIDAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.BaseModel = await _repository.GetByIDAsync(BaseParameter.Id);
            return result;
        }
       
        public virtual BaseResult<T> GetAllToList()
        {
            var result = new BaseResult<T>();
            result.List = _repository.GetAllToList();
            return result;
        }
        public virtual async Task<BaseResult<T>> GetAllToListAsync()
        {
            var result = new BaseResult<T>();
            result.List = await _repository.GetAllToListAsync();
            return result;
        }
        public virtual BaseResult<T> GetByIDToList(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.List = _repository.GetByIDToList(BaseParameter.Id);
            return result;
        }
        public virtual async Task<BaseResult<T>> GetByIDToListAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.List = await _repository.GetByIDToListAsync(BaseParameter.Id);
            return result;
        }
        public virtual BaseResult<T> GetByListIDToList(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.List = _repository.GetByListIDToList(BaseParameter.ListID);
            return result;
        }
        public virtual async Task<BaseResult<T>> GetByListIDToListAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.List = await _repository.GetByListIDToListAsync(BaseParameter.ListID);
            return result;
        }        
        public virtual BaseResult<T> GetByPageAndPageSizeToList(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.List = _repository.GetByPageAndPageSizeToList(BaseParameter.Page.Value, BaseParameter.PageSize.Value);
            return result;
        }
        public virtual async Task<BaseResult<T>> GetByPageAndPageSizeToListAsync(BaseParameter<T> BaseParameter)
        {
            var result = new BaseResult<T>();
            result.List = await _repository.GetByPageAndPageSizeToListAsync(BaseParameter.Page.Value, BaseParameter.PageSize.Value);
            return result;
        }
        public virtual BaseResult<T> ExecuteNonQueryByStoredProcedure(string storedProcedureName, params SqlParameter[] parameters)
        {
            var result = new BaseResult<T>();
            result.Message = _repository.ExecuteNonQueryByStoredProcedure(storedProcedureName, parameters);
            return result;
        }
        public virtual async Task<BaseResult<T>> ExecuteNonQueryByStoredProcedureAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            var result = new BaseResult<T>();
            result.Message = await _repository.ExecuteNonQueryByStoredProcedureAsync(storedProcedureName, parameters);
            return result;
        }
        public virtual BaseResult<T> GetByStoredProcedureToList(string storedProcedureName, params SqlParameter[] parameters)
        {
            var result = new BaseResult<T>();
            result.List = _repository.GetByStoredProcedureToList(storedProcedureName, parameters);
            return result;
        }
        public virtual async Task<BaseResult<T>> GetByStoredProcedureToListAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            var result = new BaseResult<T>();
            result.List = await _repository.GetByStoredProcedureToListAsync(storedProcedureName, parameters);
            return result;
        }
        public virtual BaseResult<T> GetAllAndEmptyToList()
        {
            var result = new BaseResult<T>();
            result = GetAllToList();
            T empty = (T)Activator.CreateInstance(typeof(T));
            result.List.Add(empty);
            return result;
        }
        public virtual async Task<BaseResult<T>> GetAllAndEmptyToListAsync()
        {
            var result = new BaseResult<T>();
            result = await GetAllToListAsync();
            T empty = (T)Activator.CreateInstance(typeof(T));
            result.List.Add(empty);
            return result;
        }
       
    }
}
