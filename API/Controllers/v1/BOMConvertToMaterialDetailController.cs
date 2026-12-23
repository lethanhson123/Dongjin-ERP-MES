namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMConvertToMaterialDetailController : BaseController<BOMConvertToMaterialDetail, IBOMConvertToMaterialDetailService>
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMConvertToMaterialDetailService _BOMConvertToMaterialDetailService;
      
        public BOMConvertToMaterialDetailController(IBOMConvertToMaterialDetailService BOMConvertToMaterialDetailService            
            , IWebHostEnvironment WebHostEnvironment
            

            ) : base(BOMConvertToMaterialDetailService, WebHostEnvironment)
        {
            _BOMConvertToMaterialDetailService = BOMConvertToMaterialDetailService;            
            _WebHostEnvironment = WebHostEnvironment;            
        }
       
    }
}

