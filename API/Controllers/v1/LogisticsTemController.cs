namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class LogisticsTemController : BaseController<LogisticsTem, ILogisticsTemService>
    {
        private readonly ILogisticsTemService _LogisticsTemService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public LogisticsTemController(ILogisticsTemService LogisticsTemService, IWebHostEnvironment WebHostEnvironment) : base(LogisticsTemService, WebHostEnvironment)
        {
            _LogisticsTemService = LogisticsTemService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [Route("GetByDate_SearchStringFilterToListAsync")]
        public virtual async Task<BaseResult<LogisticsTem>> GetByDate_SearchStringFilterToListAsync()
        {
            var result = new BaseResult<LogisticsTem>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<LogisticsTem>>(Request.Form["BaseParameter"]);
                result = await _LogisticsTemService.GetByDate_SearchStringFilterToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<LogisticsTem>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<LogisticsTem>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<LogisticsTem>>(Request.Form["BaseParameter"]);
                BaseParameter.BaseModel = new LogisticsTem();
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
                        FileInfo fileLocation = new FileInfo(physicalPath);
                        if (fileLocation.Length > 0)
                        {
                            using (ExcelPackage package = new ExcelPackage(fileLocation))
                            {
                                if (package.Workbook.Worksheets.Count > 0)
                                {
                                    for (int i = 1; i <= package.Workbook.Worksheets.Count; i++)
                                    {
                                        var SheetName = package.Workbook.Worksheets[i].Name;
                                        ExcelWorksheet workSheet = package.Workbook.Worksheets[i];
                                        if (workSheet != null)
                                        {
                                            int totalRows = workSheet.Dimension.Rows;
                                            for (int j = 2; j <= totalRows; j++)
                                            {
                                                var LogisticsTem = new LogisticsTem();

                                                if (workSheet.Cells["A" + j].Value != null)
                                                {
                                                    LogisticsTem.MaterialName = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                }
                                                if (!string.IsNullOrEmpty(LogisticsTem.MaterialName))
                                                {


                                                    if (workSheet.Cells["B" + j].Value != null)
                                                    {
                                                        LogisticsTem.MaterialCode = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["C" + j].Value != null)
                                                    {
                                                        try
                                                        {
                                                            LogisticsTem.Quantity = decimal.Parse(workSheet.Cells["C" + j].Value.ToString().Trim());
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            string mes = ex.Message;
                                                        }
                                                    }
                                                    if (workSheet.Cells["D" + j].Value != null)
                                                    {
                                                        try
                                                        {
                                                            LogisticsTem.Quantity01 = int.Parse(workSheet.Cells["D" + j].Value.ToString().Trim());
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            string mes = ex.Message;
                                                        }
                                                    }
                                                    if (workSheet.Cells["E" + j].Value != null)
                                                    {
                                                        LogisticsTem.CategoryUnitName = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["F" + j].Value != null)
                                                    {
                                                        LogisticsTem.CategoryLocationName = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                    }
                                                    LogisticsTem.Note = SheetName;
                                                    var BaseParameterLogisticsTem = new BaseParameter<LogisticsTem>();
                                                    BaseParameterLogisticsTem.BaseModel = LogisticsTem;
                                                    await _LogisticsTemService.SaveAsync(BaseParameterLogisticsTem);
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
        [Route("PrintByListAsync")]
        public virtual async Task<BaseResult<LogisticsTem>> PrintByListAsync()
        {
            var result = new BaseResult<LogisticsTem>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<LogisticsTem>>(Request.Form["BaseParameter"]);
                result = await _LogisticsTemService.PrintByListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("RemoveRangeAsync")]
        public virtual async Task<BaseResult<LogisticsTem>> RemoveRangeAsync()
        {
            var result = new BaseResult<LogisticsTem>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<LogisticsTem>>(Request.Form["BaseParameter"]);
                result = await _LogisticsTemService.RemoveRangeAsync(BaseParameter);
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