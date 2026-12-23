namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class SupplierController : Controller
    {
        private readonly IPdcmpnyService _pdcmpnyService;

        public SupplierController(IPdcmpnyService pdcmpnyService)
        {
            _pdcmpnyService = pdcmpnyService;
        }

        [HttpPost]
        [Route("GetAllToListAsync")]
        public async Task<IActionResult> GetAllToListAsync()
        {
            try
            {
                var list = await _pdcmpnyService.GetAllToListAsync();
                var suppliers = list.Select(c => new
                {
                    id = c.CMPNY_IDX.ToString(),
                    name = c.CMPNY_NM ?? "",
                    code = c.CMPNY_NO ?? ""
                }).ToList();

                return Json(new { StatusCode = 200, List = suppliers });
            }
            catch (Exception ex)
            {
                return Json(new { StatusCode = 500, Message = ex.Message });
            }
        }
    }
}
