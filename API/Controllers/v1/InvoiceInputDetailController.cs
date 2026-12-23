namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class InvoiceInputDetailController : BaseController<InvoiceInputDetail, IInvoiceInputDetailService>
    {
        private readonly IInvoiceInputDetailService _InvoiceInputDetailService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public InvoiceInputDetailController(IInvoiceInputDetailService InvoiceInputDetailService, IWebHostEnvironment WebHostEnvironment) : base(InvoiceInputDetailService, WebHostEnvironment)
        {
            _InvoiceInputDetailService = InvoiceInputDetailService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetStockByCompanyID_MaterialIDToListAsync")]
        public virtual async Task<BaseResult<InvoiceInputDetail>> GetStockByCompanyID_MaterialIDToListAsync()
        {
            var result = new BaseResult<InvoiceInputDetail>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InvoiceInputDetail>>(Request.Form["BaseParameter"]);
                result = await _InvoiceInputDetailService.GetStockByCompanyID_MaterialIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

