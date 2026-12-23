namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMChamCongLichSuController : BaseController<HRMChamCongLichSu, IHRMChamCongLichSuService>
    {
        private readonly IHRMChamCongLichSuService _HRMChamCongLichSuService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IHRMMayChamCongRepository _HRMMayChamCongRepository;
        public HRMChamCongLichSuController(IHRMChamCongLichSuService HRMChamCongLichSuService, IWebHostEnvironment WebHostEnvironment
            , IHRMMayChamCongRepository HRMMayChamCongRepository) : base(HRMChamCongLichSuService, WebHostEnvironment)
        {
            _HRMChamCongLichSuService = HRMChamCongLichSuService;
            _WebHostEnvironment = WebHostEnvironment;
            _HRMMayChamCongRepository = HRMMayChamCongRepository;
        }


        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> CreateAutoAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongLichSuService.CreateAutoAsync(BaseParameter);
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
        [Route("SaveByBarcodeAsync")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> SaveByBarcodeAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);              
                result = await _HRMChamCongLichSuService.SaveByBarcodeAsync(BaseParameter);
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
        public virtual async Task<BaseResult<HRMChamCongLichSu>> UpdateAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongLichSuService.UpdateAsync(BaseParameter);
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
        [Route("SaveByUserNameAsync")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> SaveByUserNameAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongLichSuService.SaveByUserNameAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }               
        [HttpPost]
        [Route("GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter is required.";
                    return result;
                }
                result = await _HRMChamCongLichSuService.GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByDateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetByDateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongLichSuService.GetByDateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }


        [HttpPost]
        [Route("GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToSummaryAsync")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToSummaryAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter is required.";
                    return result;
                }
                result = await _HRMChamCongLichSuService.GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToSummaryAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToExcelAsync")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToExcelAsync()
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongLichSuService.GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

