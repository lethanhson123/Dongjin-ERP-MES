namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMNhanSuKeHoachCaLamViecController : BaseController<HRMNhanSuKeHoachCaLamViec, IHRMNhanSuKeHoachCaLamViecService>
    {
        private readonly IHRMNhanSuKeHoachCaLamViecService _HRMNhanSuKeHoachCaLamViecService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IHRMNhanSuKeHoachCaLamViecRepository _HRMNhanSuKeHoachCaLamViecRepository;
        private readonly ICategoryChuyenLapRapRepository _CategoryChuyenLapRapRepository;
        private readonly ICategoryProcedureRepository _CategoryProcedureRepository;
        private readonly ICategoryProcessRepository _CategoryProcessRepository;
        private readonly ICategorySUBRepository _CategorySUBRepository;
        public HRMNhanSuKeHoachCaLamViecController(IHRMNhanSuKeHoachCaLamViecService HRMNhanSuKeHoachCaLamViecService
            , IWebHostEnvironment WebHostEnvironment
            , IHRMNhanSuKeHoachCaLamViecRepository HRMNhanSuKeHoachCaLamViecRepository
            , ICategoryChuyenLapRapRepository categoryChuyenLapRapRepository
            , ICategoryProcedureRepository categoryProcedureRepository
            , ICategoryProcessRepository categoryProcessRepository
            , ICategorySUBRepository categorySubRepository

            ) : base(HRMNhanSuKeHoachCaLamViecService, WebHostEnvironment)
        {
            _HRMNhanSuKeHoachCaLamViecService = HRMNhanSuKeHoachCaLamViecService;
            _WebHostEnvironment = WebHostEnvironment;
            _HRMNhanSuKeHoachCaLamViecRepository = HRMNhanSuKeHoachCaLamViecRepository;
            _CategoryChuyenLapRapRepository = categoryChuyenLapRapRepository;
            _CategoryProcedureRepository = categoryProcedureRepository;
            _CategoryProcessRepository = categoryProcessRepository;
            _CategorySUBRepository = categorySubRepository;
        }
        [HttpPost]
        [Route("SaveListAsync")]
        public override async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> SaveListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.SaveListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_DateToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCompanyID_DateToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByCompanyID_DateToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCategoryDepartmentID_ActionToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCategoryDepartmentID_ActionToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByCategoryDepartmentID_ActionToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_ActionToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCompanyID_ActionToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByCompanyID_ActionToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByID_ActionToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByID_ActionToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByID_ActionToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByTEST01ToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST01ToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByTEST01ToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByTEST02ToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST02ToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByTEST02ToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByTEST03ToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST03ToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByTEST03ToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByTEST04ToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST04ToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByTEST04ToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByTEST05ToListAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST05ToListAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByTEST05ToListAsync(BaseParameter);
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
        public override async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    BaseParameter.CompanyID = BaseParameter.CompanyID ?? 16;
                    BaseParameter.Action = BaseParameter.Action ?? 1;
                    BaseParameter.BaseModel = new HRMNhanSuKeHoachCaLamViec();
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
                                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                        if (workSheet != null)
                                        {
                                            int totalRows = workSheet.Dimension.Rows;
                                            var ListCategoryChuyenLapRap = await _CategoryChuyenLapRapRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                            var ListCategoryProcedure = await _CategoryProcedureRepository.GetAllToListAsync();
                                            var ListCategoryProcess = await _CategoryProcessRepository.GetAllToListAsync();
                                            var ListHRMNhanSuKeHoachCaLamViec = new List<HRMNhanSuKeHoachCaLamViec>();
                                            for (int i = 1; i <= totalRows; i++)
                                            {
                                                var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
                                                if (workSheet.Cells["A" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapName = workSheet.Cells["A" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["B" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.Display = workSheet.Cells["B" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["C" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.CategoryProcessName = workSheet.Cells["C" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["D" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity01 = decimal.Parse(workSheet.Cells["D" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["E" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity02 = decimal.Parse(workSheet.Cells["E" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["F" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity03 = decimal.Parse(workSheet.Cells["F" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["G" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity04 = decimal.Parse(workSheet.Cells["G" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["H" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity05 = decimal.Parse(workSheet.Cells["H" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["I" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity14 = decimal.Parse(workSheet.Cells["I" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["J" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity15 = decimal.Parse(workSheet.Cells["J" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }

                                                if (HRMNhanSuKeHoachCaLamViec.Quantity02 == 0)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.Quantity02 = (HRMNhanSuKeHoachCaLamViec.Quantity01 * HRMNhanSuKeHoachCaLamViec.Quantity14) / (HRMNhanSuKeHoachCaLamViec.Quantity15 * 3600);
                                                }
                                                HRMNhanSuKeHoachCaLamViec.Quantity06 = HRMNhanSuKeHoachCaLamViec.Quantity03 - HRMNhanSuKeHoachCaLamViec.Quantity02;

                                                var CategoryChuyenLapRap = ListCategoryChuyenLapRap.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapName).FirstOrDefault();
                                                if (CategoryChuyenLapRap == null)
                                                {
                                                    CategoryChuyenLapRap = new CategoryChuyenLapRap();
                                                    CategoryChuyenLapRap.Active = true;
                                                    CategoryChuyenLapRap.CompanyID = BaseParameter.CompanyID;
                                                    CategoryChuyenLapRap.Name = HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapName;
                                                    await _CategoryChuyenLapRapRepository.AddAsync(CategoryChuyenLapRap);
                                                }
                                                var CategoryProcedure = ListCategoryProcedure.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.Display).FirstOrDefault();
                                                if (CategoryProcedure == null)
                                                {
                                                    CategoryProcedure = new CategoryProcedure();
                                                    CategoryProcedure.Active = true;
                                                    CategoryProcedure.CompanyID = BaseParameter.CompanyID;
                                                    CategoryProcedure.Name = CategoryProcedure.Display;
                                                    await _CategoryProcedureRepository.AddAsync(CategoryProcedure);
                                                }
                                                var CategoryProcess = ListCategoryProcess.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.CategoryProcessName).FirstOrDefault();
                                                if (CategoryProcess == null)
                                                {
                                                    CategoryProcess = new CategoryProcess();
                                                    CategoryProcess.Active = true;
                                                    CategoryProcess.CompanyID = BaseParameter.CompanyID;
                                                    CategoryProcess.Name = CategoryProcess.Display;
                                                    await _CategoryProcessRepository.AddAsync(CategoryProcess);
                                                }
                                                HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapID = CategoryChuyenLapRap.ID;                                                
                                                HRMNhanSuKeHoachCaLamViec.CategoryProcessID = CategoryProcess.ID;
                                                HRMNhanSuKeHoachCaLamViec.CompanyID = BaseParameter.CompanyID;
                                                HRMNhanSuKeHoachCaLamViec.Action = BaseParameter.Action;
                                                ListHRMNhanSuKeHoachCaLamViec.Add(HRMNhanSuKeHoachCaLamViec);
                                            }
                                            await _HRMNhanSuKeHoachCaLamViecRepository.AddRangeAsync(ListHRMNhanSuKeHoachCaLamViec);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFile002Async")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> SaveAndUploadFile002Async()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    BaseParameter.CompanyID = BaseParameter.CompanyID ?? 16;
                    BaseParameter.Action = BaseParameter.Action ?? 2;
                    BaseParameter.BaseModel = new HRMNhanSuKeHoachCaLamViec();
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
                                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                        if (workSheet != null)
                                        {
                                            int totalRows = workSheet.Dimension.Rows;
                                            var ListCategoryChuyenLapRap = await _CategoryChuyenLapRapRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                            var ListCategoryProcedure = await _CategoryProcedureRepository.GetAllToListAsync();
                                            var ListCategoryProcess = await _CategoryProcessRepository.GetAllToListAsync();
                                            var ListHRMNhanSuKeHoachCaLamViec = new List<HRMNhanSuKeHoachCaLamViec>();
                                            for (int i = 1; i <= totalRows; i++)
                                            {
                                                var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
                                                if (workSheet.Cells["A" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapName = workSheet.Cells["A" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["B" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.Display = workSheet.Cells["B" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["C" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.CategoryProcessName = workSheet.Cells["C" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["D" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity11 = decimal.Parse(workSheet.Cells["D" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["E" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity12 = decimal.Parse(workSheet.Cells["E" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["F" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity13 = decimal.Parse(workSheet.Cells["F" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["G" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity02 = decimal.Parse(workSheet.Cells["G" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["H" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity03 = decimal.Parse(workSheet.Cells["H" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["I" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity04 = decimal.Parse(workSheet.Cells["I" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["J" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity05 = decimal.Parse(workSheet.Cells["J" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["K" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity14 = decimal.Parse(workSheet.Cells["K" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["L" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity15 = decimal.Parse(workSheet.Cells["L" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }

                                                if (HRMNhanSuKeHoachCaLamViec.Quantity02 == 0)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.Quantity02 = (HRMNhanSuKeHoachCaLamViec.Quantity01 * HRMNhanSuKeHoachCaLamViec.Quantity14) / (HRMNhanSuKeHoachCaLamViec.Quantity15 * 3600);
                                                }
                                                HRMNhanSuKeHoachCaLamViec.Quantity06 = HRMNhanSuKeHoachCaLamViec.Quantity03 - HRMNhanSuKeHoachCaLamViec.Quantity02;

                                                var CategoryChuyenLapRap = ListCategoryChuyenLapRap.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapName).FirstOrDefault();
                                                if (CategoryChuyenLapRap == null)
                                                {
                                                    CategoryChuyenLapRap = new CategoryChuyenLapRap();
                                                    CategoryChuyenLapRap.Active = true;
                                                    CategoryChuyenLapRap.CompanyID = BaseParameter.CompanyID;
                                                    CategoryChuyenLapRap.Name = HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapName;
                                                    await _CategoryChuyenLapRapRepository.AddAsync(CategoryChuyenLapRap);
                                                }
                                                var CategoryProcedure = ListCategoryProcedure.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.Display).FirstOrDefault();
                                                if (CategoryProcedure == null)
                                                {
                                                    CategoryProcedure = new CategoryProcedure();
                                                    CategoryProcedure.Active = true;
                                                    CategoryProcedure.CompanyID = BaseParameter.CompanyID;
                                                    CategoryProcedure.Name = CategoryProcedure.Display;
                                                    await _CategoryProcedureRepository.AddAsync(CategoryProcedure);
                                                }
                                                var CategoryProcess = ListCategoryProcess.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.CategoryProcessName).FirstOrDefault();
                                                if (CategoryProcess == null)
                                                {
                                                    CategoryProcess = new CategoryProcess();
                                                    CategoryProcess.Active = true;
                                                    CategoryProcess.CompanyID = BaseParameter.CompanyID;
                                                    CategoryProcess.Name = CategoryProcess.Display;
                                                    await _CategoryProcessRepository.AddAsync(CategoryProcess);
                                                }
                                                HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapID = CategoryChuyenLapRap.ID;                                                
                                                HRMNhanSuKeHoachCaLamViec.CategoryProcessID = CategoryProcess.ID;
                                                HRMNhanSuKeHoachCaLamViec.CompanyID = BaseParameter.CompanyID;
                                                HRMNhanSuKeHoachCaLamViec.Action = BaseParameter.Action;
                                                ListHRMNhanSuKeHoachCaLamViec.Add(HRMNhanSuKeHoachCaLamViec);
                                            }
                                            await _HRMNhanSuKeHoachCaLamViecRepository.AddRangeAsync(ListHRMNhanSuKeHoachCaLamViec);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFile003Async")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> SaveAndUploadFile003Async()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    BaseParameter.CompanyID = BaseParameter.CompanyID ?? 16;
                    BaseParameter.Action = BaseParameter.Action ?? 3;
                    BaseParameter.BaseModel = new HRMNhanSuKeHoachCaLamViec();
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
                                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                        if (workSheet != null)
                                        {
                                            int totalRows = workSheet.Dimension.Rows;
                                            var ListCategorySUB = await _CategorySUBRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                            var ListCategoryProcedure = await _CategoryProcedureRepository.GetAllToListAsync();
                                            var ListCategoryProcess = await _CategoryProcessRepository.GetAllToListAsync();
                                            var ListHRMNhanSuKeHoachCaLamViec = new List<HRMNhanSuKeHoachCaLamViec>();
                                            for (int i = 1; i <= totalRows; i++)
                                            {
                                                var HRMNhanSuKeHoachCaLamViec = new HRMNhanSuKeHoachCaLamViec();
                                                if (workSheet.Cells["A" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.CategorySUBName = workSheet.Cells["A" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["B" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.Display = workSheet.Cells["B" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["C" + i].Value != null)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.CategoryProcessName = workSheet.Cells["C" + i].Value.ToString().Trim();
                                                }
                                                if (workSheet.Cells["D" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity01 = decimal.Parse(workSheet.Cells["D" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["E" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity02 = decimal.Parse(workSheet.Cells["E" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["F" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity03 = decimal.Parse(workSheet.Cells["F" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["G" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity04 = decimal.Parse(workSheet.Cells["G" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["H" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity05 = decimal.Parse(workSheet.Cells["H" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["I" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity14 = decimal.Parse(workSheet.Cells["I" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }
                                                if (workSheet.Cells["J" + i].Value != null)
                                                {
                                                    try
                                                    {
                                                        HRMNhanSuKeHoachCaLamViec.Quantity15 = decimal.Parse(workSheet.Cells["J" + i].Value.ToString().Trim());
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        string mes = ex.Message;
                                                    }
                                                }

                                                if (HRMNhanSuKeHoachCaLamViec.Quantity02 == 0)
                                                {
                                                    HRMNhanSuKeHoachCaLamViec.Quantity02 = (HRMNhanSuKeHoachCaLamViec.Quantity01 * HRMNhanSuKeHoachCaLamViec.Quantity14) / (HRMNhanSuKeHoachCaLamViec.Quantity15 * 3600);
                                                }
                                                HRMNhanSuKeHoachCaLamViec.Quantity06 = HRMNhanSuKeHoachCaLamViec.Quantity03 - HRMNhanSuKeHoachCaLamViec.Quantity02;

                                                var CategorySUB = ListCategorySUB.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.CategorySUBName).FirstOrDefault();
                                                if (CategorySUB == null)
                                                {
                                                    CategorySUB = new CategorySUB();
                                                    CategorySUB.Active = true;
                                                    CategorySUB.CompanyID = BaseParameter.CompanyID;
                                                    CategorySUB.Name = HRMNhanSuKeHoachCaLamViec.CategoryChuyenLapRapName;
                                                    await _CategorySUBRepository.AddAsync(CategorySUB);
                                                }
                                                var CategoryProcedure = ListCategoryProcedure.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.Display).FirstOrDefault();
                                                if (CategoryProcedure == null)
                                                {
                                                    CategoryProcedure = new CategoryProcedure();
                                                    CategoryProcedure.Active = true;
                                                    CategoryProcedure.CompanyID = BaseParameter.CompanyID;
                                                    CategoryProcedure.Name = CategoryProcedure.Display;
                                                    await _CategoryProcedureRepository.AddAsync(CategoryProcedure);
                                                }
                                                var CategoryProcess = ListCategoryProcess.Where(o => o.Name == HRMNhanSuKeHoachCaLamViec.CategoryProcessName).FirstOrDefault();
                                                if (CategoryProcess == null)
                                                {
                                                    CategoryProcess = new CategoryProcess();
                                                    CategoryProcess.Active = true;
                                                    CategoryProcess.CompanyID = BaseParameter.CompanyID;
                                                    CategoryProcess.Name = CategoryProcess.Display;
                                                    await _CategoryProcessRepository.AddAsync(CategoryProcess);
                                                }
                                                HRMNhanSuKeHoachCaLamViec.CategorySUBID = CategorySUB.ID;                                                
                                                HRMNhanSuKeHoachCaLamViec.CategoryProcessID = CategoryProcess.ID;
                                                HRMNhanSuKeHoachCaLamViec.CompanyID = BaseParameter.CompanyID;
                                                HRMNhanSuKeHoachCaLamViec.Action = BaseParameter.Action;
                                                ListHRMNhanSuKeHoachCaLamViec.Add(HRMNhanSuKeHoachCaLamViec);
                                            }
                                            await _HRMNhanSuKeHoachCaLamViecRepository.AddRangeAsync(ListHRMNhanSuKeHoachCaLamViec);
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
        [Route("GetByID_ActionToExcelAsync")]
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByID_ActionToExcelAsync()
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViec>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMNhanSuKeHoachCaLamViec>>(Request.Form["BaseParameter"]);
                result = await _HRMNhanSuKeHoachCaLamViecService.GetByID_ActionToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

