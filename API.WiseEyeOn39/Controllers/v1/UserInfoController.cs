using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class UserInfoController : BaseController<UserInfo, IUserInfoService>
    {
        private readonly IUserInfoService _UserInfoService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public UserInfoController(IUserInfoService UserInfoService, IWebHostEnvironment WebHostEnvironment) : base(UserInfoService, WebHostEnvironment)
        {
            _UserInfoService = UserInfoService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("RemoveAndUploadFileAsync")]
        public virtual async Task<BaseResult<UserInfo>> RemoveAndUploadFileAsync()
        {
            var result = new BaseResult<UserInfo>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<UserInfo>>(Request.Form["BaseParameter"]);
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files[0];
                    if (file == null || file.Length == 0)
                    {
                    }
                    if (file != null)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);
                        string FileName = BaseParameter.BaseModel.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;

                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                        bool isFolderExists = System.IO.Directory.Exists(folderPath);
                        if (!isFolderExists)
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }
                        var physicalPath = Path.Combine(folderPath, FileName);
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
                                        for (int j = 2; j <= totalRows; j++)
                                        {
                                            UserInfo UserInfo = new UserInfo();
                                            if (workSheet.Cells["A" + j].Value != null)
                                            {
                                                UserInfo.UserEnrollNumber = int.Parse(workSheet.Cells["A" + j].Value.ToString().Trim());
                                            }
                                            if (UserInfo.UserEnrollNumber > 0)
                                            {
                                                BaseParameter<UserInfo> BaseParameterRemove = new BaseParameter<UserInfo>();
                                                BaseParameterRemove.ID = UserInfo.UserEnrollNumber;
                                                await _UserInfoService.RemoveAsync(BaseParameterRemove);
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
    }
}

