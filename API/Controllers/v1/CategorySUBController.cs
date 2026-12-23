namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategorySUBController : BaseController<CategorySUB, ICategorySUBService>
    {
        private readonly ICategorySUBService _CategorySUBService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategorySUBController(ICategorySUBService CategorySUBService, IWebHostEnvironment WebHostEnvironment) : base(CategorySUBService, WebHostEnvironment)
        {
            _CategorySUBService = CategorySUBService;
            _WebHostEnvironment = WebHostEnvironment;
        }       
    }
}