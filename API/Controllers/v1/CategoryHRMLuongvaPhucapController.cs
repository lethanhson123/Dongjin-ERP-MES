namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CategoryHRMLuongvaPhucapController : BaseController<CategoryHRMLuongvaPhucap, ICategoryHRMLuongvaPhucapService>
    {
        public CategoryHRMLuongvaPhucapController(
            ICategoryHRMLuongvaPhucapService service,
            IWebHostEnvironment webHostEnvironment)
            : base(service, webHostEnvironment)
        {
        }
    }
}
