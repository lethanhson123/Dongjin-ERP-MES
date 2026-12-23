namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertWireLengthChangeController : BaseController<BOMCuttingListConvertWireLengthChange, IBOMCuttingListConvertWireLengthChangeService>
    {
        private readonly IBOMCuttingListConvertWireLengthChangeService _BOMCuttingListConvertWireLengthChangeService;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public BOMCuttingListConvertWireLengthChangeController(
            IBOMCuttingListConvertWireLengthChangeService BOMCuttingListConvertWireLengthChangeService,
            IWebHostEnvironment WebHostEnvironment)
            : base(BOMCuttingListConvertWireLengthChangeService, WebHostEnvironment)
        {
            _BOMCuttingListConvertWireLengthChangeService = BOMCuttingListConvertWireLengthChangeService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
