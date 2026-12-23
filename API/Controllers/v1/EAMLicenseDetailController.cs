namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMLicenseDetailController : BaseController<EAMLicenseDetail, IEAMLicenseDetailService>
    {
        private readonly IEAMLicenseDetailService _EAMLicenseDetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public EAMLicenseDetailController(IEAMLicenseDetailService EAMLicenseDetailService, IWebHostEnvironment WebHostEnvironment) : base(EAMLicenseDetailService, WebHostEnvironment)
        {
            _EAMLicenseDetailService = EAMLicenseDetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetAllWithDetails")]
        public virtual async Task<BaseResult<EAMLicenseDetail>> GetAllWithDetails()
        {
            var result = new BaseResult<EAMLicenseDetail>();
            try
            {
                result = await _EAMLicenseDetailService.GetAllWithDetailsAsync();
                if (result.List == null) result.List = new List<EAMLicenseDetail>();
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByAssetIdToListAsync")]
        public virtual async Task<BaseResult<EAMLicenseDetail>> GetByAssetIdToListAsync()
        {
            var result = new BaseResult<EAMLicenseDetail>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMLicenseDetail>>(Request.Form["BaseParameter"]);
                result = await _EAMLicenseDetailService.GetByAssetIDToListAsync(bp);
                if (result.List == null) result.List = new List<EAMLicenseDetail>();
                result.StatusCode = 200;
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
