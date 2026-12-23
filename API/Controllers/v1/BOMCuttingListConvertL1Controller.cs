namespace API.Controllers.v1
{
    [ApiController]
    // Route cố định vì ApiVersioning tự cắt số '1' khỏi [controller] -> thành BOMCuttingListConvertL (404).
    [Route("api/v{version:apiVersion}/BOMCuttingListConvertL1")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertL1Controller : BaseController<BOMCuttingListConvertL1, IBOMCuttingListConvertL1Service>
    {
        private readonly IBOMCuttingListConvertL1Service _BOMCuttingListConvertL1Service;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertL1Controller(IBOMCuttingListConvertL1Service BOMCuttingListConvertL1Service, IWebHostEnvironment WebHostEnvironment) : base(BOMCuttingListConvertL1Service, WebHostEnvironment)
        {
            _BOMCuttingListConvertL1Service = BOMCuttingListConvertL1Service;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}
