namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryChuyenLapRapController : BaseController<CategoryChuyenLapRap, ICategoryChuyenLapRapService>
    {
        private readonly ICategoryChuyenLapRapService _CategoryChuyenLapRapService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryChuyenLapRapController(ICategoryChuyenLapRapService CategoryChuyenLapRapService, IWebHostEnvironment WebHostEnvironment) : base(CategoryChuyenLapRapService, WebHostEnvironment)
        {
            _CategoryChuyenLapRapService = CategoryChuyenLapRapService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}