namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertCarModelController : BaseController<BOMCuttingListConvertCarModel, IBOMCuttingListConvertCarModelService>
    {
        private readonly IBOMCuttingListConvertCarModelService _BOMCuttingListConvertCarModelService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertCarModelController(IBOMCuttingListConvertCarModelService BOMCuttingListConvertCarModelService, IWebHostEnvironment WebHostEnvironment) : base(BOMCuttingListConvertCarModelService, WebHostEnvironment)
        {
            _BOMCuttingListConvertCarModelService = BOMCuttingListConvertCarModelService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}