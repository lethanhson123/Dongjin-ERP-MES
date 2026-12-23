namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryQCErrorController : BaseController<CategoryQCError, ICategoryQCErrorService>
    {
        private readonly ICategoryQCErrorService _CategoryQCErrorService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryQCErrorController(ICategoryQCErrorService CategoryQCErrorService, IWebHostEnvironment WebHostEnvironment) : base(CategoryQCErrorService, WebHostEnvironment)
        {
            _CategoryQCErrorService = CategoryQCErrorService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}

