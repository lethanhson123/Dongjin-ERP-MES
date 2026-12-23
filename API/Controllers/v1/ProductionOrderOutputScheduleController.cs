namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ProductionOrderOutputScheduleController : BaseController<ProductionOrderOutputSchedule, IProductionOrderOutputScheduleService>
    {
        private readonly IProductionOrderOutputScheduleService _ProductionOrderOutputScheduleService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ProductionOrderOutputScheduleController(IProductionOrderOutputScheduleService ProductionOrderOutputScheduleService, IWebHostEnvironment WebHostEnvironment) : base(ProductionOrderOutputScheduleService, WebHostEnvironment)
        {
            _ProductionOrderOutputScheduleService = ProductionOrderOutputScheduleService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("ProductionOrderOutputScheduleCreateAutoAsync")]
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> ProductionOrderOutputScheduleCreateAutoAsync()
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            try
            {
                var BaseParameter = new BaseParameter<ProductionOrderOutputSchedule>();
                result = await _ProductionOrderOutputScheduleService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_Date_SearchStringToListAsync")]
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_Date_SearchStringToListAsync()
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ProductionOrderOutputSchedule>>(Request.Form["BaseParameter"]);
                result = await _ProductionOrderOutputScheduleService.GetByCompanyID_Date_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_Begin_End_SearchStringToListAsync")]
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_Begin_End_SearchStringToListAsync()
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ProductionOrderOutputSchedule>>(Request.Form["BaseParameter"]);
                result = await _ProductionOrderOutputScheduleService.GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetPOByCompanyID_Begin_End_SearchStringToListAsync")]
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetPOByCompanyID_Begin_End_SearchStringToListAsync()
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ProductionOrderOutputSchedule>>(Request.Form["BaseParameter"]);
                result = await _ProductionOrderOutputScheduleService.GetPOByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter);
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
        [Route("GetByCompanyID_SearchStringToListAsync")]
        public virtual async Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_SearchStringToListAsync()
        {
            var result = new BaseResult<ProductionOrderOutputSchedule>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ProductionOrderOutputSchedule>>(Request.Form["BaseParameter"]);
                result = await _ProductionOrderOutputScheduleService.GetByCompanyID_SearchStringToListAsync(BaseParameter);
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

