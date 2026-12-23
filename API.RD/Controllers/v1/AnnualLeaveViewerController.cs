using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.RD.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class AnnualLeaveViewerController : BaseController<AnnualLeaveDetails, IAnnualLeaveDetailsService>
    {
        private readonly IAnnualLeaveDetailsService _AnnualLeaveDetailsService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public AnnualLeaveViewerController(IAnnualLeaveDetailsService AnnualLeaveDetailsService, IWebHostEnvironment WebHostEnvironment) : base(AnnualLeaveDetailsService, WebHostEnvironment)
        {
            _AnnualLeaveDetailsService = AnnualLeaveDetailsService;
            _WebHostEnvironment = WebHostEnvironment;
        }
    }
}
