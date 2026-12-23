namespace WiseEyeOn39.API.Controllers.v1
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class BaseController<T, TBaseService> : Controller
        where T : Data.Model.BaseModel
        where TBaseService : Service.Interface.IBaseService<T>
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
        [Route("Add")]
        public virtual BaseResult<T> Add()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.Add(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("AddAsync")]
        public virtual async Task<BaseResult<T>> AddAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.AddAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("Update")]
        public virtual BaseResult<T> Update()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.Update(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("UpdateAsync")]
        public virtual async Task<BaseResult<T>> UpdateAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.UpdateAsync(BaseParameter);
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
        [Route("AddRange")]
        public virtual BaseResult<T> AddRange()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.AddRange(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("AddRangeAsync")]
        public virtual async Task<BaseResult<T>> AddRangeAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.AddRangeAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("UpdateRange")]
        public virtual BaseResult<T> UpdateRange()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = _BaseService.UpdateRange(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("UpdateRangeAsync")]
        public virtual async Task<BaseResult<T>> UpdateRangeAsync()
        {
            var result = new BaseResult<T>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<T>>(Request.Form["BaseParameter"]);
                result = await _BaseService.UpdateRangeAsync(BaseParameter);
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
    }
}
