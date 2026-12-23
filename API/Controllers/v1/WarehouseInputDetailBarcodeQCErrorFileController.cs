using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class WarehouseInputDetailBarcodeQCErrorFileController : BaseController<WarehouseInputDetailBarcodeQCErrorFile, IWarehouseInputDetailBarcodeQCErrorFileService>
    {
        private readonly IWarehouseInputDetailBarcodeQCErrorFileService _WarehouseInputDetailBarcodeQCErrorFileService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public WarehouseInputDetailBarcodeQCErrorFileController(IWarehouseInputDetailBarcodeQCErrorFileService WarehouseInputDetailBarcodeQCErrorFileService, IWebHostEnvironment WebHostEnvironment) : base(WarehouseInputDetailBarcodeQCErrorFileService, WebHostEnvironment)
        {
            _WarehouseInputDetailBarcodeQCErrorFileService = WarehouseInputDetailBarcodeQCErrorFileService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByWarehouseInputDetailBarcodeIDToListAsync")]
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCErrorFile>> GetByWarehouseInputDetailBarcodeIDToListAsync()
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCErrorFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<WarehouseInputDetailBarcodeQCErrorFile>>(Request.Form["BaseParameter"]);
                result = await _WarehouseInputDetailBarcodeQCErrorFileService.GetByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFilesAsync")]
        public override async Task<BaseResult<WarehouseInputDetailBarcodeQCErrorFile>> SaveAndUploadFilesAsync()
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCErrorFile>();
            result.List = new List<WarehouseInputDetailBarcodeQCErrorFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<WarehouseInputDetailBarcodeQCErrorFile>>(Request.Form["BaseParameter"]);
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
                            BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ParentID + "_" + i + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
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
                                BaseParameter.BaseModel.WarehouseInputDetailBarcodeID = BaseParameter.ID;
                                BaseParameter.BaseModel.ParentID = BaseParameter.ParentID;
                                BaseParameter.BaseModel.Name = file.FileName;
                                BaseParameter.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                BaseParameter.BaseModel.ID = GlobalHelper.InitializationNumber;
                                var ResultSave = await _WarehouseInputDetailBarcodeQCErrorFileService.SaveAsync(BaseParameter);
                                if (ResultSave != null && ResultSave.BaseModel != null)
                                {
                                    result.List.Add(ResultSave.BaseModel);
                                }
                            }
                        }
                    }
                }
                else
                {
                    await _WarehouseInputDetailBarcodeQCErrorFileService.SaveAsync(BaseParameter);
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

