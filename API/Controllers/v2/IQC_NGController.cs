namespace API.Controllers.v2
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    public class IQC_NGController : BaseController<BOM, IIQC_NGService>
    {
        private readonly IIQC_NGService _IQC_NGService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public IQC_NGController(IIQC_NGService IQC_NGService, IWebHostEnvironment WebHostEnvironment) : base(IQC_NGService, WebHostEnvironment)
        {
            _IQC_NGService = IQC_NGService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByCompanyID_Begin_End_SearchStringToListAsync")]
        public virtual async Task<BaseResult<IQC_NG>> GetByCompanyID_Begin_End_SearchStringToListAsync()
        {
            var result = new BaseResult<IQC_NG>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<IQC_NG>>(Request.Form["BaseParameter"]);
                result = await _IQC_NGService.GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("IQC_NGCreateAutoAsync")]
        public virtual async Task<BaseResult<IQC_NG>> IQC_NGCreateAutoAsync()
        {
            var result = new BaseResult<IQC_NG>();
            try
            {
                var BaseParameter = new BaseParameter<IQC_NG>();
                result = await _IQC_NGService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}