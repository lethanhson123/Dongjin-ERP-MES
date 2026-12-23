namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMTaktTimeController : BaseController<BOMTaktTime, IBOMTaktTimeService>
    {
        private readonly IBOMTaktTimeService _BOMTaktTimeService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMTaktTimeRepository _BOMTaktTimeRepository;
        private readonly IBOMRepository _BOMRepository;
        public BOMTaktTimeController(IBOMTaktTimeService BOMTaktTimeService
            , IWebHostEnvironment WebHostEnvironment
            , IBOMTaktTimeRepository BOMTaktTimeRepository
            , IBOMRepository BOMRepository
            ) : base(BOMTaktTimeService, WebHostEnvironment)
        {
            _BOMTaktTimeService = BOMTaktTimeService;
            _WebHostEnvironment = WebHostEnvironment;
            _BOMTaktTimeRepository = BOMTaktTimeRepository;
            _BOMRepository = BOMRepository;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<BOMTaktTime>> CreateAutoAsync()
        {
            var result = new BaseResult<BOMTaktTime>();
            try
            {
                var BaseParameter = new BaseParameter<BOMTaktTime>();
                result = await _BOMTaktTimeService.CreateAutoAsync(BaseParameter);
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
        public override async Task<BaseResult<BOMTaktTime>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOMTaktTime>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMTaktTime>>(Request.Form["BaseParameter"]);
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
                                                        var ListBOMTaktTime = new List<BOMTaktTime>();
                                                        for (int j = 2; j <= totalRows; j++)
                                                        {
                                                            BOMTaktTime BOMTaktTime = new BOMTaktTime();
                                                            if (workSheet.Cells["A" + j].Value != null)
                                                            {
                                                                BOMTaktTime.ParentName = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["B" + j].Value != null)
                                                            {
                                                                BOMTaktTime.Code = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMTaktTime.ParentName))
                                                            {
                                                                if (!string.IsNullOrEmpty(BOMTaktTime.Code))
                                                                {
                                                                    if (workSheet.Cells["C" + j].Value != null)
                                                                    {
                                                                        BOMTaktTime.Vehicle = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["D" + j].Value != null)
                                                                    {
                                                                        BOMTaktTime.Family = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMTaktTime.Quantity01 = decimal.Parse(workSheet.Cells["E" + j].Value.ToString().Trim());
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
                                                                            BOMTaktTime.Quantity02 = decimal.Parse(workSheet.Cells["F" + j].Value.ToString().Trim());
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
                                                                            BOMTaktTime.Quantity03 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception e)
                                                                        {
                                                                            string mes = e.Message;
                                                                        }
                                                                    }
                                                                    BOMTaktTime.UpdateDate = GlobalHelper.InitializationDateTime;
                                                                    BOMTaktTime.UpdateUserID = BaseParameter.MembershipID;
                                                                    BOMTaktTime.CompanyID = BaseParameter.CompanyID;
                                                                    BOMTaktTime.Active = true;
                                                                    ListBOMTaktTime.Add(BOMTaktTime);
                                                                }
                                                            }
                                                        }
                                                        var ListBOM = await _BOMRepository.GetByCompanyIDToListAsync(BaseParameter.CompanyID.Value);
                                                        for (int i = 0; i < ListBOMTaktTime.Count; i++)
                                                        {
                                                            ListBOMTaktTime[i].Quantity00 = ListBOMTaktTime[i].Quantity01 + ListBOMTaktTime[i].Quantity02 + ListBOMTaktTime[i].Quantity03;
                                                            var BOM = ListBOM.Where(o => o.CompanyID == ListBOMTaktTime[i].CompanyID && o.MaterialCode == ListBOMTaktTime[i].Code && o.Code == ListBOMTaktTime[i].ParentName).OrderByDescending(o => o.Date).FirstOrDefault();
                                                            if (BOM != null && BOM.ID > 0)
                                                            {
                                                                ListBOMTaktTime[i].ParentID = BOM.ID;
                                                                ListBOMTaktTime[i].Note = BOM.Version;
                                                            }
                                                        }
                                                        await _BOMTaktTimeRepository.AddRangeAsync(ListBOMTaktTime);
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

