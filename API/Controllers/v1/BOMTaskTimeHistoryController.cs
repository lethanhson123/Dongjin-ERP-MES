namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMTaktTimeHistoryController : BaseController<BOMTaktTimeHistory, IBOMTaktTimeHistoryService>
    {
        private readonly IBOMTaktTimeHistoryService _BOMTaktTimeHistoryService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMTaktTimeHistoryRepository _BOMTaktTimeHistoryRepository;
        private readonly IBOMRepository _BOMRepository;
        public BOMTaktTimeHistoryController(IBOMTaktTimeHistoryService BOMTaktTimeHistoryService
            , IWebHostEnvironment WebHostEnvironment
            , IBOMTaktTimeHistoryRepository BOMTaktTimeHistoryRepository
            , IBOMRepository BOMRepository
            ) : base(BOMTaktTimeHistoryService, WebHostEnvironment)
        {
            _BOMTaktTimeHistoryService = BOMTaktTimeHistoryService;
            _WebHostEnvironment = WebHostEnvironment;
            _BOMTaktTimeHistoryRepository = BOMTaktTimeHistoryRepository;
            _BOMRepository = BOMRepository;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<BOMTaktTimeHistory>> CreateAutoAsync()
        {
            var result = new BaseResult<BOMTaktTimeHistory>();
            try
            {
                var BaseParameter = new BaseParameter<BOMTaktTimeHistory>();
                result = await _BOMTaktTimeHistoryService.CreateAutoAsync(BaseParameter);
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
        public override async Task<BaseResult<BOMTaktTimeHistory>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOMTaktTimeHistory>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMTaktTimeHistory>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null && BaseParameter.CompanyID > 0)
                {
                    if (Request.Form.Files.Count > 0)
                    {
                        var file = Request.Form.Files[0];
                        if (file == null || file.Length == 0)
                        {
                        }
                        if (file != null)
                        {
                            string controllerName = this.GetType().Name;
                            string fileExtension = Path.GetExtension(file.FileName);
                            if (fileExtension == ".xlsx" || fileExtension == ".xls")
                            {
                                string fileName = controllerName + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                                string physicalPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, controllerName);
                                Directory.CreateDirectory(physicalPath);
                                string filePath = Path.Combine(physicalPath, fileName);
                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                }
                                FileInfo fileLocation = new FileInfo(filePath);
                                if (fileLocation.Length > 0)
                                {
                                    if (fileExtension == ".xlsx" || fileExtension == ".xls")
                                    {
                                        using (ExcelPackage package = new ExcelPackage(fileLocation))
                                        {
                                            if (package.Workbook.Worksheets.Count > 0)
                                            {
                                                if (result.BaseModel != null)
                                                {
                                                    ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                                    if (workSheet != null)
                                                    {
                                                        int totalRows = workSheet.Dimension.Rows;
                                                        var ListBOMTaktTimeHistory = new List<BOMTaktTimeHistory>();
                                                        for (int j = 2; j <= totalRows; j++)
                                                        {
                                                            BOMTaktTimeHistory BOMTaktTimeHistory = new BOMTaktTimeHistory();
                                                            if (workSheet.Cells["A" + j].Value != null)
                                                            {
                                                                BOMTaktTimeHistory.ParentName = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["B" + j].Value != null)
                                                            {
                                                                BOMTaktTimeHistory.Code = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMTaktTimeHistory.ParentName))
                                                            {
                                                                if (!string.IsNullOrEmpty(BOMTaktTimeHistory.Code))
                                                                {
                                                                    if (workSheet.Cells["C" + j].Value != null)
                                                                    {
                                                                        BOMTaktTimeHistory.CategoryDepartmentName = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["D" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTimeHistory.Quantity00 = decimal.Parse(workSheet.Cells["D" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTimeHistory.Quantity01 = decimal.Parse(workSheet.Cells["E" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    if (workSheet.Cells["F" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTimeHistory.Quantity02 = decimal.Parse(workSheet.Cells["F" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    if (workSheet.Cells["G" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTimeHistory.Quantity03 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    if (workSheet.Cells["H" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTimeHistory.Quantity04 = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    if (workSheet.Cells["I" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTimeHistory.Quantity05 = decimal.Parse(workSheet.Cells["I" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    if (workSheet.Cells["J" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTimeHistory.Quantity06 = decimal.Parse(workSheet.Cells["J" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    BOMTaktTimeHistory.UpdateDate = GlobalHelper.InitializationDateTime;
                                                                    BOMTaktTimeHistory.UpdateUserID = BaseParameter.MembershipID;
                                                                    BOMTaktTimeHistory.CompanyID = BaseParameter.CompanyID;
                                                                    BOMTaktTimeHistory.Active = true;
                                                                    ListBOMTaktTimeHistory.Add(BOMTaktTimeHistory);
                                                                }
                                                            }
                                                        }
                                                        var ListBOM = await _BOMRepository.GetByCompanyIDToListAsync(BaseParameter.CompanyID.Value);
                                                        for (int i = 0; i < ListBOMTaktTimeHistory.Count; i++)
                                                        {
                                                            var BOM = ListBOM.Where(o => o.CompanyID == ListBOMTaktTimeHistory[i].CompanyID && o.MaterialCode == ListBOMTaktTimeHistory[i].Code && o.Code == ListBOMTaktTimeHistory[i].ParentName).OrderByDescending(o => o.Date).FirstOrDefault();
                                                            if (BOM != null && BOM.ID > 0)
                                                            {
                                                                ListBOMTaktTimeHistory[i].ParentID = BOM.ID;
                                                                ListBOMTaktTimeHistory[i].Note = BOM.Version;
                                                            }
                                                        }
                                                        await _BOMTaktTimeHistoryRepository.AddRangeAsync(ListBOMTaktTimeHistory);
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
    }
}

