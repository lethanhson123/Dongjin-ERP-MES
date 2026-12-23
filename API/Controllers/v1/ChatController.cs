using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using static QRCoder.PayloadGenerator;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ChatController : BaseController<Chat, IChatService>
    {
        private readonly IChatService _ChatService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public ChatController(IChatService ChatService, IWebHostEnvironment WebHostEnvironment) : base(ChatService, WebHostEnvironment)
        {
            _ChatService = ChatService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFilesAsync")]
        public override async Task<BaseResult<Chat>> SaveAndUploadFilesAsync()
        {
            var result = new BaseResult<Chat>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Chat>>(Request.Form["BaseParameter"]);
                if (Request.Form.Files.Count > 0)
                {
                    for (int i = 0; i < Request.Form.Files.Count; i++)
                    {
                        var file = Request.Form.Files[i];
                        if (file == null || file.Length == 0)
                        {
                        }
                        if (file != null)
                        {
                            string fileExtension = Path.GetExtension(file.FileName);
                            string fileName = Path.GetFileName(file.FileName);
                            BaseParameter.BaseModel.Description = BaseParameter.BaseModel.Description + ";" + fileName;
                            BaseParameter.BaseModel.FileExtension = BaseParameter.BaseModel.FileExtension + ";" + fileExtension;
                            var fileNameSystem = BaseParameter.BaseModel.Code + "_" + GlobalHelper.InitializationDateTimeCode + fileExtension;
                            string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name, BaseParameter.BaseModel.Code);
                            bool isFolderExists = System.IO.Directory.Exists(folderPath);
                            if (!isFolderExists)
                            {
                                System.IO.Directory.CreateDirectory(folderPath);
                            }
                            var physicalPath = Path.Combine(folderPath, fileNameSystem);
                            using (var stream = new FileStream(physicalPath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                                var url = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.Code + "/" + fileNameSystem;
                                BaseParameter.BaseModel.URL = BaseParameter.BaseModel.URL + ";" + url;
                                BaseParameter.BaseModel.FTP = BaseParameter.BaseModel.FTP + ";" + physicalPath;
                            }
                        }
                    }

                }
                result = await _ChatService.SaveAsync(BaseParameter);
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