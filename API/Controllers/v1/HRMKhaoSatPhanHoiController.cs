using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMKhaoSatPhanHoiController : BaseController<HRMKhaoSatPhanHoi, IHRMKhaoSatPhanHoiService>
    {
        private readonly IHRMKhaoSatPhanHoiService _HRMKhaoSatPhanHoiService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMKhaoSatPhanHoiController(IHRMKhaoSatPhanHoiService HRMKhaoSatPhanHoiService, IWebHostEnvironment WebHostEnvironment) : base(HRMKhaoSatPhanHoiService, WebHostEnvironment)
        {
            _HRMKhaoSatPhanHoiService = HRMKhaoSatPhanHoiService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("SaveAsync")]
        public override async Task<BaseResult<HRMKhaoSatPhanHoi>> SaveAsync()
        {
            var result = new BaseResult<HRMKhaoSatPhanHoi>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMKhaoSatPhanHoi>>(Request.Form["BaseParameter"]);
                result = await _HRMKhaoSatPhanHoiService.SaveAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("SaveListAsync")]
        public override async Task<BaseResult<HRMKhaoSatPhanHoi>> SaveListAsync()
        {
            var result = new BaseResult<HRMKhaoSatPhanHoi>();
            result.List = new List<HRMKhaoSatPhanHoi>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMKhaoSatPhanHoi>>(Request.Form["BaseParameter"]);
                foreach (HRMKhaoSatPhanHoi item in BaseParameter.List)
                {
                    try
                    {
                        BaseParameter.BaseModel = item;
                        await _HRMKhaoSatPhanHoiService.SaveAsync(BaseParameter);
                        result.List.Add(item);
                    }
                    catch (Exception ex)
                    {
                        result.StatusCode = 500;
                        result.Message = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}