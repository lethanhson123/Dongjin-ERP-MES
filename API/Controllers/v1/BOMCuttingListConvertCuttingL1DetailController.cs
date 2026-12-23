namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertCuttingL1DetailController : BaseController<BOMCuttingListConvertCuttingL1Detail, IBOMCuttingListConvertCuttingL1DetailService>
    {
        private readonly IBOMCuttingListConvertCuttingL1DetailService _BOMCuttingListConvertCuttingL1DetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertCuttingL1DetailController(IBOMCuttingListConvertCuttingL1DetailService BOMCuttingListConvertCuttingL1DetailService, IWebHostEnvironment WebHostEnvironment) : base(BOMCuttingListConvertCuttingL1DetailService, WebHostEnvironment)
        {
            _BOMCuttingListConvertCuttingL1DetailService = BOMCuttingListConvertCuttingL1DetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}
