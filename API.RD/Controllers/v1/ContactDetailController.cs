namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ContactDetailController : BaseController<ContactDetail, IContactDetailService>
    {
        private readonly IContactDetailService _ContactDetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ContactDetailController(IContactDetailService ContactDetailService, IWebHostEnvironment WebHostEnvironment) : base(ContactDetailService, WebHostEnvironment)
        {
            _ContactDetailService = ContactDetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
