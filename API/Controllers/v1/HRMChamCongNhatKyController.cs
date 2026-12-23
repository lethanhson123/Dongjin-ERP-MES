namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMChamCongNhatKyController : BaseController<HRMChamCongNhatKy, IHRMChamCongNhatKyService>
    {
        private readonly IHRMChamCongNhatKyService _HRMChamCongNhatKyService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMChamCongNhatKyController(IHRMChamCongNhatKyService HRMChamCongNhatKyService, IWebHostEnvironment WebHostEnvironment) : base(HRMChamCongNhatKyService, WebHostEnvironment)
        {
            _HRMChamCongNhatKyService = HRMChamCongNhatKyService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByMembershipID_DateBegin_DateEndToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByMembershipID_DateBegin_DateEndToListAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByMembershipID_DateBegin_DateEndToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("SaveAsync")]
        public override async Task<BaseResult<HRMChamCongNhatKy>> SaveAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    BaseParameter = new BaseParameter<HRMChamCongNhatKy>();
                }
                var remoteIp = HttpContext.Connection.RemoteIpAddress;
                if (remoteIp != null)
                {
                    BaseParameter.Code = remoteIp.ToString();
                }
                result = await _HRMChamCongNhatKyService.SaveAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> UpdateAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    BaseParameter = new BaseParameter<HRMChamCongNhatKy>();
                }               
                result = await _HRMChamCongNhatKyService.UpdateAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("Save202605Async")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> Save202605Async()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.Save202605Async(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByIDAsync")]
        public override async Task<BaseResult<HRMChamCongNhatKy>> GetByIDAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByIDAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_DateBegin_DateEndToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_DateBegin_DateEndToListAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByCompanyID_DateBegin_DateEndToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_DateBegin_DateEndToExcelAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_DateBegin_DateEndToExcelAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByCompanyID_DateBegin_DateEndToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToExcelAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToExcelAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("Save2026Async")]
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> Save2026Async()
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhatKy>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhatKyService.Save2026Async(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        

    }
}