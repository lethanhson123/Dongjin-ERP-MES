namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMMayChamCongController : BaseController<HRMMayChamCong, IHRMMayChamCongService>
    {
        private readonly IHRMMayChamCongService _HRMMayChamCongService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMMayChamCongController(IHRMMayChamCongService HRMMayChamCongService, IWebHostEnvironment WebHostEnvironment) : base(HRMMayChamCongService, WebHostEnvironment)
        {
            _HRMMayChamCongService = HRMMayChamCongService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
