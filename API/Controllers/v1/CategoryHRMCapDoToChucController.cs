namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMCapDoToChucController : BaseController<CategoryHRMCapDoToChuc, ICategoryHRMCapDoToChucService>
    {
        public CategoryHRMCapDoToChucController(ICategoryHRMCapDoToChucService service, IWebHostEnvironment webHostEnvironment)
            : base(service, webHostEnvironment)
        {
        }
    }
}
