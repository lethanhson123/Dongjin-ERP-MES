namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMQuanLyCongViecController : BaseController<HRMQuanLyCongViec, IHRMQuanLyCongViecService>
    {
        private readonly IHRMQuanLyCongViecService _HRMQuanLyCongViecService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMQuanLyCongViecController(IHRMQuanLyCongViecService HRMQuanLyCongViecService, IWebHostEnvironment WebHostEnvironment) : base(HRMQuanLyCongViecService, WebHostEnvironment)
        {
            _HRMQuanLyCongViecService = HRMQuanLyCongViecService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<HRMQuanLyCongViec>> CreateAutoAsync()
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMQuanLyCongViec>>(Request.Form["BaseParameter"]);
                result = await _HRMQuanLyCongViecService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<HRMQuanLyCongViec>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMQuanLyCongViec>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (Request.Form.Files.Count > 0)
                    {
                        var file = Request.Form.Files[0];
                        if (file != null && file.Length > 0)
                        {
                            string fileExtension = Path.GetExtension(file.FileName);
                            var fileName = typeof(HRMQuanLyCongViec).Name + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                            string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, typeof(HRMQuanLyCongViec).Name);
                            bool isFolderExists = System.IO.Directory.Exists(folderPath);
                            if (!isFolderExists)
                            {
                                System.IO.Directory.CreateDirectory(folderPath);
                            }
                            var physicalPath = Path.Combine(folderPath, fileName);
                            using (var stream = new FileStream(physicalPath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                            result = await _HRMQuanLyCongViecService.SaveAndUploadFileAsync(BaseParameter, physicalPath);
                        }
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
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<HRMQuanLyCongViec>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMQuanLyCongViec>>(Request.Form["BaseParameter"]);
                result = await _HRMQuanLyCongViecService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync")]
        public virtual async Task<BaseResult<HRMQuanLyCongViec>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync()
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMQuanLyCongViec>>(Request.Form["BaseParameter"]);
                result = await _HRMQuanLyCongViecService.GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}
