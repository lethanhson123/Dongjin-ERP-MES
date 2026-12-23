namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ContactDepartmentController : BaseController<ContactDepartment, IContactDepartmentService>
    {
        private readonly IContactDepartmentService _ContactDepartmentService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ContactDepartmentController(IContactDepartmentService ContactDepartmentService, IWebHostEnvironment WebHostEnvironment) : base(ContactDepartmentService, WebHostEnvironment)
        {
            _ContactDepartmentService = ContactDepartmentService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
