namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ZaloPhoneController : BaseController<ZaloPhone, IZaloPhoneService>
    {
        private readonly IZaloPhoneService _ZaloPhoneService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IZaloTokenService _ZaloTokenService;
        public ZaloPhoneController(IZaloPhoneService ZaloPhoneService
            , IWebHostEnvironment WebHostEnvironment
            , IZaloTokenService zaloTokenService
            ) : base(ZaloPhoneService, WebHostEnvironment)
        {
            _ZaloPhoneService = ZaloPhoneService;
            _WebHostEnvironment = WebHostEnvironment;
            _ZaloTokenService = zaloTokenService;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<ZaloPhone>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<ZaloPhone>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ZaloPhone>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null && BaseParameter.CompanyID > 0)
                {
                    BaseParameter.BaseModel = new ZaloPhone();
                    if (Request.Form.Files.Count > 0)
                    {
                        var file = Request.Form.Files[0];
                        if (file == null || file.Length == 0)
                        {
                        }
                        if (file != null)
                        {
                            BaseParameter.BaseModel.Display = Path.GetExtension(file.FileName);
                            BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.ID + "_" + BaseParameter.BaseModel.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode0001 + "_" + BaseParameter.BaseModel.Display;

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
                            }

                            FileInfo fileLocation = new FileInfo(physicalPath);
                            if (fileLocation.Length > 0)
                            {
                                using (ExcelPackage package = new ExcelPackage(fileLocation))
                                {
                                    if (package.Workbook.Worksheets.Count > 0)
                                    {
                                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                        if (workSheet != null)
                                        {
                                            int totalRows = workSheet.Dimension.Rows;
                                            BaseParameter.List = new List<ZaloPhone>();
                                            for (int j = 2; j <= totalRows; j++)
                                            {
                                                ZaloPhone ZaloPhone = new ZaloPhone();
                                                ZaloPhone.CompanyID = BaseParameter.CompanyID;
                                                ZaloPhone.Active = true;
                                                ZaloPhone.IsSync = false;
                                                ZaloPhone.DateBegin = GlobalHelper.InitializationDateTime;
                                                if (workSheet.Cells["A" + j].Value != null)
                                                {
                                                    ZaloPhone.Code = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                }
                                                if (!string.IsNullOrEmpty(ZaloPhone.Code) && ZaloPhone.Code.Length > 8)
                                                {
                                                    ZaloPhone.Code = ZaloPhone.Code.Trim();
                                                    ZaloPhone.Code = ZaloPhone.Code.Replace(" ", "");
                                                    ZaloPhone.Code = ZaloPhone.Code.Replace(" ", "");
                                                    ZaloPhone.Code = ZaloPhone.Code.Replace(" ", "");
                                                    ZaloPhone.Code = ZaloPhone.Code.Replace(".", "");
                                                    ZaloPhone.Code = ZaloPhone.Code.Replace(",", "");
                                                    BaseParameter.List.Add(ZaloPhone);
                                                }
                                            }
                                            await _ZaloPhoneService.AddRangeAsync(BaseParameter);
                                            var BaseParameterZaloToken = new BaseParameter<ZaloToken>();
                                            var BaseResultZaloToken = await _ZaloTokenService.GetLatestAsync(BaseParameterZaloToken);
                                            if (BaseResultZaloToken.BaseModel != null && BaseResultZaloToken.BaseModel.ID > 0)
                                            {
                                                foreach (var item in BaseParameter.List)
                                                {
                                                    if (!string.IsNullOrEmpty(item.Code) && item.Active == true)
                                                    {
                                                        ZaloToken ZaloToken = BaseResultZaloToken.BaseModel;
                                                        if (!string.IsNullOrEmpty(ZaloToken.OAAccessToken))
                                                        {
                                                            Helper.Model.ZaloZNSDataRequest ZaloZNSDataRequest = new Helper.Model.ZaloZNSDataRequest();
                                                            if (item.Code.Length == 10)
                                                            {
                                                                ZaloZNSDataRequest.phone = "84" + item.Code.Substring(1);
                                                            }
                                                            if (item.Code.Length == 9)
                                                            {
                                                                ZaloZNSDataRequest.phone = "84" + item.Code;
                                                            }
                                                            if (!string.IsNullOrEmpty(ZaloZNSDataRequest.phone))
                                                            {
                                                                ZaloZNSDataRequest.template_id = GlobalHelper.ZaloTemplateID;
                                                                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                                                                {
                                                                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                                                                    ZaloZNSDataRequest.template_id = BaseParameter.SearchString;
                                                                }
                                                                ZaloZNSDataRequest.tracking_id = GlobalHelper.InitializationGUICode;
                                                                Helper.Model.template_data template_data = new Helper.Model.template_data();
                                                                ZaloZNSDataRequest.template_data = template_data;
                                                                await ZaloHelper.ZNSSendAsync(ZaloToken.OAAccessToken, ZaloZNSDataRequest);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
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
        [Route("GetByCompanyID_DateBegin_DateEndToListAsync")]
        public virtual async Task<BaseResult<ZaloPhone>> GetByCompanyID_DateBegin_DateEndToListAsync()
        {
            var result = new BaseResult<ZaloPhone>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<ZaloPhone>>(Request.Form["BaseParameter"]);
                result = await _ZaloPhoneService.GetByCompanyID_DateBegin_DateEndToListAsync(BaseParameter);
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

