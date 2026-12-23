namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMThongKeKPIController : BaseController<HRMThongKeKPI, IHRMThongKeKPIService>
    {
        private readonly IHRMThongKeKPIService _HRMThongKeKPIService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMThongKeKPIController(IHRMThongKeKPIService HRMThongKeKPIService, IWebHostEnvironment WebHostEnvironment) : base(HRMThongKeKPIService, WebHostEnvironment)
        {
            _HRMThongKeKPIService = HRMThongKeKPIService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_SearchStringToListAsync")]
        public virtual async Task<BaseResult<HRMThongKeKPI>> GetByCompanyID_CategoryDepartmentID_SearchStringToListAsync()
        {
            var result = new BaseResult<HRMThongKeKPI>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMThongKeKPI>>(Request.Form["BaseParameter"]);
                result = await _HRMThongKeKPIService.GetByCompanyID_CategoryDepartmentID_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_SearchStringToExcelAsync")]
        public virtual async Task<BaseResult<HRMThongKeKPI>> GetByCompanyID_CategoryDepartmentID_SearchStringToExcelAsync()
        {
            var result = new BaseResult<HRMThongKeKPI>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMThongKeKPI>>(Request.Form["BaseParameter"]);
                result = await _HRMThongKeKPIService.GetByCompanyID_CategoryDepartmentID_SearchStringToExcelAsync(BaseParameter);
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
