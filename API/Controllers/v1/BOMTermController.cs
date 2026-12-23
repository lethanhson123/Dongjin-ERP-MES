namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMTermController : BaseController<BOMTerm, IBOMTermService>
    {
        private readonly IBOMTermService _BOMTermService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMTermController(IBOMTermService BOMTermService, IWebHostEnvironment WebHostEnvironment) : base(BOMTermService, WebHostEnvironment)
        {
            _BOMTermService = BOMTermService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<BOMTerm>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOMTerm>();
            result.BaseModel = new BOMTerm();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMTerm>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        var Code = GlobalHelper.InitializationDateTimeCode;
                        if (Request.Form.Files.Count > 0)
                        {
                            var file = Request.Form.Files[0];
                            if (file == null || file.Length == 0)
                            {
                            }
                            if (file != null)
                            {
                                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                                bool isFolderExists = System.IO.Directory.Exists(folderPath);
                                if (!isFolderExists)
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-" + BaseParameter.CompanyID + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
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
                                                for (int j = 2; j <= totalRows; j++)
                                                {
                                                    var BOMTerm = new BOMTerm();

                                                    if (workSheet.Cells["A" + j].Value != null)
                                                    {
                                                        BOMTerm.Code = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                    }                                                   
                                                    if (!string.IsNullOrEmpty(BOMTerm.Code))
                                                    {
                                                        if (workSheet.Cells["B" + j].Value != null)
                                                        {
                                                            BOMTerm.Name = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                        }                                                       
                                                        if (workSheet.Cells["C" + j].Value != null)
                                                        {
                                                            try
                                                            {
                                                                BOMTerm.SQ = decimal.Parse(workSheet.Cells["C" + j].Value.ToString().Trim());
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
                                                                BOMTerm.CCH1 = decimal.Parse(workSheet.Cells["D" + j].Value.ToString().Trim());
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                string mes = ex.Message;
                                                            }
                                                        }
                                                        if (workSheet.Cells["E" + j].Value != null)
                                                        {
                                                            try
                                                            {
                                                                BOMTerm.CCW1 = decimal.Parse(workSheet.Cells["E" + j].Value.ToString().Trim());
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                string mes = ex.Message;
                                                            }
                                                        }
                                                        if (workSheet.Cells["F" + j].Value != null)
                                                        {
                                                            try
                                                            {
                                                                BOMTerm.ICH1 = decimal.Parse(workSheet.Cells["F" + j].Value.ToString().Trim());
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                string mes = ex.Message;
                                                            }
                                                        }
                                                        if (workSheet.Cells["G" + j].Value != null)
                                                        {
                                                            try
                                                            {
                                                                BOMTerm.ICW1 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                string mes = ex.Message;
                                                            }
                                                        }
                                                        if (workSheet.Cells["H" + j].Value != null)
                                                        {
                                                            try
                                                            {
                                                                BOMTerm.Strip = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                string mes = ex.Message;
                                                            }
                                                        }                                                       
                                                        BOMTerm.CompanyID = BaseParameter.CompanyID;
                                                        var BaseParameterSave = new BaseParameter<BOMTerm>();
                                                        BaseParameterSave.BaseModel = BOMTerm;
                                                        await _BOMTermService.SaveAsync(BaseParameterSave);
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
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDAndEmptyToListAsync")]
        public override async Task<BaseResult<BOMTerm>> GetByParentIDAndEmptyToListAsync()
        {
            var result = new BaseResult<BOMTerm>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMTerm>>(Request.Form["BaseParameter"]);
                result = await _BOMTermService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

