namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertJointTerminalController : BaseController<BOMCuttingListConvertJointTerminal, IBOMCuttingListConvertJointTerminalService>
    {
        private readonly IBOMCuttingListConvertJointTerminalService _BOMCuttingListConvertJointTerminalService;

        public BOMCuttingListConvertJointTerminalController(
            IBOMCuttingListConvertJointTerminalService BOMCuttingListConvertJointTerminalService,
            IWebHostEnvironment WebHostEnvironment)
            : base(BOMCuttingListConvertJointTerminalService, WebHostEnvironment)
        {
            _BOMCuttingListConvertJointTerminalService = BOMCuttingListConvertJointTerminalService;
        }

        [HttpPost]
        [Route("ImportFromExcelAsync")]
        public async Task<BaseResult<BOMCuttingListConvertJointTerminal>> ImportFromExcelAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertJointTerminal>();
            try
            {
                if (Request.Form.Files.Count == 0 || Request.Form.Files[0].Length == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Vui lòng chọn file Excel.";
                    return result;
                }
                var File = Request.Form.Files[0];
                if (!string.Equals(Path.GetExtension(File.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    result.StatusCode = 400;
                    result.Message = "Chỉ hỗ trợ file .xlsx.";
                    return result;
                }
                using var FileStream = File.OpenReadStream();
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertJointTerminal>>(Request.Form["BaseParameter"]);
                result = await _BOMCuttingListConvertJointTerminalService.ImportFromExcelAsync(
                    FileStream, BaseParameter?.MembershipID);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("ExportToExcelAsync")]
        public async Task<BaseResult<BOMCuttingListConvertJointTerminal>> ExportToExcelAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertJointTerminal>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertJointTerminal>>(Request.Form["BaseParameter"]);
                result = await _BOMCuttingListConvertJointTerminalService.ExportToExcelAsync(BaseParameter);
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
