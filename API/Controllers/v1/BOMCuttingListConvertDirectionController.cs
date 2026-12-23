namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertDirectionController : BaseController<BOMCuttingListConvertDirection, IBOMCuttingListConvertDirectionService>
    {
        private readonly IBOMCuttingListConvertDirectionService _BOMCuttingListConvertDirectionService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertDirectionController(IBOMCuttingListConvertDirectionService BOMCuttingListConvertDirectionService, IWebHostEnvironment WebHostEnvironment) : base(BOMCuttingListConvertDirectionService, WebHostEnvironment)
        {
            _BOMCuttingListConvertDirectionService = BOMCuttingListConvertDirectionService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}
