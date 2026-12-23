namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMChamCongNhaAnController : BaseController<HRMChamCongNhaAn, IHRMChamCongNhaAnService>
    {
        private readonly IHRMChamCongNhaAnService _HRMChamCongNhaAnService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMChamCongNhaAnController(IHRMChamCongNhaAnService HRMChamCongNhaAnService, IWebHostEnvironment WebHostEnvironment) : base(HRMChamCongNhaAnService, WebHostEnvironment)
        {
            _HRMChamCongNhaAnService = HRMChamCongNhaAnService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("SaveByBarcodeAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> SaveByBarcodeAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);  
                result = await _HRMChamCongNhaAnService.SaveByBarcodeAsync(BaseParameter);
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
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> SaveByUserNameAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhaAnService.SaveByUserNameAsync(BaseParameter);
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
        [Route("SaveByUserName20261116Async")]
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> SaveByUserName20261116Async()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhaAnService.SaveByUserName20261116Async(BaseParameter);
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
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> UpdateAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    BaseParameter = new BaseParameter<HRMChamCongNhaAn>();
                }
                result = await _HRMChamCongNhaAnService.UpdateAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetMyHistoryPagedAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetMyHistoryPagedAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            var membershipIdClaim = User.Claims.FirstOrDefault(claim => claim.Type == "ID")?.Value;
            if (!long.TryParse(membershipIdClaim, out var membershipID) || membershipID <= 0)
            {
                result.StatusCode = 401;
                result.Message = "Không xác định được tài khoản đăng nhập.";
                return result;
            }

            var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
            BaseParameter ??= new BaseParameter<HRMChamCongNhaAn>();
            result = await _HRMChamCongNhaAnService.GetMyHistoryPagedAsync(
                membershipID,
                BaseParameter.PageIndex ?? 0,
                BaseParameter.PageSize ?? 10);
            return result;
        }

        [HttpPost]
        [Route("GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhaAnService.GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhaAnService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhaAnService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync")]
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync()
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongNhaAn>>(Request.Form["BaseParameter"]);
                result = await _HRMChamCongNhaAnService.GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter);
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

