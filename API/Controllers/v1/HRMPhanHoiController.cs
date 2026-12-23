namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMPhanHoiController : BaseController<HRMPhanHoi, IHRMPhanHoiService>
    {
        private readonly IHRMPhanHoiService _HRMPhanHoiService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMPhanHoiController(IHRMPhanHoiService HRMPhanHoiService, IWebHostEnvironment WebHostEnvironment) : base(HRMPhanHoiService, WebHostEnvironment)
        {
            _HRMPhanHoiService = HRMPhanHoiService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByMembershipID_DateBegin_DateEndToListAsync")]
        public virtual async Task<BaseResult<HRMPhanHoi>> GetByMembershipID_DateBegin_DateEndToListAsync()
        {
            var result = new BaseResult<HRMPhanHoi>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMPhanHoi>>(Request.Form["BaseParameter"]);
                result = await _HRMPhanHoiService.GetByMembershipID_DateBegin_DateEndToListAsync(BaseParameter);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<HRMPhanHoi>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<HRMPhanHoi>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMPhanHoi>>(Request.Form["BaseParameter"]);
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files[0];
                    if (file == null || file.Length == 0)
                    {
                    }
                    if (file != null)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);
                        BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Name))
                        {
                            BaseParameter.BaseModel.FileName = GlobalHelper.SetName(BaseParameter.BaseModel.Name) + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        }
                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                        bool isFolderExists = System.IO.Directory.Exists(folderPath);
                        if (!isFolderExists)
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }
                        var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                            BaseParameter.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                        }
                    }
                }
                result = await _HRMPhanHoiService.SaveAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_Begin_EndToListAsync")]
        public virtual async Task<BaseResult<HRMPhanHoi>> GetByCompanyID_Begin_EndToListAsync()
        {
            var result = new BaseResult<HRMPhanHoi>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMPhanHoi>>(Request.Form["BaseParameter"]);
                result = await _HRMPhanHoiService.GetByCompanyID_Begin_EndToListAsync(BaseParameter);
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