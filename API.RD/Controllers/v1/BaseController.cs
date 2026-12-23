namespace API.Controllers.v1
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class BaseController : Controller
    {
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class BaseController<T, TBaseService> : Controller
        where T : RDData.Model.BaseModel
        where TBaseService : RDService.Interface.IBaseService<T>
    {
        private readonly TBaseService _BaseService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BaseController(TBaseService baseService
            , IWebHostEnvironment WebHostEnvironment)
        {
            _BaseService = baseService;
            _WebHostEnvironment = WebHostEnvironment;
        }
       

        [HttpPost]
        [Route("Save")]
        public virtual BaseResult<T> Save()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.Save(BaseParameter);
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
        public virtual async Task<BaseResult<T>> SaveAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.SaveAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("Copy")]
        public virtual BaseResult<T> Copy()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.Copy(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("CopyAsync")]
        public virtual async Task<BaseResult<T>> CopyAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.CopyAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("Remove")]
        public virtual BaseResult<T> Remove()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.Remove(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("RemoveAsync")]
        public virtual async Task<BaseResult<T>> RemoveAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.RemoveAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByID")]
        public virtual BaseResult<T> GetByID()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.GetByID(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }        
        [HttpPost]
        [Route("GetByIDAsync")]
        public virtual async Task<BaseResult<T>> GetByIDAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.GetByIDAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
       
        [HttpPost]
        [Route("GetAllToList")]
        public virtual BaseResult<T> GetAllToList()
        {
            var result = new BaseResult<T>();
            try
            {
                result = _BaseService.GetAllToList();
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetAllToListAsync")]
        public virtual async Task<BaseResult<T>> GetAllToListAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                result = await _BaseService.GetAllToListAsync();
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByIDToList")]
        public virtual BaseResult<T> GetByIDToList()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.GetByIDToList(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }        
        [HttpPost]
        [Route("GetByIDToListAsync")]
        public virtual async Task<BaseResult<T>> GetByIDToListAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.GetByIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByListIDToList")]
        public virtual BaseResult<T> GetByListIDToList()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.GetByListIDToList(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByListIDToListAsync")]
        public virtual async Task<BaseResult<T>> GetByListIDToListAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.GetByListIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
       
        [HttpPost]
        [Route("GetByPageAndPageSizeToList")]
        public virtual BaseResult<T> GetByPageAndPageSizeToList()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.GetByPageAndPageSizeToList(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByPageAndPageSizeToListAsync")]
        public virtual async Task<BaseResult<T>> GetByPageAndPageSizeToListAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.GetByPageAndPageSizeToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetAllAndEmptyToList")]
        public virtual BaseResult<T> GetAllAndEmptyToList()
        {
            var result = new BaseResult<T>();
            try
            {
                result = _BaseService.GetAllAndEmptyToList();
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetAllAndEmptyToListAsync")]
        public virtual async Task<BaseResult<T>> GetAllAndEmptyToListAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                result = await _BaseService.GetAllAndEmptyToListAsync();
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
      
       

        [HttpPost]
        [Route("SaveList")]
        public virtual BaseResult<T> SaveList()
        {
            var result = new BaseResult<T>();
            result.List = new List<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                foreach (T item in BaseParameter.List)
                {
                    try
                    {
                        BaseParameter.BaseModel = item;
                        _BaseService.Save(BaseParameter);
                        result.List.Add(item);
                    }
                    catch (Exception ex)
                    {
                        result.StatusCode = 500;
                        result.Message = ex.Message;
                    }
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
        [Route("SaveListAsync")]
        public virtual async Task<BaseResult<T>> SaveListAsync()
        {
            var result = new BaseResult<T>();
            result.List = new List<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                foreach (T item in BaseParameter.List)
                {
                    try
                    {
                        BaseParameter.BaseModel = item;
                        await _BaseService.SaveAsync(BaseParameter);
                        result.List.Add(item);
                    }
                    catch (Exception ex)
                    {
                        result.StatusCode = 500;
                        result.Message = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
