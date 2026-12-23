namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMController : BaseController<BOM, IBOMService>
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMService _BOMService;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMDetailService _BOMDetailService;
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly IBOMTermService _BOMTermService;
        private readonly IBOMTermRepository _BOMTermRepository;
        private readonly IBOMFileService _BOMFileService;
        private readonly IBOMFileRepository _BOMFileRepository;
        private readonly IWarehouseOutputDetailBarcodeService _WarehouseOutputDetailBarcodeService;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IMaterialConvertRepository _MaterialConvertRepository;
        private readonly ICompanyRepository _CompanyRepository;
        private readonly IMembershipRepository _MembershipRepository;
        public BOMController(IBOMService BOMService
            , IBOMRepository BOMRepository
            , IWebHostEnvironment WebHostEnvironment
            , IBOMDetailService BOMDetailService
            , IBOMDetailRepository BOMDetailRepository
            , IBOMTermService BOMTermService
            , IBOMTermRepository BOMTermRepository
            , IBOMFileService BOMFileService
            , IBOMFileRepository BOMFileRepository
            , IWarehouseOutputDetailBarcodeService WarehouseOutputDetailBarcodeService
            , IMaterialRepository MaterialRepository
            , IMaterialConvertRepository MaterialConvertRepository
            , ICompanyRepository CompanyRepository
            , IMembershipRepository MembershipRepository

            ) : base(BOMService, WebHostEnvironment)
        {
            _BOMService = BOMService;
            _BOMRepository = BOMRepository;
            _WebHostEnvironment = WebHostEnvironment;
            _BOMDetailService = BOMDetailService;
            _BOMDetailRepository = BOMDetailRepository;
            _BOMTermService = BOMTermService;
            _BOMTermRepository = BOMTermRepository;
            _BOMFileService = BOMFileService;
            _BOMFileRepository = BOMFileRepository;
            _WarehouseOutputDetailBarcodeService = WarehouseOutputDetailBarcodeService;
            _MaterialRepository = MaterialRepository;
            _MaterialConvertRepository = MaterialConvertRepository;
            _CompanyRepository = CompanyRepository;
            _MembershipRepository = MembershipRepository;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("WarehouseOutputDetailBarcodeSaveAndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> WarehouseOutputDetailBarcodeSaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            try
            {
                var BaseParameter = new BaseParameter<BOM>();
                BaseParameter.BaseModel = new BOM();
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
                        BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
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
                                        var ListWarehouseOutputDetailBarcode = new List<WarehouseOutputDetailBarcode>();
                                        for (int j = 2; j <= totalRows; j++)
                                        {
                                            var WarehouseOutputDetailBarcode = new WarehouseOutputDetailBarcode();

                                            if (workSheet.Cells["C" + j].Value != null)
                                            {
                                                WarehouseOutputDetailBarcode.ID = long.Parse(workSheet.Cells["C" + j].Value.ToString().Trim());
                                            }
                                            if (workSheet.Cells["K" + j].Value != null)
                                            {
                                                WarehouseOutputDetailBarcode.Quantity = decimal.Parse(workSheet.Cells["K" + j].Value.ToString().Trim());
                                            }
                                            ListWarehouseOutputDetailBarcode.Add(WarehouseOutputDetailBarcode);
                                        }
                                        var ListWarehouseOutputDetailBarcodeID = ListWarehouseOutputDetailBarcode.Select(o => o.ID).ToList();
                                        var ListWarehouseOutputDetailBarcodeDB = await _WarehouseOutputDetailBarcodeService.GetByCondition(o => ListWarehouseOutputDetailBarcodeID.Contains(o.ID)).ToListAsync();
                                        foreach (var WarehouseOutputDetailBarcode in ListWarehouseOutputDetailBarcodeDB)
                                        {
                                            if (WarehouseOutputDetailBarcode.ID > 0)
                                            {
                                                var WarehouseOutputDetailBarcodeUpdate = ListWarehouseOutputDetailBarcode.Where(o => o.ID == WarehouseOutputDetailBarcode.ID).FirstOrDefault();
                                                if (WarehouseOutputDetailBarcodeUpdate != null && WarehouseOutputDetailBarcodeUpdate.ID > 0)
                                                {
                                                    WarehouseOutputDetailBarcode.Quantity = WarehouseOutputDetailBarcodeUpdate.Quantity;
                                                    var BaseParameterWarehouseOutputDetailBarcode = new BaseParameter<WarehouseOutputDetailBarcode>();
                                                    BaseParameterWarehouseOutputDetailBarcode.BaseModel = WarehouseOutputDetailBarcode;
                                                    await _WarehouseOutputDetailBarcodeService.SaveAsync(BaseParameterWarehouseOutputDetailBarcode);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("FGSaveAndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> FGSaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            try
            {
                var BaseParameter = new BaseParameter<BOM>();
                BaseParameter.BaseModel = new BOM();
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
                        BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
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
                                        var Listtdpdmtim = new List<tdpdmtim>();
                                        for (int j = 1; j <= totalRows; j++)
                                        {
                                            var tdpdmtim = new tdpdmtim();

                                            if (workSheet.Cells["A" + j].Value != null)
                                            {
                                                tdpdmtim.VLID_BARCODE = workSheet.Cells["A" + j].Value.ToString().Trim();
                                            }
                                            Listtdpdmtim.Add(tdpdmtim);
                                        }
                                        BaseParameter.CompanyID = 16;
                                        string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);




                                        //foreach (var tdpdmtim in Listtdpdmtim)
                                        //{
                                        //    if (!string.IsNullOrEmpty(tdpdmtim.VLID_BARCODE))
                                        //    {
                                        //        tdpdmtim.VLID_BARCODE = tdpdmtim.VLID_BARCODE.Trim();

                                        //        string sql = "INSERT INTO tdpdmtim (`VLID_PART_IDX`, `VLID_GRP`, `VLID_DTM`, `VLID_BARCODE`, `VLID_REMARK`, `VLID_DSCN_YN`, `CREATE_DTM`, `CREATE_USER`, `VLID_PART_SNP`, `BARCD_LOC`, `CompanyID`, `CategoryDepartmentID`) VALUES (1001, 'FG20260520', '2026-05-20', '" + tdpdmtim.VLID_BARCODE + "', 'Scan on new MES', 'N', NOW(), '25050201', (SELECT `PART_SNP` FROM tspart WHERE tspart.`PART_IDX` = 1001), IFNULL((SELECT tspart.`PART_LOC` FROM tspart WHERE tspart.`PART_IDX` = 1001), ''), 16, 233)";
                                        //        await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                                        //        sql = "INSERT INTO tdpdmtim_hist (`VLID_PART_IDX`, `VLID_GRP`, `VLID_DTM`, `VLID_BARCODE`, `VLID_REMARK`, `VLID_DSCN_YN`, `CREATE_DTM`, `CREATE_USER`, `VLID_PART_SNP`, `BARCD_LOC`) VALUES (1001, 'FG20260520', '2026-05-20', '" + tdpdmtim.VLID_BARCODE + "', 'Scan on new MES', 'N', NOW(), '25050201', (SELECT `PART_SNP` FROM tspart WHERE tspart.`PART_IDX` = 1001), IFNULL((SELECT tspart.`PART_LOC` FROM tspart WHERE tspart.`PART_IDX` = 1001), ''))";
                                        //        await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                                        //        sql = "INSERT INTO tiivtr (`PART_IDX`, `LOC_IDX`, `QTY`, `CREATE_DTM`, `CREATE_USER`) VALUES (1001, 2, 1 , NOW(), '25050201') On DUPLICATE KEY UPDATE `LOC_IDX`= 2, `QTY`= `QTY` + 1, `UPDATE_DTM`=NOW(), `UPDATE_USER`= '25050201'";
                                        //        await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);
                                        //    }
                                        //}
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
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<BOM>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.CompanyID > 0)
                    {
                        long ID = BaseParameter.BaseModel.ID;
                        var CompanyID = BaseParameter.BaseModel.CompanyID;
                        result = await _BOMService.SaveAsync(BaseParameter);
                        result.IsCheck = true;
                        BaseParameter.BaseModel = result.BaseModel;
                        if (BaseParameter.BaseModel == null)
                        {
                            BaseParameter.BaseModel = new BOM();
                        }
                        BaseParameter.BaseModel.CompanyID = CompanyID;
                        var BaseParameterBOMFile = new BaseParameter<BOMFile>();
                        BaseParameterBOMFile.BaseModel = new BOMFile();
                        BaseParameterBOMFile.BaseModel.ParentID = BaseParameter.BaseModel.ID;
                        BaseParameterBOMFile.BaseModel.Code = BaseParameter.BaseModel.Code;

                        if (Request.Form.Files.Count > 0)
                        {
                            var file = Request.Form.Files[0];
                            if (file == null || file.Length == 0)
                            {
                            }
                            if (file != null)
                            {
                                BaseParameterBOMFile.BaseModel.UpdateUserID = BaseParameter.BaseModel.UpdateUserID;
                                BaseParameterBOMFile.BaseModel.ParentID = BaseParameter.BaseModel.ID;
                                BaseParameterBOMFile.BaseModel.Code = BaseParameter.BaseModel.Code;
                                BaseParameterBOMFile.BaseModel.Display = Path.GetExtension(file.FileName);
                                BaseParameterBOMFile.BaseModel.FileName = BaseParameter.BaseModel.ID + "_" + BaseParameter.BaseModel.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode0001 + "_" + BaseParameterBOMFile.BaseModel.Display;

                                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                                bool isFolderExists = System.IO.Directory.Exists(folderPath);
                                if (!isFolderExists)
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);

                                    BaseParameterBOMFile.BaseModel.Description = physicalPath;
                                    BaseParameterBOMFile.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameterBOMFile.BaseModel.GetType().Name + "/" + BaseParameterBOMFile.BaseModel.FileName;
                                    await _BOMFileService.SaveAsync(BaseParameterBOMFile);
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
                                                    var BOM = new BOM();

                                                    if (workSheet.Cells["C" + j].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        if (workSheet.Cells["D" + j].Value != null)
                                                        {
                                                            BOM.Code = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.Code))
                                                        {
                                                            if (ID > 0)
                                                            {
                                                                if (BOM.Code != BaseParameter.BaseModel.Code)
                                                                {
                                                                    result.IsCheck = false;
                                                                    j = totalRows;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                if (result.IsCheck == true)
                                                {
                                                    for (int j = 2; j <= totalRows; j++)
                                                    {
                                                        var BOM = new BOM();

                                                        if (workSheet.Cells["C" + j].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            if (workSheet.Cells["D" + j].Value != null)
                                                            {
                                                                BOM.Code = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOM.Code))
                                                            {
                                                                if (workSheet.Cells["A" + j].Value != null)
                                                                {
                                                                    BOM.Description = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["B" + j].Value != null)
                                                                {
                                                                    BOM.Note = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                                }
                                                                BOM.Active = true;
                                                                BOM.UpdateUserID = BaseParameter.BaseModel.UpdateUserID;
                                                                BOM.CompanyID = BaseParameter.BaseModel.CompanyID;
                                                                var BaseParameterBOM = new BaseParameter<BOM>();
                                                                BaseParameterBOM.BaseModel = BOM;
                                                                result = await _BOMService.SaveAsync(BaseParameterBOM);
                                                                if (BaseParameterBOM.BaseModel.ID > 0)
                                                                {
                                                                    var BOMDetail = new BOMDetail();
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        BOMDetail.MaterialCode02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMDetail.MaterialCode02))
                                                                    {
                                                                        if (workSheet.Cells["F" + j].Value != null)
                                                                        {
                                                                            BOMDetail.Description = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                        }
                                                                        if (workSheet.Cells["G" + j].Value != null)
                                                                        {
                                                                            try
                                                                            {
                                                                                BOMDetail.Quantity02 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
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
                                                                                BOMDetail.QuantityActual = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                                            }
                                                                            catch (Exception ex)
                                                                            {
                                                                                string mes = ex.Message;
                                                                            }
                                                                        }
                                                                        if (workSheet.Cells["I" + j].Value != null)
                                                                        {
                                                                            BOMDetail.CategoryUnitName02 = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                                        }
                                                                        if (workSheet.Cells["J" + j].Value != null)
                                                                        {
                                                                            BOMDetail.Display = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                                        }
                                                                        if (workSheet.Cells["K" + j].Value != null)
                                                                        {
                                                                            BOMDetail.Code = workSheet.Cells["K" + j].Value.ToString().Trim();
                                                                        }
                                                                        if (workSheet.Cells["L" + j].Value != null)
                                                                        {
                                                                            BOMDetail.MaterialCodeRoot = workSheet.Cells["L" + j].Value.ToString().Trim();
                                                                        }
                                                                        BOMDetail.UpdateUserID = BaseParameter.BaseModel.UpdateUserID;
                                                                        BOMDetail.Active = true;
                                                                        BOMDetail.ParentID = BaseParameterBOM.BaseModel.ID;
                                                                        var BaseParameterBOMDetail = new BaseParameter<BOMDetail>();
                                                                        BaseParameterBOMDetail.BaseModel = BOMDetail;
                                                                        await _BOMDetailService.SaveAsync(BaseParameterBOMDetail);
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
                        var BaseParameterBOMSyncERPToMES = new BaseParameter<BOM>();
                        BaseParameterBOMSyncERPToMES.ID = ID;
                        await _BOMService.SyncERPToMESByIDAsync(BaseParameterBOMSyncERPToMES);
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
        [Route("SaveListAndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveListAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells["A" + j].Value != null)
                                                    {
                                                        BOM.Code = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.Code))
                                                    {
                                                        if (workSheet.Cells["B" + j].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                        }
                                                        BOM.Active = true;
                                                        BOM.UpdateUserID = BaseParameter.MembershipID;
                                                        BOM.CompanyID = BaseParameter.CompanyID;
                                                        var BaseParameterBOM = new BaseParameter<BOM>();
                                                        BaseParameterBOM.BaseModel = BOM;
                                                        result = await _BOMService.SaveAsync(BaseParameterBOM);
                                                        if (BaseParameterBOM.BaseModel.ID > 0)
                                                        {
                                                            var BOMSub = new BOM();
                                                            if (workSheet.Cells["C" + j].Value != null)
                                                            {
                                                                BOMSub.MaterialCode = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMSub.MaterialCode))
                                                            {
                                                                BOMSub.Code = BOM.Code;
                                                                BOMSub.Active = true;
                                                                BOMSub.UpdateUserID = BaseParameter.MembershipID;
                                                                BOMSub.CompanyID = BaseParameter.CompanyID;
                                                                if (BaseParameterBOM.BaseModel.ParentID == null)
                                                                {
                                                                    BOMSub.ParentID = BaseParameterBOM.BaseModel.ID;
                                                                }
                                                                if (BaseParameterBOM.BaseModel.ParentID > 0)
                                                                {
                                                                    BOMSub.ParentID = BaseParameterBOM.BaseModel.ParentID;
                                                                    BOMSub.ParentID01 = BaseParameterBOM.BaseModel.ID;
                                                                }
                                                                var BaseParameterBOMSub = new BaseParameter<BOM>();
                                                                BaseParameterBOMSub.BaseModel = BOMSub;
                                                                await _BOMService.SaveAsync(BaseParameterBOMSub);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveOnlyLeadNoAndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveOnlyLeadNoAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                var ListBOM = await _BOMService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                int totalRows = workSheet.Dimension.Rows;
                                                for (int j = 2; j <= totalRows; j++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells["A" + j].Value != null)
                                                    {
                                                        BOM.LeadNo = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.LeadNo))
                                                    {
                                                        BOM.LeadNo = BOM.LeadNo.Trim();
                                                        var ListBOMSub = ListBOM.Where(o => o.MaterialCode == BOM.LeadNo).ToList();
                                                        foreach (var BOMSave in ListBOMSub)
                                                        {
                                                            BOMSave.LeadNo = BOM.LeadNo;
                                                            BOMSave.IsLeadNo = true;
                                                            await _BOMRepository.UpdateAsync(BOMSave);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveByLEADAndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByLEADAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;

            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-LEADNoSPST-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 44].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 44].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 45].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 45].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 46;


                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        BOM.Active = true;
                                                        BOM.UpdateUserID = BaseParameter.MembershipID;
                                                        BOM.CompanyID = BaseParameter.CompanyID;
                                                        var BaseParameterBOM = new BaseParameter<BOM>();
                                                        BaseParameterBOM.BaseModel = BOM;
                                                        await _BOMService.SaveAsync(BaseParameterBOM);
                                                        if (BOM.ID > 0)
                                                        {
                                                            var BOMFile = new BOMFile();
                                                            BOMFile.FileName = URLFile;
                                                            BOMFile.ParentID = BOM.ID;
                                                            BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                            var BaseParameterBOMFile = new BaseParameter<BOMFile>();
                                                            BaseParameterBOMFile.BaseModel = BOMFile;
                                                            await _BOMFileService.SaveAsync(BaseParameterBOMFile);

                                                            var ListBOMUpdate = await _BOMRepository.GetByCondition(o => o.ParentID == BOM.ID).ToListAsync();
                                                            for (var j = 0; j < ListBOMUpdate.Count; j++)
                                                            {
                                                                ListBOMUpdate[j].CompanyID = 0;
                                                                ListBOMUpdate[j].Active = false;
                                                                ListBOMUpdate[j].ParentID = -1;
                                                            }
                                                            var Count = await _BOMRepository.UpdateRangeAsync(ListBOMUpdate);


                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                BOM BOMSub01 = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub01.MaterialCode = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            BOMSub01.Quantity = 1;
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub01.MaterialCode) && BOMSub01.Quantity > 0)
                                                                {
                                                                    await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub01);

                                                                    BOM BOMSub02 = new BOM();
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        BOMSub02.MaterialCode = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                BOMSub02.Quantity = 1;
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub02.MaterialCode) && BOMSub02.Quantity > 0)
                                                                    {
                                                                        BOMSub02.ParentID01 = BOMSub01.ID;
                                                                        await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub02);
                                                                    }

                                                                    BOM BOMSub03 = new BOM();
                                                                    if (workSheet.Cells["F" + j].Value != null)
                                                                    {
                                                                        BOMSub03.MaterialCode = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                BOMSub03.Quantity = 1;
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub03.MaterialCode) && BOMSub03.Quantity > 0)
                                                                    {
                                                                        BOMSub03.ParentID01 = BOMSub01.ID;
                                                                        BOMSub03.ParentID02 = BOMSub02.ID;
                                                                        await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub03);
                                                                    }

                                                                    BOM BOMSub04 = new BOM();
                                                                    if (workSheet.Cells["G" + j].Value != null)
                                                                    {
                                                                        BOMSub04.MaterialCode = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                BOMSub04.Quantity = 1;
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub04.MaterialCode) && BOMSub04.Quantity > 0)
                                                                    {
                                                                        BOMSub04.ParentID01 = BOMSub01.ID;
                                                                        BOMSub04.ParentID02 = BOMSub02.ID;
                                                                        BOMSub04.ParentID03 = BOMSub03.ID;
                                                                        await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub04);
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
        [Route("SaveByLEAD2026AndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByLEAD2026AndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-LEADNoSPST-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 44].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 44].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 45].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 45].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 46;

                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        BOM.Active = true;
                                                        BOM.UpdateUserID = BaseParameter.MembershipID;
                                                        BOM.CompanyID = BaseParameter.CompanyID;
                                                        var BaseParameterBOM = new BaseParameter<BOM>();
                                                        BaseParameterBOM.BaseModel = BOM;
                                                        await _BOMService.SaveAsync(BaseParameterBOM);
                                                        if (BOM.ID > 0)
                                                        {
                                                            var BOMFile = new BOMFile();
                                                            BOMFile.FileName = URLFile;
                                                            BOMFile.ParentID = BOM.ID;
                                                            BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                            var BaseParameterBOMFile = new BaseParameter<BOMFile>();
                                                            BaseParameterBOMFile.BaseModel = BOMFile;
                                                            await _BOMFileService.SaveAsync(BaseParameterBOMFile);

                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                BOM BOMSub01 = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub01.MaterialCode = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            BOMSub01.Quantity = 1;
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub01.MaterialCode) && BOMSub01.Quantity > 0)
                                                                {
                                                                    await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub01);

                                                                    BOM BOMSub02 = new BOM();
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        BOMSub02.MaterialCode = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                BOMSub02.Quantity = 1;
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub02.MaterialCode) && BOMSub02.Quantity > 0)
                                                                    {
                                                                        BOMSub02.ParentID01 = BOMSub01.ID;
                                                                        await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub02);
                                                                    }

                                                                    BOM BOMSub03 = new BOM();
                                                                    if (workSheet.Cells["F" + j].Value != null)
                                                                    {
                                                                        BOMSub03.MaterialCode = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                BOMSub03.Quantity = 1;
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub03.MaterialCode) && BOMSub03.Quantity > 0)
                                                                    {
                                                                        BOMSub03.ParentID01 = BOMSub01.ID;
                                                                        BOMSub03.ParentID02 = BOMSub02.ID;
                                                                        await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub03);
                                                                    }

                                                                    BOM BOMSub04 = new BOM();
                                                                    if (workSheet.Cells["G" + j].Value != null)
                                                                    {
                                                                        BOMSub04.MaterialCode = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                BOMSub04.Quantity = 1;
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub04.MaterialCode) && BOMSub04.Quantity > 0)
                                                                    {
                                                                        BOMSub04.ParentID01 = BOMSub01.ID;
                                                                        BOMSub04.ParentID02 = BOMSub02.ID;
                                                                        BOMSub04.ParentID03 = BOMSub03.ID;
                                                                        await SetParametersAsync(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM.ID, BOMSub04);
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
        [Route("SaveByLEAD20260630AndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByLEAD20260630AndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;

            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-LEADNoSPST-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 44].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 44].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 45].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 45].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 46;
                                                var ListBOM = await _BOMService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterialConvert = await _MaterialConvertRepository.GetAllToListAsync();
                                                var ListCompany = await _CompanyRepository.GetAllToListAsync();
                                                var ListMembership = await _MembershipRepository.GetAllToListAsync();
                                                var Membership = ListMembership.Where(o => o.ID == BaseParameter.MembershipID).FirstOrDefault();
                                                var ListBOMParent = new List<BOM>();
                                                var ListBOMParentAdd = new List<BOM>();
                                                var ListBOMParentUpdate = new List<BOM>();
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.MaterialCode = BOM.MaterialCode.Trim();
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        var Material = new Material();
                                                        var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        if (MaterialConvert == null)
                                                        {
                                                            Material = ListMaterial.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        }
                                                        else
                                                        {
                                                            Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                        }
                                                        if (Material == null)
                                                        {
                                                            Material = new Material();
                                                            Material.CompanyID = BaseParameter.CompanyID;
                                                            Material.Active = true;
                                                            Material.CategoryMaterialID = 10;
                                                            Material.Code = BOM.MaterialCode;
                                                            await _MaterialRepository.AddAsync(Material);
                                                            ListMaterial.Add(Material);
                                                        }
                                                        if (Material != null && Material.ID > 0)
                                                        {
                                                            BOM.MaterialID = Material.ID;
                                                            BOM.MaterialName = Material.Name;
                                                            var BOMCheck = ListBOM.Where(o => o.MaterialCode == BOM.MaterialCode && o.Code == BOM.Code && o.Version == BOM.Version).FirstOrDefault();
                                                            if (BOMCheck != null && BOMCheck.ID > 0)
                                                            {
                                                                BOM = BOMCheck;
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentUpdate.Add(BOM);
                                                            }
                                                            else
                                                            {
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentAdd.Add(BOM);
                                                                ListBOM.Add(BOM);
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(ListBOMParentAdd);
                                                await _BOMRepository.UpdateRangeAsync(ListBOMParentUpdate);
                                                ListBOMParent.AddRange(ListBOMParentAdd);
                                                ListBOMParent.AddRange(ListBOMParentUpdate);

                                                var ListBOMID = ListBOMParent.Select(o => o.ID).Distinct().ToList();
                                                var ListBOMMaterialID = ListBOMParent.Select(o => o.MaterialID).Distinct().ToList();
                                                var ListBOMCode = ListBOMParent.Select(o => o.Code).Distinct().ToList();
                                                var ListBOMActive = await _BOMRepository.GetByCondition(o => o.ParentID == null && !ListBOMID.Contains(o.ID) && o.CompanyID == BaseParameter.CompanyID && ListBOMMaterialID.Contains(o.MaterialID) && ListBOMCode.Contains(o.Code)).ToListAsync();
                                                for (var j = 0; j < ListBOMActive.Count; j++)
                                                {
                                                    ListBOMActive[j].Active = false;
                                                }
                                                await _BOMRepository.UpdateRangeAsync(ListBOMActive);

                                                var ListBOMFile = new List<BOMFile>();
                                                foreach (var BOM in ListBOMParent)
                                                {
                                                    var BOMFile = new BOMFile();
                                                    BOMFile.UpdateDate = GlobalHelper.InitializationDateTime;
                                                    BOMFile.UpdateUserID = BaseParameter.MembershipID;
                                                    BOMFile.UpdateUserCode = Membership.UserName;
                                                    BOMFile.UpdateUserName = Membership.Name;
                                                    BOMFile.FileName = URLFile;
                                                    BOMFile.ParentID = BOM.ID;
                                                    BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                    ListBOMFile.Add(BOMFile);
                                                }
                                                await _BOMFileRepository.AddRangeAsync(ListBOMFile);

                                                var ListBOMSubUpdate = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                for (var j = 0; j < ListBOMSubUpdate.Count; j++)
                                                {
                                                    ListBOMSubUpdate[j].CompanyID = 0;
                                                    ListBOMSubUpdate[j].Active = false;
                                                    ListBOMSubUpdate[j].ParentID = -1;
                                                }
                                                await _BOMRepository.UpdateRangeAsync(ListBOMSubUpdate);

                                                var LitsBOMSub01 = new List<BOM>();
                                                var LitsBOMSub02 = new List<BOM>();
                                                var LitsBOMSub03 = new List<BOM>();
                                                var LitsBOMSub04 = new List<BOM>();

                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                        Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                        LitsBOMSub01.Add(BOMSub);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(LitsBOMSub01);
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["E" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                        if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                        {
                                                                            BOMSub.ParentID01 = BOMParent01.ID;
                                                                            await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                            Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                            LitsBOMSub02.Add(BOMSub);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(LitsBOMSub02);

                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["E" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["F" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.ParentName02) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub03.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                        if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                        {
                                                                            var BOMParent02 = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName02).FirstOrDefault();
                                                                            if (BOMParent02 != null && BOMParent02.ID > 0)
                                                                            {
                                                                                BOMSub.ParentID01 = BOMParent01.ID;
                                                                                BOMSub.ParentID02 = BOMParent02.ID;
                                                                                await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                                Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                                LitsBOMSub03.Add(BOMSub);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(LitsBOMSub03);

                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["E" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["F" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName03 = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["G" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.ParentName02) && !string.IsNullOrEmpty(BOMSub.ParentName03) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub04.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                        if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                        {
                                                                            var BOMParent02 = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName02).FirstOrDefault();
                                                                            if (BOMParent02 != null && BOMParent02.ID > 0)
                                                                            {
                                                                                var BOMParent03 = LitsBOMSub03.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName03).FirstOrDefault();
                                                                                if (BOMParent03 != null && BOMParent03.ID > 0)
                                                                                {
                                                                                    BOMSub.ParentID01 = BOMParent01.ID;
                                                                                    BOMSub.ParentID02 = BOMParent02.ID;
                                                                                    BOMSub.ParentID03 = BOMParent03.ID;
                                                                                    await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                                    Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                                    LitsBOMSub04.Add(BOMSub);
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(LitsBOMSub04);

                                                var BaseParameterBOM = new BaseParameter<BOM>();
                                                await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);

                                                var ListBOMAll = new List<BOM>();
                                                ListBOMAll.AddRange(LitsBOMSub01);
                                                ListBOMAll.AddRange(LitsBOMSub02);
                                                ListBOMAll.AddRange(LitsBOMSub03);
                                                ListBOMAll.AddRange(LitsBOMSub04);

                                                var ListBOMTermSave = new List<BOMTerm>();
                                                var ListBOMDetailSave = new List<BOMDetail>();
                                                for (int j = 2; j <= totalRows; j++)
                                                {
                                                    var ListBOMTerm = new List<BOMTerm>();
                                                    var BOMSub = new BOM();
                                                    if (workSheet.Cells["D" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["E" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["F" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName03 = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["G" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName04 = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["J" + j].Value != null)
                                                    {
                                                        BOMSub.LeadNo = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOMSub.LeadNo))
                                                    {
                                                        if (BOMSub.ParentName01 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName01 = null;
                                                        }
                                                        if (BOMSub.ParentName02 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName02 = null;
                                                        }
                                                        if (BOMSub.ParentName03 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName03 = null;
                                                        }
                                                        if (BOMSub.ParentName04 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName04 = null;
                                                        }
                                                        if (BOMSub.ParentName01 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName01 = null;
                                                        }
                                                        if (BOMSub.ParentName02 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName02 = null;
                                                        }
                                                        if (BOMSub.ParentName03 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName03 = null;
                                                        }
                                                        if (BOMSub.ParentName04 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName04 = null;
                                                        }

                                                        var BOMTerm1 = new BOMTerm();
                                                        if (workSheet.Cells["S" + j].Value != null)
                                                        {
                                                            BOMTerm1.Code = workSheet.Cells["S" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMTerm1.Code))
                                                        {
                                                            if (workSheet.Cells["AD" + j].Value != null)
                                                            {
                                                                BOMTerm1.Name = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AE" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMTerm1.SQ = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["U" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["U" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.CCH1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["V" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["V" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.CCW1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["W" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["W" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.ICH1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["X" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["X" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.ICW1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            BOMTerm1.Note = "1";
                                                            BOMTerm1.Active = true;
                                                            ListBOMTerm.Add(BOMTerm1);
                                                        }

                                                        BOMTerm BOMTerm2 = new BOMTerm();
                                                        if (workSheet.Cells["AH" + j].Value != null)
                                                        {
                                                            BOMTerm2.Code = workSheet.Cells["AH" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMTerm2.Code))
                                                        {
                                                            if (workSheet.Cells["AD" + j].Value != null)
                                                            {
                                                                BOMTerm2.Name = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AE" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMTerm2.SQ = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AJ" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AJ" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.CCH2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AK" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AK" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.CCW2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AL" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AL" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.ICH2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AM" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AM" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.ICW2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            BOMTerm2.Note = "2";
                                                            BOMTerm2.Active = true;
                                                            ListBOMTerm.Add(BOMTerm2);
                                                        }
                                                        if (ListBOMTerm.Count > 0)
                                                        {
                                                            var ListBOMInBOMTerm = ListBOMAll.Where(o => o.MaterialCode == BOMSub.LeadNo && o.ParentName01 == BOMSub.ParentName01 && o.ParentName02 == BOMSub.ParentName02 && o.ParentName03 == BOMSub.ParentName03 && o.ParentName04 == BOMSub.ParentName04).ToList();
                                                            if (ListBOMInBOMTerm.Count > 0)
                                                            {
                                                                foreach (var BOMInBOMTerm in ListBOMInBOMTerm)
                                                                {
                                                                    foreach (var BOMTerm in ListBOMTerm)
                                                                    {
                                                                        var BOMTermAdd = new BOMTerm();
                                                                        BOMTermAdd.ParentID = BOMInBOMTerm.ID;
                                                                        BOMTermAdd.Code = BOMTerm.Code;
                                                                        BOMTermAdd.Name = BOMTerm.Name;
                                                                        BOMTermAdd.SQ = BOMTerm.SQ;
                                                                        BOMTermAdd.Note = BOMTerm.Note;
                                                                        BOMTermAdd.Active = BOMTerm.Active;
                                                                        BOMTermAdd.CCH1 = BOMTerm.CCH1;
                                                                        BOMTermAdd.CCW1 = BOMTerm.CCW1;
                                                                        BOMTermAdd.ICH1 = BOMTerm.ICH1;
                                                                        BOMTermAdd.ICW1 = BOMTerm.ICH1;
                                                                        BOMTermAdd.CCH2 = BOMTerm.CCH2;
                                                                        BOMTermAdd.CCW2 = BOMTerm.CCW2;
                                                                        BOMTermAdd.ICH2 = BOMTerm.ICH2;
                                                                        BOMTermAdd.ICW2 = BOMTerm.ICW2;
                                                                        ListBOMTermSave.Add(BOMTermAdd);
                                                                    }
                                                                }

                                                            }
                                                        }

                                                        var ListBOMDetail = new List<BOMDetail>();
                                                        BOMDetail BOMDetailSS1 = new BOMDetail();
                                                        if (workSheet.Cells["Y" + j].Value != null)
                                                        {
                                                            BOMDetailSS1.MaterialCode02 = workSheet.Cells["Y" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailSS1.MaterialCode02))
                                                        {
                                                            BOMDetailSS1.Active = true;
                                                            BOMDetailSS1.Note = GlobalHelper.SS1;
                                                            BOMDetailSS1.Quantity01 = 1;
                                                            BOMDetailSS1.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailSS1);
                                                        }
                                                        BOMDetail BOMDetailTube1 = new BOMDetail();
                                                        if (workSheet.Cells["Z" + j].Value != null)
                                                        {
                                                            BOMDetailTube1.MaterialCode02 = workSheet.Cells["Z" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailTube1.MaterialCode02))
                                                        {
                                                            BOMDetailTube1.Active = true;
                                                            BOMDetailTube1.Note = GlobalHelper.Tube1;
                                                            BOMDetailTube1.Quantity01 = 1;
                                                            BOMDetailTube1.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailTube1);
                                                        }

                                                        BOMDetail BOMDetailSS2 = new BOMDetail();
                                                        if (workSheet.Cells["AN" + j].Value != null)
                                                        {
                                                            BOMDetailSS2.MaterialCode02 = workSheet.Cells["AN" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailSS2.MaterialCode02))
                                                        {
                                                            BOMDetailSS2.Active = true;
                                                            BOMDetailSS2.Note = GlobalHelper.SS2;
                                                            BOMDetailSS2.Quantity01 = 1;
                                                            BOMDetailSS2.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailSS2);
                                                        }
                                                        BOMDetail BOMDetailTube2 = new BOMDetail();
                                                        if (workSheet.Cells["AO" + j].Value != null)
                                                        {
                                                            BOMDetailTube2.MaterialCode02 = workSheet.Cells["AO" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailTube2.MaterialCode02))
                                                        {
                                                            BOMDetailTube2.Active = true;
                                                            BOMDetailTube2.Note = GlobalHelper.Tube2;
                                                            BOMDetailTube2.Quantity01 = 1;
                                                            BOMDetailTube2.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailTube2);
                                                        }
                                                        BOMDetail BOMDetailTape = new BOMDetail();
                                                        if (workSheet.Cells["AP" + j].Value != null)
                                                        {
                                                            BOMDetailTape.MaterialCode02 = workSheet.Cells["AP" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailTape.MaterialCode02))
                                                        {
                                                            BOMDetailTape.Active = true;
                                                            BOMDetailTape.Note = GlobalHelper.Tape;
                                                            BOMDetailTape.Quantity01 = 1;
                                                            BOMDetailTape.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailTape);
                                                        }

                                                        BOMDetail BOMDetailWire = new BOMDetail();
                                                        if (workSheet.Cells["AB" + j].Value != null)
                                                        {
                                                            BOMDetailWire.MaterialCode02 = workSheet.Cells["AB" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailWire.MaterialCode02))
                                                        {
                                                            if (workSheet.Cells["AC" + j].Value != null)
                                                            {
                                                                BOMDetailWire.WRNo = workSheet.Cells["AC" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AD" + j].Value != null)
                                                            {
                                                                BOMDetailWire.Wire = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AE" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMDetailWire.Diameter = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AF" + j].Value != null)
                                                            {
                                                                BOMDetailWire.Color = workSheet.Cells["AF" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AG" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMDetailWire.Quantity02 = decimal.Parse(workSheet.Cells["AG" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            BOMDetailWire.Active = true;
                                                            BOMDetailWire.Note = GlobalHelper.WIRE;
                                                            BOMDetailWire.Quantity01 = 1;
                                                            ListBOMDetail.Add(BOMDetailWire);
                                                        }
                                                        for (var m = 0; m < ListBOMDetail.Count; m++)
                                                        {
                                                            var Material = new Material();
                                                            var MaterialConvert = ListMaterialConvert.Where(o => o.Code == ListBOMDetail[m].MaterialCode02).FirstOrDefault();
                                                            if (MaterialConvert == null)
                                                            {
                                                                Material = ListMaterial.Where(o => o.Code == ListBOMDetail[m].MaterialCode02).FirstOrDefault();
                                                            }
                                                            else
                                                            {
                                                                Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                            }
                                                            if (Material == null)
                                                            {
                                                                Material = new Material();
                                                                Material.Active = true;
                                                                Material.CategoryMaterialID = 9;
                                                                Material.CompanyID = BaseParameter.CompanyID;
                                                                Material.Code = ListBOMDetail[m].MaterialCode02;
                                                                await _MaterialRepository.AddAsync(Material);
                                                                ListMaterial.Add(Material);
                                                            }
                                                            if (Material != null && Material.ID > 0)
                                                            {
                                                                ListBOMDetail[m].MaterialID02 = Material.ID;
                                                                if (ListBOMDetail[m].Note == GlobalHelper.WIRE)
                                                                {
                                                                    for (var k = 0; k < ListMaterial.Count; k++)
                                                                    {
                                                                        if (ListMaterial[k].Code == ListBOMDetail[m].MaterialCode02)
                                                                        {
                                                                            ListMaterial[k].CategoryFamilyName = GlobalHelper.WIRE;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        if (ListBOMDetail.Count > 0)
                                                        {
                                                            var ListBOMInBOMDetail = ListBOMAll.Where(o => o.MaterialCode == BOMSub.LeadNo && o.ParentName01 == BOMSub.ParentName01 && o.ParentName02 == BOMSub.ParentName02 && o.ParentName03 == BOMSub.ParentName03 && o.ParentName04 == BOMSub.ParentName04).ToList();
                                                            if (ListBOMInBOMDetail.Count > 0)
                                                            {
                                                                foreach (var BOMInBOMDetail in ListBOMInBOMDetail)
                                                                {
                                                                    foreach (var BOMDetail in ListBOMDetail)
                                                                    {
                                                                        var BOMDetailAdd = new BOMDetail();
                                                                        BOMDetailAdd.ParentID = BOMInBOMDetail.ID;
                                                                        BOMDetailAdd.MaterialID01 = BOMInBOMDetail.MaterialID;
                                                                        BOMDetailAdd.MaterialCode01 = BOMInBOMDetail.MaterialCode;
                                                                        BOMDetailAdd.MaterialID02 = BOMDetail.MaterialID02;
                                                                        BOMDetailAdd.MaterialCode02 = BOMDetail.MaterialCode02;
                                                                        BOMDetailAdd.Active = BOMDetail.Active;
                                                                        BOMDetailAdd.Note = BOMDetail.Note;
                                                                        BOMDetailAdd.Quantity01 = BOMDetail.Quantity01;
                                                                        BOMDetailAdd.Quantity02 = BOMDetail.Quantity02;
                                                                        BOMDetailAdd.Color = BOMDetail.Color;
                                                                        BOMDetailAdd.Diameter = BOMDetail.Diameter;
                                                                        BOMDetailAdd.Wire = BOMDetail.Wire;
                                                                        BOMDetailAdd.WRNo = BOMDetail.WRNo;
                                                                        ListBOMDetailSave.Add(BOMDetailAdd);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }

                                                await _BOMTermRepository.AddRangeAsync(ListBOMTermSave);
                                                await _BOMDetailRepository.AddRangeAsync(ListBOMDetailSave);

                                                var ListBOMDetailInBOMTerm = new List<BOMDetail>();
                                                foreach (var BOMTerm in ListBOMTermSave)
                                                {
                                                    var BOMDetail = new BOMDetail();
                                                    BOMDetail.Active = true;
                                                    BOMDetail.Note = "Term";
                                                    BOMDetail.Quantity01 = 1;
                                                    BOMDetail.Quantity02 = 1;
                                                    BOMDetail.FileName = BOMTerm.Note;
                                                    BOMDetail.ParentID = BOMTerm.ParentID;
                                                    BOMDetail.MaterialCode02 = BOMTerm.Code;
                                                    var Material = new Material();
                                                    var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                    if (MaterialConvert == null)
                                                    {
                                                        Material = ListMaterial.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                    }
                                                    else
                                                    {
                                                        Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                    }
                                                    if (Material == null)
                                                    {
                                                        Material = new Material();
                                                        Material.Active = true;
                                                        Material.CategoryMaterialID = 9;
                                                        Material.CompanyID = BaseParameter.CompanyID;
                                                        Material.Code = BOMDetail.MaterialCode02;
                                                        await _MaterialRepository.AddAsync(Material);
                                                        ListMaterial.Add(Material);
                                                    }
                                                    if (Material != null && Material.ID > 0)
                                                    {
                                                        BOMDetail.MaterialID02 = Material.ID;
                                                        ListBOMDetailInBOMTerm.Add(BOMDetail);
                                                    }
                                                }
                                                await _BOMDetailRepository.AddRangeAsync(ListBOMDetailInBOMTerm);
                                                await _MaterialRepository.UpdateRangeAsync(ListMaterial);

                                                await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveByLEAD20260723AndUploadFilesAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByLEAD20260723AndUploadFilesAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;

            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        if (Request.Form.Files.Count > 0)
                        {
                            var ListLEADMaterialCode = new List<string>();
                            var ListLEADFileName = new List<string>();
                            var ListLEADColumnName = new List<string>();
                            var ListLEAD_ECN = new List<string>();
                            var ListFileVersion = new List<(string FileName, string CellAddress, string? Version)>();
                            for (int FileIndex = 0; FileIndex < Request.Form.Files.Count; FileIndex++)
                            {
                                var file = Request.Form.Files[FileIndex];
                                if (file != null && file.Length > 0)
                                {
                                    using (var stream = file.OpenReadStream())
                                    using (ExcelPackage package = new ExcelPackage(stream))
                                    {
                                        if (package.Workbook.Worksheets.Count > 0)
                                        {
                                            ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                            if (workSheet != null)
                                            {
                                                int totalRows = workSheet.Dimension.Rows;
                                                for (int rowIndex = 2; rowIndex <= totalRows; rowIndex++)
                                                {
                                                    string FirstStep = workSheet.Cells[rowIndex, 4].Value == null ? string.Empty : workSheet.Cells[rowIndex, 4].Value.ToString().Trim();
                                                    string SecondStep = workSheet.Cells[rowIndex, 5].Value == null ? string.Empty : workSheet.Cells[rowIndex, 5].Value.ToString().Trim();
                                                    if (!string.IsNullOrEmpty(SecondStep) && string.IsNullOrEmpty(FirstStep))
                                                    {
                                                        result.StatusCode = 400;
                                                        result.Message = "Tệp: " + file.FileName + " | Dòng: " + rowIndex + " | Có 2nd_Step nhưng thiếu 1st_Step.";
                                                        return result;
                                                    }
                                                }
                                                var VersionCell = workSheet.Cells[1, 45];
                                                ListFileVersion.Add((file.FileName, VersionCell.Address, VersionCell.Value?.ToString()));
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 44].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 44].Value.ToString().Trim();
                                                }
                                                for (int i = 46; i < 100; i++)
                                                {
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        var MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        if (!string.IsNullOrEmpty(MaterialCode))
                                                        {
                                                            ListLEADMaterialCode.Add(MaterialCode);
                                                            ListLEADFileName.Add(file.FileName);
                                                            ListLEADColumnName.Add(workSheet.Cells[1, i].Address);
                                                            ListLEAD_ECN.Add(ECN);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            var ValidateMessage = await _BOMService.ValidateBOMUploadL1AndECNAsync(ListLEADMaterialCode, ListLEAD_ECN, ListLEADFileName, ListLEADColumnName, BaseParameter.CompanyID, ListFileVersion);
                            if (!string.IsNullOrEmpty(ValidateMessage))
                            {
                                result.StatusCode = 400;
                                result.Message = ValidateMessage;
                                return result;
                            }
                            for (int FileIndex = 0; FileIndex < Request.Form.Files.Count; FileIndex++)
                            {
                                var file = Request.Form.Files[FileIndex];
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
                                    BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-LEADNoSPST-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                    URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                    var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                    using (var stream = new FileStream(physicalPath, FileMode.Create))
                                    {
                                        file.CopyTo(stream);
                                        BaseParameter.BaseModel.FileName = physicalPath;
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
                                                    string ECN = GlobalHelper.InitializationString;
                                                    if (workSheet.Cells[1, 44].Value != null)
                                                    {
                                                        ECN = workSheet.Cells[1, 44].Value.ToString().Trim();
                                                    }
                                                    string Version = GlobalHelper.InitializationString;
                                                    if (workSheet.Cells[1, 45].Value != null)
                                                    {
                                                        Version = workSheet.Cells[1, 45].Value.ToString().Trim();
                                                    }
                                                    int CollumnIndex = 46;
                                                    var ListBOM = await _BOMService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                    var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                    var ListMaterialConvert = await _MaterialConvertRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && o.Quantity == null).ToListAsync();
                                                    var ListCompany = await _CompanyRepository.GetAllToListAsync();
                                                    var ListMembership = await _MembershipRepository.GetAllToListAsync();
                                                    var Membership = ListMembership.Where(o => o.ID == BaseParameter.MembershipID).FirstOrDefault();
                                                    var ListBOMParent = new List<BOM>();
                                                    var ListBOMParentAdd = new List<BOM>();
                                                    var ListBOMParentUpdate = new List<BOM>();
                                                    for (int i = CollumnIndex; i < 100; i++)
                                                    {
                                                        BOM BOM = new BOM();
                                                        if (workSheet.Cells[1, i].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            BOM.MaterialCode = BOM.MaterialCode.Trim();
                                                            BOM.Code = ECN;
                                                            BOM.Version = Version;
                                                            var Material = new Material();
                                                            var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                            if (MaterialConvert == null)
                                                            {
                                                                Material = ListMaterial.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                            }
                                                            else
                                                            {
                                                                Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                            }
                                                            if (Material == null)
                                                            {
                                                                Material = new Material();
                                                                Material.CompanyID = BaseParameter.CompanyID;
                                                                Material.Active = true;
                                                                Material.CategoryMaterialID = 10;
                                                                Material.Code = BOM.MaterialCode;
                                                                await _MaterialRepository.AddAsync(Material);
                                                                ListMaterial.Add(Material);
                                                            }
                                                            if (Material != null && Material.ID > 0)
                                                            {
                                                                BOM.MaterialID = Material.ID;
                                                                BOM.MaterialName = Material.Name;
                                                                var BOMCheck = ListBOM.Where(o => o.MaterialCode == BOM.MaterialCode && o.Code == BOM.Code && o.Version == BOM.Version).FirstOrDefault();
                                                                if (BOMCheck != null && BOMCheck.ID > 0)
                                                                {
                                                                    BOM = BOMCheck;
                                                                    Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                    ListBOMParentUpdate.Add(BOM);
                                                                }
                                                                else
                                                                {
                                                                    Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                    ListBOMParentAdd.Add(BOM);
                                                                    ListBOM.Add(BOM);
                                                                }
                                                            }
                                                        }
                                                    }
                                                    await _BOMRepository.AddRangeAsync(ListBOMParentAdd);
                                                    await _BOMRepository.UpdateRangeAsync(ListBOMParentUpdate);
                                                    ListBOMParent.AddRange(ListBOMParentAdd);
                                                    ListBOMParent.AddRange(ListBOMParentUpdate);

                                                    var ListBOMID = ListBOMParent.Select(o => o.ID).Distinct().ToList();
                                                    var ListBOMMaterialID = ListBOMParent.Select(o => o.MaterialID).Distinct().ToList();
                                                    var ListBOMCode = ListBOMParent.Select(o => o.Code).Distinct().ToList();
                                                    var ListBOMActive = await _BOMRepository.GetByCondition(o => o.ParentID == null && !ListBOMID.Contains(o.ID) && o.CompanyID == BaseParameter.CompanyID && ListBOMMaterialID.Contains(o.MaterialID) && ListBOMCode.Contains(o.Code)).ToListAsync();
                                                    for (var j = 0; j < ListBOMActive.Count; j++)
                                                    {
                                                        ListBOMActive[j].Active = false;
                                                    }
                                                    await _BOMRepository.UpdateRangeAsync(ListBOMActive);

                                                    var ListBOMFile = new List<BOMFile>();
                                                    foreach (var BOM in ListBOMParent)
                                                    {
                                                        var BOMFile = new BOMFile();
                                                        BOMFile.UpdateDate = GlobalHelper.InitializationDateTime;
                                                        BOMFile.UpdateUserID = BaseParameter.MembershipID;
                                                        BOMFile.UpdateUserCode = Membership.UserName;
                                                        BOMFile.UpdateUserName = Membership.Name;
                                                        BOMFile.FileName = URLFile;
                                                        BOMFile.ParentID = BOM.ID;
                                                        BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                        ListBOMFile.Add(BOMFile);
                                                    }
                                                    await _BOMFileRepository.AddRangeAsync(ListBOMFile);

                                                    var ListBOMSubUpdate = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                    for (var j = 0; j < ListBOMSubUpdate.Count; j++)
                                                    {
                                                        ListBOMSubUpdate[j].CompanyID = 0;
                                                        ListBOMSubUpdate[j].Active = false;
                                                        ListBOMSubUpdate[j].ParentID = -1;
                                                    }
                                                    await _BOMRepository.UpdateRangeAsync(ListBOMSubUpdate);

                                                    var LitsBOMSub01 = new List<BOM>();
                                                    var LitsBOMSub02 = new List<BOM>();
                                                    var LitsBOMSub03 = new List<BOM>();
                                                    var LitsBOMSub04 = new List<BOM>();

                                                    for (int i = CollumnIndex; i < 100; i++)
                                                    {
                                                        var BOM = new BOM();
                                                        if (workSheet.Cells[1, i].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                            if (BOM != null && BOM.ID > 0)
                                                            {
                                                                for (int j = 2; j <= totalRows; j++)
                                                                {
                                                                    var BOMSub = new BOM();
                                                                    if (workSheet.Cells["D" + j].Value != null)
                                                                    {
                                                                        BOMSub.MaterialCode = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                Value = Value.Trim();
                                                                                BOMSub.Quantity = decimal.Parse(Value);
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                    {
                                                                        var BOMSubCheck = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                        if (BOMSubCheck == null)
                                                                        {
                                                                            await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                            Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                            LitsBOMSub01.Add(BOMSub);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    await _BOMRepository.AddRangeAsync(LitsBOMSub01);
                                                    for (int i = CollumnIndex; i < 100; i++)
                                                    {
                                                        var BOM = new BOM();
                                                        if (workSheet.Cells[1, i].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                            if (BOM != null && BOM.ID > 0)
                                                            {
                                                                for (int j = 2; j <= totalRows; j++)
                                                                {
                                                                    var BOMSub = new BOM();
                                                                    if (workSheet.Cells["D" + j].Value != null)
                                                                    {
                                                                        BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        BOMSub.MaterialCode = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                Value = Value.Trim();
                                                                                BOMSub.Quantity = decimal.Parse(Value);
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                    {
                                                                        var BOMSubCheck = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                        if (BOMSubCheck == null)
                                                                        {
                                                                            var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                            if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                            {
                                                                                BOMSub.ParentID01 = BOMParent01.ID;
                                                                                await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                                Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                                LitsBOMSub02.Add(BOMSub);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    await _BOMRepository.AddRangeAsync(LitsBOMSub02);

                                                    for (int i = CollumnIndex; i < 100; i++)
                                                    {
                                                        var BOM = new BOM();
                                                        if (workSheet.Cells[1, i].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                            if (BOM != null && BOM.ID > 0)
                                                            {
                                                                for (int j = 2; j <= totalRows; j++)
                                                                {
                                                                    var BOMSub = new BOM();
                                                                    if (workSheet.Cells["D" + j].Value != null)
                                                                    {
                                                                        BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["F" + j].Value != null)
                                                                    {
                                                                        BOMSub.MaterialCode = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                Value = Value.Trim();
                                                                                BOMSub.Quantity = decimal.Parse(Value);
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.ParentName02) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                    {
                                                                        var BOMSubCheck = LitsBOMSub03.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                        if (BOMSubCheck == null)
                                                                        {
                                                                            var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                            if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                            {
                                                                                var BOMParent02 = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName02).FirstOrDefault();
                                                                                if (BOMParent02 != null && BOMParent02.ID > 0)
                                                                                {
                                                                                    BOMSub.ParentID01 = BOMParent01.ID;
                                                                                    BOMSub.ParentID02 = BOMParent02.ID;
                                                                                    await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                                    Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                                    LitsBOMSub03.Add(BOMSub);
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    await _BOMRepository.AddRangeAsync(LitsBOMSub03);

                                                    for (int i = CollumnIndex; i < 100; i++)
                                                    {
                                                        var BOM = new BOM();
                                                        if (workSheet.Cells[1, i].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                            if (BOM != null && BOM.ID > 0)
                                                            {
                                                                for (int j = 2; j <= totalRows; j++)
                                                                {
                                                                    var BOMSub = new BOM();
                                                                    if (workSheet.Cells["D" + j].Value != null)
                                                                    {
                                                                        BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["E" + j].Value != null)
                                                                    {
                                                                        BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["F" + j].Value != null)
                                                                    {
                                                                        BOMSub.ParentName03 = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["G" + j].Value != null)
                                                                    {
                                                                        BOMSub.MaterialCode = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                            if (!string.IsNullOrEmpty(Value))
                                                                            {
                                                                                Value = Value.Trim();
                                                                                BOMSub.Quantity = decimal.Parse(Value);
                                                                            }
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.ParentName02) && !string.IsNullOrEmpty(BOMSub.ParentName03) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                    {
                                                                        var BOMSubCheck = LitsBOMSub04.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                        if (BOMSubCheck == null)
                                                                        {
                                                                            var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                            if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                            {
                                                                                var BOMParent02 = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName02).FirstOrDefault();
                                                                                if (BOMParent02 != null && BOMParent02.ID > 0)
                                                                                {
                                                                                    var BOMParent03 = LitsBOMSub03.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName03).FirstOrDefault();
                                                                                    if (BOMParent03 != null && BOMParent03.ID > 0)
                                                                                    {
                                                                                        BOMSub.ParentID01 = BOMParent01.ID;
                                                                                        BOMSub.ParentID02 = BOMParent02.ID;
                                                                                        BOMSub.ParentID03 = BOMParent03.ID;
                                                                                        await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                                        Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                                        LitsBOMSub04.Add(BOMSub);
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    await _BOMRepository.AddRangeAsync(LitsBOMSub04);

                                                    var BaseParameterBOM = new BaseParameter<BOM>();
                                                    await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);

                                                    var ListBOMAll = new List<BOM>();
                                                    ListBOMAll.AddRange(LitsBOMSub01);
                                                    ListBOMAll.AddRange(LitsBOMSub02);
                                                    ListBOMAll.AddRange(LitsBOMSub03);
                                                    ListBOMAll.AddRange(LitsBOMSub04);

                                                    var ListBOMTermSave = new List<BOMTerm>();
                                                    var ListBOMDetailSave = new List<BOMDetail>();
                                                    for (int j = 2; j <= totalRows; j++)
                                                    {
                                                        var ListBOMTerm = new List<BOMTerm>();
                                                        var BOMSub = new BOM();
                                                        if (workSheet.Cells["D" + j].Value != null)
                                                        {
                                                            BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["E" + j].Value != null)
                                                        {
                                                            BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["F" + j].Value != null)
                                                        {
                                                            BOMSub.ParentName03 = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["G" + j].Value != null)
                                                        {
                                                            BOMSub.ParentName04 = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["J" + j].Value != null)
                                                        {
                                                            BOMSub.LeadNo = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMSub.LeadNo))
                                                        {
                                                            if (BOMSub.ParentName01 == BOMSub.LeadNo)
                                                            {
                                                                BOMSub.ParentName01 = null;
                                                            }
                                                            if (BOMSub.ParentName02 == BOMSub.LeadNo)
                                                            {
                                                                BOMSub.ParentName02 = null;
                                                            }
                                                            if (BOMSub.ParentName03 == BOMSub.LeadNo)
                                                            {
                                                                BOMSub.ParentName03 = null;
                                                            }
                                                            if (BOMSub.ParentName04 == BOMSub.LeadNo)
                                                            {
                                                                BOMSub.ParentName04 = null;
                                                            }
                                                            if (BOMSub.ParentName01 == GlobalHelper.InitializationString)
                                                            {
                                                                BOMSub.ParentName01 = null;
                                                            }
                                                            if (BOMSub.ParentName02 == GlobalHelper.InitializationString)
                                                            {
                                                                BOMSub.ParentName02 = null;
                                                            }
                                                            if (BOMSub.ParentName03 == GlobalHelper.InitializationString)
                                                            {
                                                                BOMSub.ParentName03 = null;
                                                            }
                                                            if (BOMSub.ParentName04 == GlobalHelper.InitializationString)
                                                            {
                                                                BOMSub.ParentName04 = null;
                                                            }

                                                            var BOMTerm1 = new BOMTerm();
                                                            if (workSheet.Cells["S" + j].Value != null)
                                                            {
                                                                BOMTerm1.Code = workSheet.Cells["S" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMTerm1.Code))
                                                            {
                                                                if (workSheet.Cells["AD" + j].Value != null)
                                                                {
                                                                    BOMTerm1.Name = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["AE" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        BOMTerm1.SQ = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["U" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["U" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm1.CCH1 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["V" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["V" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm1.CCW1 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["W" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["W" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm1.ICH1 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["X" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["X" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm1.ICW1 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                BOMTerm1.Note = "1";
                                                                BOMTerm1.Active = true;
                                                                ListBOMTerm.Add(BOMTerm1);
                                                            }

                                                            BOMTerm BOMTerm2 = new BOMTerm();
                                                            if (workSheet.Cells["AH" + j].Value != null)
                                                            {
                                                                BOMTerm2.Code = workSheet.Cells["AH" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMTerm2.Code))
                                                            {
                                                                if (workSheet.Cells["AD" + j].Value != null)
                                                                {
                                                                    BOMTerm2.Name = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["AE" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        BOMTerm2.SQ = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["AJ" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["AJ" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm2.CCH2 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["AK" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["AK" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm2.CCW2 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["AL" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["AL" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm2.ICH2 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["AM" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        string Value = workSheet.Cells["AM" + j].Value.ToString().Trim();
                                                                        Value = Value.Split('(')[0];
                                                                        Value = Value.Split('+')[0];
                                                                        Value = Value.Split('-')[0];
                                                                        BOMTerm2.ICW2 = decimal.Parse(Value);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                BOMTerm2.Note = "2";
                                                                BOMTerm2.Active = true;
                                                                ListBOMTerm.Add(BOMTerm2);
                                                            }
                                                            if (ListBOMTerm.Count > 0)
                                                            {
                                                                var ListBOMInBOMTerm = ListBOMAll.Where(o => o.MaterialCode == BOMSub.LeadNo && o.ParentName01 == BOMSub.ParentName01 && o.ParentName02 == BOMSub.ParentName02 && o.ParentName03 == BOMSub.ParentName03 && o.ParentName04 == BOMSub.ParentName04).ToList();
                                                                if (ListBOMInBOMTerm.Count > 0)
                                                                {
                                                                    foreach (var BOMInBOMTerm in ListBOMInBOMTerm)
                                                                    {
                                                                        foreach (var BOMTerm in ListBOMTerm)
                                                                        {
                                                                            var BOMTermAdd = new BOMTerm();
                                                                            BOMTermAdd.ParentID = BOMInBOMTerm.ID;
                                                                            BOMTermAdd.Code = BOMTerm.Code;
                                                                            BOMTermAdd.Name = BOMTerm.Name;
                                                                            BOMTermAdd.SQ = BOMTerm.SQ;
                                                                            BOMTermAdd.Note = BOMTerm.Note;
                                                                            BOMTermAdd.Active = BOMTerm.Active;
                                                                            BOMTermAdd.CCH1 = BOMTerm.CCH1;
                                                                            BOMTermAdd.CCW1 = BOMTerm.CCW1;
                                                                            BOMTermAdd.ICH1 = BOMTerm.ICH1;
                                                                            BOMTermAdd.ICW1 = BOMTerm.ICW1;
                                                                            BOMTermAdd.CCH2 = BOMTerm.CCH2;
                                                                            BOMTermAdd.CCW2 = BOMTerm.CCW2;
                                                                            BOMTermAdd.ICH2 = BOMTerm.ICH2;
                                                                            BOMTermAdd.ICW2 = BOMTerm.ICW2;
                                                                            ListBOMTermSave.Add(BOMTermAdd);
                                                                        }
                                                                    }

                                                                }
                                                            }

                                                            var ListBOMDetail = new List<BOMDetail>();
                                                            BOMDetail BOMDetailSS1 = new BOMDetail();
                                                            if (workSheet.Cells["Y" + j].Value != null)
                                                            {
                                                                BOMDetailSS1.MaterialCode02 = workSheet.Cells["Y" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMDetailSS1.MaterialCode02))
                                                            {
                                                                BOMDetailSS1.Active = true;
                                                                BOMDetailSS1.Note = GlobalHelper.SS1;
                                                                BOMDetailSS1.Quantity01 = 1;
                                                                BOMDetailSS1.Quantity02 = 1;
                                                                ListBOMDetail.Add(BOMDetailSS1);
                                                            }
                                                            BOMDetail BOMDetailTube1 = new BOMDetail();
                                                            if (workSheet.Cells["Z" + j].Value != null)
                                                            {
                                                                BOMDetailTube1.MaterialCode02 = workSheet.Cells["Z" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMDetailTube1.MaterialCode02))
                                                            {
                                                                BOMDetailTube1.Active = true;
                                                                BOMDetailTube1.Note = GlobalHelper.Tube1;
                                                                BOMDetailTube1.Quantity01 = 1;
                                                                BOMDetailTube1.Quantity02 = 1;
                                                                ListBOMDetail.Add(BOMDetailTube1);
                                                            }

                                                            BOMDetail BOMDetailSS2 = new BOMDetail();
                                                            if (workSheet.Cells["AN" + j].Value != null)
                                                            {
                                                                BOMDetailSS2.MaterialCode02 = workSheet.Cells["AN" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMDetailSS2.MaterialCode02))
                                                            {
                                                                BOMDetailSS2.Active = true;
                                                                BOMDetailSS2.Note = GlobalHelper.SS2;
                                                                BOMDetailSS2.Quantity01 = 1;
                                                                BOMDetailSS2.Quantity02 = 1;
                                                                ListBOMDetail.Add(BOMDetailSS2);
                                                            }
                                                            BOMDetail BOMDetailTube2 = new BOMDetail();
                                                            if (workSheet.Cells["AO" + j].Value != null)
                                                            {
                                                                BOMDetailTube2.MaterialCode02 = workSheet.Cells["AO" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMDetailTube2.MaterialCode02))
                                                            {
                                                                BOMDetailTube2.Active = true;
                                                                BOMDetailTube2.Note = GlobalHelper.Tube2;
                                                                BOMDetailTube2.Quantity01 = 1;
                                                                BOMDetailTube2.Quantity02 = 1;
                                                                ListBOMDetail.Add(BOMDetailTube2);
                                                            }
                                                            BOMDetail BOMDetailTape = new BOMDetail();
                                                            if (workSheet.Cells["AP" + j].Value != null)
                                                            {
                                                                BOMDetailTape.MaterialCode02 = workSheet.Cells["AP" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMDetailTape.MaterialCode02))
                                                            {
                                                                BOMDetailTape.Active = true;
                                                                BOMDetailTape.Note = GlobalHelper.Tape;
                                                                BOMDetailTape.Quantity01 = 1;
                                                                BOMDetailTape.Quantity02 = 1;
                                                                ListBOMDetail.Add(BOMDetailTape);
                                                            }

                                                            BOMDetail BOMDetailWire = new BOMDetail();
                                                            if (workSheet.Cells["AB" + j].Value != null)
                                                            {
                                                                BOMDetailWire.MaterialCode02 = workSheet.Cells["AB" + j].Value.ToString().Trim();
                                                            }
                                                            if (!string.IsNullOrEmpty(BOMDetailWire.MaterialCode02))
                                                            {
                                                                if (workSheet.Cells["AC" + j].Value != null)
                                                                {
                                                                    BOMDetailWire.WRNo = workSheet.Cells["AC" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["AD" + j].Value != null)
                                                                {
                                                                    BOMDetailWire.Wire = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["AE" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        BOMDetailWire.Diameter = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (workSheet.Cells["AF" + j].Value != null)
                                                                {
                                                                    BOMDetailWire.Color = workSheet.Cells["AF" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["AG" + j].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        BOMDetailWire.Quantity02 = decimal.Parse(workSheet.Cells["AG" + j].Value.ToString().Trim());
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                BOMDetailWire.Active = true;
                                                                BOMDetailWire.Note = GlobalHelper.WIRE;
                                                                BOMDetailWire.Quantity01 = 1;
                                                                ListBOMDetail.Add(BOMDetailWire);
                                                            }
                                                            for (var m = 0; m < ListBOMDetail.Count; m++)
                                                            {
                                                                ListBOMDetail[m].Name = ListBOMDetail[m].MaterialCode02;
                                                                var Material = new Material();
                                                                var MaterialConvert = ListMaterialConvert.Where(o => o.Code == ListBOMDetail[m].MaterialCode02).FirstOrDefault();
                                                                if (MaterialConvert == null)
                                                                {
                                                                    Material = ListMaterial.Where(o => o.Code == ListBOMDetail[m].MaterialCode02).FirstOrDefault();
                                                                }
                                                                else
                                                                {
                                                                    Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                                }
                                                                if (Material == null)
                                                                {
                                                                    Material = new Material();
                                                                    Material.Active = true;
                                                                    Material.CategoryMaterialID = 9;
                                                                    Material.CompanyID = BaseParameter.CompanyID;
                                                                    Material.Code = ListBOMDetail[m].MaterialCode02;
                                                                    await _MaterialRepository.AddAsync(Material);
                                                                    ListMaterial.Add(Material);
                                                                }
                                                                if (Material != null && Material.ID > 0)
                                                                {
                                                                    ListBOMDetail[m].MaterialID02 = Material.ID;
                                                                    if (ListBOMDetail[m].Note == GlobalHelper.WIRE)
                                                                    {
                                                                        for (var k = 0; k < ListMaterial.Count; k++)
                                                                        {
                                                                            if (ListMaterial[k].Code == ListBOMDetail[m].MaterialCode02)
                                                                            {
                                                                                ListMaterial[k].CategoryFamilyName = GlobalHelper.WIRE;
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            if (ListBOMDetail.Count > 0)
                                                            {
                                                                var ListBOMInBOMDetail = ListBOMAll.Where(o => o.MaterialCode == BOMSub.LeadNo && o.ParentName01 == BOMSub.ParentName01 && o.ParentName02 == BOMSub.ParentName02 && o.ParentName03 == BOMSub.ParentName03 && o.ParentName04 == BOMSub.ParentName04).ToList();
                                                                if (ListBOMInBOMDetail.Count > 0)
                                                                {
                                                                    foreach (var BOMInBOMDetail in ListBOMInBOMDetail)
                                                                    {
                                                                        foreach (var BOMDetail in ListBOMDetail)
                                                                        {
                                                                            var BOMDetailAdd = new BOMDetail();
                                                                            BOMDetailAdd.ParentID = BOMInBOMDetail.ID;
                                                                            BOMDetailAdd.MaterialID01 = BOMInBOMDetail.MaterialID;
                                                                            BOMDetailAdd.MaterialCode01 = BOMInBOMDetail.MaterialCode;
                                                                            BOMDetailAdd.MaterialID02 = BOMDetail.MaterialID02;
                                                                            BOMDetailAdd.MaterialCode02 = BOMDetail.MaterialCode02;
                                                                            BOMDetailAdd.Name = BOMDetail.Name;
                                                                            BOMDetailAdd.Active = BOMDetail.Active;
                                                                            BOMDetailAdd.Note = BOMDetail.Note;
                                                                            BOMDetailAdd.Quantity01 = BOMDetail.Quantity01;
                                                                            BOMDetailAdd.Quantity02 = BOMDetail.Quantity02;
                                                                            BOMDetailAdd.Color = BOMDetail.Color;
                                                                            BOMDetailAdd.Diameter = BOMDetail.Diameter;
                                                                            BOMDetailAdd.Wire = BOMDetail.Wire;
                                                                            BOMDetailAdd.WRNo = BOMDetail.WRNo;
                                                                            ListBOMDetailSave.Add(BOMDetailAdd);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }

                                                    await _BOMTermRepository.AddRangeAsync(ListBOMTermSave);
                                                    await _BOMDetailRepository.AddRangeAsync(ListBOMDetailSave);

                                                    var ListBOMDetailInBOMTerm = new List<BOMDetail>();
                                                    foreach (var BOMTerm in ListBOMTermSave)
                                                    {
                                                        var BOMDetail = new BOMDetail();
                                                        BOMDetail.Active = true;
                                                        BOMDetail.Note = "Term";
                                                        BOMDetail.Quantity01 = 1;
                                                        BOMDetail.Quantity02 = 1;
                                                        BOMDetail.FileName = BOMTerm.Note;
                                                        BOMDetail.ParentID = BOMTerm.ParentID;
                                                        BOMDetail.MaterialCode02 = BOMTerm.Code;
                                                        BOMDetail.Name = BOMDetail.MaterialCode02;
                                                        var Material = new Material();
                                                        var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                        if (MaterialConvert == null)
                                                        {
                                                            Material = ListMaterial.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                        }
                                                        else
                                                        {
                                                            Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                        }
                                                        if (Material == null)
                                                        {
                                                            Material = new Material();
                                                            Material.Active = true;
                                                            Material.CategoryMaterialID = 9;
                                                            Material.CompanyID = BaseParameter.CompanyID;
                                                            Material.Code = BOMDetail.MaterialCode02;
                                                            await _MaterialRepository.AddAsync(Material);
                                                            ListMaterial.Add(Material);
                                                        }
                                                        if (Material != null && Material.ID > 0)
                                                        {
                                                            BOMDetail.MaterialID02 = Material.ID;
                                                            ListBOMDetailInBOMTerm.Add(BOMDetail);
                                                        }
                                                    }
                                                    await _BOMDetailRepository.AddRangeAsync(ListBOMDetailInBOMTerm);
                                                    await _MaterialRepository.UpdateRangeAsync(ListMaterial);

                                                    await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);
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
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveByLEAD20260707AndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByLEAD20260707AndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;

            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-LEADNoSPST-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 44].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 44].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 45].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 45].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 46;
                                                var ListBOM = await _BOMService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterialConvert = await _MaterialConvertRepository.GetAllToListAsync();
                                                var ListCompany = await _CompanyRepository.GetAllToListAsync();
                                                var ListMembership = await _MembershipRepository.GetAllToListAsync();
                                                var Membership = ListMembership.Where(o => o.ID == BaseParameter.MembershipID).FirstOrDefault();
                                                var ListBOMParent = new List<BOM>();
                                                var ListBOMParentAdd = new List<BOM>();
                                                var ListBOMParentUpdate = new List<BOM>();
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.MaterialCode = BOM.MaterialCode.Trim();
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        var Material = new Material();
                                                        var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        if (MaterialConvert == null)
                                                        {
                                                            Material = ListMaterial.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        }
                                                        else
                                                        {
                                                            Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                        }
                                                        if (Material == null)
                                                        {
                                                            Material = new Material();
                                                            Material.CompanyID = BaseParameter.CompanyID;
                                                            Material.Active = true;
                                                            Material.CategoryMaterialID = 10;
                                                            Material.Code = BOM.MaterialCode;
                                                            await _MaterialRepository.AddAsync(Material);
                                                            ListMaterial.Add(Material);
                                                        }
                                                        if (Material != null && Material.ID > 0)
                                                        {
                                                            BOM.MaterialID = Material.ID;
                                                            BOM.MaterialName = Material.Name;
                                                            var BOMCheck = ListBOM.Where(o => o.MaterialCode == BOM.MaterialCode && o.Code == BOM.Code && o.Version == BOM.Version).FirstOrDefault();
                                                            if (BOMCheck != null && BOMCheck.ID > 0)
                                                            {
                                                                BOM = BOMCheck;
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentUpdate.Add(BOM);
                                                            }
                                                            else
                                                            {
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentAdd.Add(BOM);
                                                                ListBOM.Add(BOM);
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(ListBOMParentAdd);
                                                await _BOMRepository.UpdateRangeAsync(ListBOMParentUpdate);
                                                ListBOMParent.AddRange(ListBOMParentAdd);
                                                ListBOMParent.AddRange(ListBOMParentUpdate);

                                                var ListBOMID = ListBOMParent.Select(o => o.ID).Distinct().ToList();
                                                var ListBOMMaterialID = ListBOMParent.Select(o => o.MaterialID).Distinct().ToList();
                                                var ListBOMCode = ListBOMParent.Select(o => o.Code).Distinct().ToList();
                                                var ListBOMActive = await _BOMRepository.GetByCondition(o => o.ParentID == null && !ListBOMID.Contains(o.ID) && o.CompanyID == BaseParameter.CompanyID && ListBOMMaterialID.Contains(o.MaterialID) && ListBOMCode.Contains(o.Code)).ToListAsync();
                                                for (var j = 0; j < ListBOMActive.Count; j++)
                                                {
                                                    ListBOMActive[j].Active = false;
                                                }
                                                await _BOMRepository.UpdateRangeAsync(ListBOMActive);

                                                var ListBOMFile = new List<BOMFile>();
                                                foreach (var BOM in ListBOMParent)
                                                {
                                                    var BOMFile = new BOMFile();
                                                    BOMFile.UpdateDate = GlobalHelper.InitializationDateTime;
                                                    BOMFile.UpdateUserID = BaseParameter.MembershipID;
                                                    BOMFile.UpdateUserCode = Membership.UserName;
                                                    BOMFile.UpdateUserName = Membership.Name;
                                                    BOMFile.FileName = URLFile;
                                                    BOMFile.ParentID = BOM.ID;
                                                    BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                    ListBOMFile.Add(BOMFile);
                                                }
                                                await _BOMFileRepository.AddRangeAsync(ListBOMFile);



                                                var LitsBOMSub01 = new List<BOM>();
                                                var LitsBOMSub02 = new List<BOM>();
                                                var LitsBOMSub03 = new List<BOM>();
                                                var LitsBOMSub04 = new List<BOM>();

                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                        Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                        LitsBOMSub01.Add(BOMSub);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //await _BOMRepository.AddRangeAsync(LitsBOMSub01);                                                
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["E" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                        if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                        {
                                                                            BOMSub.ParentID01 = BOMParent01.ID;
                                                                            await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                            Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                            LitsBOMSub02.Add(BOMSub);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //await _BOMRepository.AddRangeAsync(LitsBOMSub02);
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["E" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["F" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.ParentName02) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub03.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                        if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                        {
                                                                            var BOMParent02 = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName02).FirstOrDefault();
                                                                            if (BOMParent02 != null && BOMParent02.ID > 0)
                                                                            {
                                                                                BOMSub.ParentID01 = BOMParent01.ID;
                                                                                BOMSub.ParentID02 = BOMParent02.ID;
                                                                                await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                                Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                                LitsBOMSub03.Add(BOMSub);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //await _BOMRepository.AddRangeAsync(LitsBOMSub03);
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    var BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMSub = new BOM();
                                                                if (workSheet.Cells["D" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["E" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["F" + j].Value != null)
                                                                {
                                                                    BOMSub.ParentName03 = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells["G" + j].Value != null)
                                                                {
                                                                    BOMSub.MaterialCode = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                                }
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    try
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            Value = Value.Trim();
                                                                            BOMSub.Quantity = decimal.Parse(Value);
                                                                        }
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        string mes = ex.Message;
                                                                    }
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMSub.ParentName01) && !string.IsNullOrEmpty(BOMSub.ParentName02) && !string.IsNullOrEmpty(BOMSub.ParentName03) && !string.IsNullOrEmpty(BOMSub.MaterialCode) && BOMSub.Quantity > 0)
                                                                {
                                                                    var BOMSubCheck = LitsBOMSub04.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.MaterialCode).FirstOrDefault();
                                                                    if (BOMSubCheck == null)
                                                                    {
                                                                        var BOMParent01 = LitsBOMSub01.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName01).FirstOrDefault();
                                                                        if (BOMParent01 != null && BOMParent01.ID > 0)
                                                                        {
                                                                            var BOMParent02 = LitsBOMSub02.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName02).FirstOrDefault();
                                                                            if (BOMParent02 != null && BOMParent02.ID > 0)
                                                                            {
                                                                                var BOMParent03 = LitsBOMSub03.Where(o => o.ParentID == BOM.ID && o.MaterialCode == BOMSub.ParentName03).FirstOrDefault();
                                                                                if (BOMParent03 != null && BOMParent03.ID > 0)
                                                                                {
                                                                                    BOMSub.ParentID01 = BOMParent01.ID;
                                                                                    BOMSub.ParentID02 = BOMParent02.ID;
                                                                                    BOMSub.ParentID03 = BOMParent03.ID;
                                                                                    await SetParameters2026Async(workSheet, j, i, BaseParameter.MembershipID, BaseParameter.CompanyID, BOM, BOMSub, ListMaterial);
                                                                                    Initialization2026(BOMSub, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                                    LitsBOMSub04.Add(BOMSub);
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //await _BOMRepository.AddRangeAsync(LitsBOMSub04);

                                                var ListBOMAll = new List<BOM>();
                                                ListBOMAll.AddRange(LitsBOMSub01);
                                                ListBOMAll.AddRange(LitsBOMSub02);
                                                ListBOMAll.AddRange(LitsBOMSub03);
                                                ListBOMAll.AddRange(LitsBOMSub04);

                                                foreach (var BOM in ListBOMAll)
                                                {
                                                    var BaseParameterBOMSave = new BaseParameter<BOM>();
                                                    BaseParameterBOMSave.BaseModel = BOM;
                                                    await _BOMService.SaveAsync(BaseParameterBOMSave);
                                                }
                                                var BaseParameterBOM = new BaseParameter<BOM>();
                                                await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);

                                                var ListBOMTermSave = new List<BOMTerm>();
                                                var ListBOMDetailSave = new List<BOMDetail>();
                                                for (int j = 2; j <= totalRows; j++)
                                                {
                                                    var ListBOMTerm = new List<BOMTerm>();
                                                    var BOMSub = new BOM();
                                                    if (workSheet.Cells["D" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName01 = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["E" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["F" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName03 = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["G" + j].Value != null)
                                                    {
                                                        BOMSub.ParentName04 = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["J" + j].Value != null)
                                                    {
                                                        BOMSub.LeadNo = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOMSub.LeadNo))
                                                    {
                                                        if (BOMSub.ParentName01 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName01 = null;
                                                        }
                                                        if (BOMSub.ParentName02 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName02 = null;
                                                        }
                                                        if (BOMSub.ParentName03 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName03 = null;
                                                        }
                                                        if (BOMSub.ParentName04 == BOMSub.LeadNo)
                                                        {
                                                            BOMSub.ParentName04 = null;
                                                        }
                                                        if (BOMSub.ParentName01 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName01 = null;
                                                        }
                                                        if (BOMSub.ParentName02 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName02 = null;
                                                        }
                                                        if (BOMSub.ParentName03 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName03 = null;
                                                        }
                                                        if (BOMSub.ParentName04 == GlobalHelper.InitializationString)
                                                        {
                                                            BOMSub.ParentName04 = null;
                                                        }

                                                        var BOMTerm1 = new BOMTerm();
                                                        if (workSheet.Cells["S" + j].Value != null)
                                                        {
                                                            BOMTerm1.Code = workSheet.Cells["S" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMTerm1.Code))
                                                        {
                                                            if (workSheet.Cells["AD" + j].Value != null)
                                                            {
                                                                BOMTerm1.Name = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AE" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMTerm1.SQ = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["U" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["U" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.CCH1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["V" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["V" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.CCW1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["W" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["W" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.ICH1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["X" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["X" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm1.ICW1 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            BOMTerm1.Note = "1";
                                                            BOMTerm1.Active = true;
                                                            ListBOMTerm.Add(BOMTerm1);
                                                        }

                                                        BOMTerm BOMTerm2 = new BOMTerm();
                                                        if (workSheet.Cells["AH" + j].Value != null)
                                                        {
                                                            BOMTerm2.Code = workSheet.Cells["AH" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMTerm2.Code))
                                                        {
                                                            if (workSheet.Cells["AD" + j].Value != null)
                                                            {
                                                                BOMTerm2.Name = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AE" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMTerm2.SQ = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AJ" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AJ" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.CCH2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AK" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AK" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.CCW2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AL" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AL" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.ICH2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AM" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    string Value = workSheet.Cells["AM" + j].Value.ToString().Trim();
                                                                    Value = Value.Split('(')[0];
                                                                    Value = Value.Split('+')[0];
                                                                    Value = Value.Split('-')[0];
                                                                    BOMTerm2.ICW2 = decimal.Parse(Value);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            BOMTerm2.Note = "2";
                                                            BOMTerm2.Active = true;
                                                            ListBOMTerm.Add(BOMTerm2);
                                                        }
                                                        if (ListBOMTerm.Count > 0)
                                                        {
                                                            var ListBOMInBOMTerm = ListBOMAll.Where(o => o.MaterialCode == BOMSub.LeadNo && o.ParentName01 == BOMSub.ParentName01 && o.ParentName02 == BOMSub.ParentName02 && o.ParentName03 == BOMSub.ParentName03 && o.ParentName04 == BOMSub.ParentName04).ToList();
                                                            if (ListBOMInBOMTerm.Count > 0)
                                                            {
                                                                foreach (var BOMInBOMTerm in ListBOMInBOMTerm)
                                                                {
                                                                    foreach (var BOMTerm in ListBOMTerm)
                                                                    {
                                                                        var BOMTermAdd = new BOMTerm();
                                                                        BOMTermAdd.ParentID = BOMInBOMTerm.ID;
                                                                        BOMTermAdd.Code = BOMTerm.Code;
                                                                        BOMTermAdd.Name = BOMTerm.Name;
                                                                        BOMTermAdd.SQ = BOMTerm.SQ;
                                                                        BOMTermAdd.Note = BOMTerm.Note;
                                                                        BOMTermAdd.Active = BOMTerm.Active;
                                                                        BOMTermAdd.CCH1 = BOMTerm.CCH1;
                                                                        BOMTermAdd.CCW1 = BOMTerm.CCW1;
                                                                        BOMTermAdd.ICH1 = BOMTerm.ICH1;
                                                                        BOMTermAdd.ICW1 = BOMTerm.ICH1;
                                                                        BOMTermAdd.CCH2 = BOMTerm.CCH2;
                                                                        BOMTermAdd.CCW2 = BOMTerm.CCW2;
                                                                        BOMTermAdd.ICH2 = BOMTerm.ICH2;
                                                                        BOMTermAdd.ICW2 = BOMTerm.ICW2;
                                                                        ListBOMTermSave.Add(BOMTermAdd);
                                                                    }
                                                                }

                                                            }
                                                        }

                                                        var ListBOMDetail = new List<BOMDetail>();
                                                        BOMDetail BOMDetailSS1 = new BOMDetail();
                                                        if (workSheet.Cells["Y" + j].Value != null)
                                                        {
                                                            BOMDetailSS1.MaterialCode02 = workSheet.Cells["Y" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailSS1.MaterialCode02))
                                                        {
                                                            BOMDetailSS1.Active = true;
                                                            BOMDetailSS1.Note = GlobalHelper.SS1;
                                                            BOMDetailSS1.Quantity01 = 1;
                                                            BOMDetailSS1.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailSS1);
                                                        }
                                                        BOMDetail BOMDetailTube1 = new BOMDetail();
                                                        if (workSheet.Cells["Z" + j].Value != null)
                                                        {
                                                            BOMDetailTube1.MaterialCode02 = workSheet.Cells["Z" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailTube1.MaterialCode02))
                                                        {
                                                            BOMDetailTube1.Active = true;
                                                            BOMDetailTube1.Note = GlobalHelper.Tube1;
                                                            BOMDetailTube1.Quantity01 = 1;
                                                            BOMDetailTube1.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailTube1);
                                                        }

                                                        BOMDetail BOMDetailSS2 = new BOMDetail();
                                                        if (workSheet.Cells["AN" + j].Value != null)
                                                        {
                                                            BOMDetailSS2.MaterialCode02 = workSheet.Cells["AN" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailSS2.MaterialCode02))
                                                        {
                                                            BOMDetailSS2.Active = true;
                                                            BOMDetailSS2.Note = GlobalHelper.SS2;
                                                            BOMDetailSS2.Quantity01 = 1;
                                                            BOMDetailSS2.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailSS2);
                                                        }
                                                        BOMDetail BOMDetailTube2 = new BOMDetail();
                                                        if (workSheet.Cells["AO" + j].Value != null)
                                                        {
                                                            BOMDetailTube2.MaterialCode02 = workSheet.Cells["AO" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailTube2.MaterialCode02))
                                                        {
                                                            BOMDetailTube2.Active = true;
                                                            BOMDetailTube2.Note = GlobalHelper.Tube2;
                                                            BOMDetailTube2.Quantity01 = 1;
                                                            BOMDetailTube2.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailTube2);
                                                        }
                                                        BOMDetail BOMDetailTape = new BOMDetail();
                                                        if (workSheet.Cells["AP" + j].Value != null)
                                                        {
                                                            BOMDetailTape.MaterialCode02 = workSheet.Cells["AP" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailTape.MaterialCode02))
                                                        {
                                                            BOMDetailTape.Active = true;
                                                            BOMDetailTape.Note = GlobalHelper.Tape;
                                                            BOMDetailTape.Quantity01 = 1;
                                                            BOMDetailTape.Quantity02 = 1;
                                                            ListBOMDetail.Add(BOMDetailTape);
                                                        }

                                                        BOMDetail BOMDetailWire = new BOMDetail();
                                                        if (workSheet.Cells["AB" + j].Value != null)
                                                        {
                                                            BOMDetailWire.MaterialCode02 = workSheet.Cells["AB" + j].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOMDetailWire.MaterialCode02))
                                                        {
                                                            if (workSheet.Cells["AC" + j].Value != null)
                                                            {
                                                                BOMDetailWire.WRNo = workSheet.Cells["AC" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AD" + j].Value != null)
                                                            {
                                                                BOMDetailWire.Wire = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AE" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMDetailWire.Diameter = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            if (workSheet.Cells["AF" + j].Value != null)
                                                            {
                                                                BOMDetailWire.Color = workSheet.Cells["AF" + j].Value.ToString().Trim();
                                                            }
                                                            if (workSheet.Cells["AG" + j].Value != null)
                                                            {
                                                                try
                                                                {
                                                                    BOMDetailWire.Quantity02 = decimal.Parse(workSheet.Cells["AG" + j].Value.ToString().Trim());
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    string mes = ex.Message;
                                                                }
                                                            }
                                                            BOMDetailWire.Active = true;
                                                            BOMDetailWire.Note = GlobalHelper.WIRE;
                                                            BOMDetailWire.Quantity01 = 1;
                                                            ListBOMDetail.Add(BOMDetailWire);
                                                        }
                                                        for (var m = 0; m < ListBOMDetail.Count; m++)
                                                        {
                                                            var Material = new Material();
                                                            var MaterialConvert = ListMaterialConvert.Where(o => o.Code == ListBOMDetail[m].MaterialCode02).FirstOrDefault();
                                                            if (MaterialConvert == null)
                                                            {
                                                                Material = ListMaterial.Where(o => o.Code == ListBOMDetail[m].MaterialCode02).FirstOrDefault();
                                                            }
                                                            else
                                                            {
                                                                Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                            }
                                                            if (Material == null)
                                                            {
                                                                Material = new Material();
                                                                Material.Active = true;
                                                                Material.CategoryMaterialID = 9;
                                                                Material.CompanyID = BaseParameter.CompanyID;
                                                                Material.Code = ListBOMDetail[m].MaterialCode02;
                                                                await _MaterialRepository.AddAsync(Material);
                                                                ListMaterial.Add(Material);
                                                            }
                                                            if (Material != null && Material.ID > 0)
                                                            {
                                                                ListBOMDetail[m].MaterialID02 = Material.ID;
                                                                if (ListBOMDetail[m].Note == GlobalHelper.WIRE)
                                                                {
                                                                    for (var k = 0; k < ListMaterial.Count; k++)
                                                                    {
                                                                        if (ListMaterial[k].Code == ListBOMDetail[m].MaterialCode02)
                                                                        {
                                                                            ListMaterial[k].CategoryFamilyName = GlobalHelper.WIRE;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        if (ListBOMDetail.Count > 0)
                                                        {
                                                            var ListBOMInBOMDetail = ListBOMAll.Where(o => o.MaterialCode == BOMSub.LeadNo && o.ParentName01 == BOMSub.ParentName01 && o.ParentName02 == BOMSub.ParentName02 && o.ParentName03 == BOMSub.ParentName03 && o.ParentName04 == BOMSub.ParentName04).ToList();
                                                            if (ListBOMInBOMDetail.Count > 0)
                                                            {
                                                                foreach (var BOMInBOMDetail in ListBOMInBOMDetail)
                                                                {
                                                                    foreach (var BOMDetail in ListBOMDetail)
                                                                    {
                                                                        var BOMDetailAdd = new BOMDetail();
                                                                        BOMDetailAdd.ParentID = BOMInBOMDetail.ID;
                                                                        BOMDetailAdd.MaterialID01 = BOMInBOMDetail.MaterialID;
                                                                        BOMDetailAdd.MaterialCode01 = BOMInBOMDetail.MaterialCode;
                                                                        BOMDetailAdd.MaterialID02 = BOMDetail.MaterialID02;
                                                                        BOMDetailAdd.MaterialCode02 = BOMDetail.MaterialCode02;
                                                                        BOMDetailAdd.Active = BOMDetail.Active;
                                                                        BOMDetailAdd.Note = BOMDetail.Note;
                                                                        BOMDetailAdd.Quantity01 = BOMDetail.Quantity01;
                                                                        BOMDetailAdd.Quantity02 = BOMDetail.Quantity02;
                                                                        BOMDetailAdd.Color = BOMDetail.Color;
                                                                        BOMDetailAdd.Diameter = BOMDetail.Diameter;
                                                                        BOMDetailAdd.Wire = BOMDetail.Wire;
                                                                        BOMDetailAdd.WRNo = BOMDetail.WRNo;
                                                                        ListBOMDetailSave.Add(BOMDetailAdd);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }

                                                //await _BOMTermRepository.AddRangeAsync(ListBOMTermSave);
                                                //await _BOMDetailRepository.AddRangeAsync(ListBOMDetailSave);
                                                foreach (var BOMTerm in ListBOMTermSave)
                                                {
                                                    var BaseParameterBOMTermSave = new BaseParameter<BOMTerm>();
                                                    BaseParameterBOMTermSave.BaseModel = BOMTerm;
                                                    await _BOMTermService.SaveAsync(BaseParameterBOMTermSave);
                                                }
                                                foreach (var BOMDetail in ListBOMDetailSave)
                                                {
                                                    var BaseParameterBOMDetailSave = new BaseParameter<BOMDetail>();
                                                    BaseParameterBOMDetailSave.BaseModel = BOMDetail;
                                                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetailSave);
                                                }

                                                var ListBOMDetailInBOMTerm = new List<BOMDetail>();
                                                foreach (var BOMTerm in ListBOMTermSave)
                                                {
                                                    var BOMDetail = new BOMDetail();
                                                    BOMDetail.Active = true;
                                                    BOMDetail.Note = "Term";
                                                    BOMDetail.Quantity01 = 1;
                                                    BOMDetail.Quantity02 = 1;
                                                    BOMDetail.FileName = BOMTerm.Note;
                                                    BOMDetail.ParentID = BOMTerm.ParentID;
                                                    BOMDetail.MaterialCode02 = BOMTerm.Code;
                                                    var Material = new Material();
                                                    var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                    if (MaterialConvert == null)
                                                    {
                                                        Material = ListMaterial.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                    }
                                                    else
                                                    {
                                                        Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                    }
                                                    if (Material == null)
                                                    {
                                                        Material = new Material();
                                                        Material.Active = true;
                                                        Material.CategoryMaterialID = 9;
                                                        Material.CompanyID = BaseParameter.CompanyID;
                                                        Material.Code = BOMDetail.MaterialCode02;
                                                        await _MaterialRepository.AddAsync(Material);
                                                        ListMaterial.Add(Material);
                                                    }
                                                    if (Material != null && Material.ID > 0)
                                                    {
                                                        BOMDetail.MaterialID02 = Material.ID;
                                                        ListBOMDetailInBOMTerm.Add(BOMDetail);
                                                    }
                                                }
                                                //await _BOMDetailRepository.AddRangeAsync(ListBOMDetailInBOMTerm);
                                                await _MaterialRepository.UpdateRangeAsync(ListMaterial);

                                                await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);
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

        private async Task<int> SetParametersAsync(ExcelWorksheet workSheet, int j, int i, long? MembershipID, long? CompanyID, long ID, BOM BOMSub)
        {
            int result = 0;
            if (workSheet.Cells["A" + j].Value != null)
            {
                BOMSub.Project = workSheet.Cells["A" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["B" + j].Value != null)
            {
                BOMSub.Item = workSheet.Cells["B" + j].Value.ToString().Trim();
            }
            //if (workSheet.Cells["C" + j].Value != null)
            //{
            //    BOMSub01.Group = workSheet.Cells["C" + j].Value.ToString().Trim();
            //}
            if (workSheet.Cells["C" + j].Value != null)
            {
                BOMSub.Stage = workSheet.Cells["C" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["H" + j].Value != null)
            {
                BOMSub.Display = workSheet.Cells["H" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["J" + j].Value != null)
            {
                BOMSub.LeadNo = workSheet.Cells["J" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["K" + j].Value != null)
            {
                BOMSub.Combination = workSheet.Cells["K" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["L" + j].Value != null)
            {
                BOMSub.DirT1 = workSheet.Cells["L" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["M" + j].Value != null)
            {
                BOMSub.NoT1 = workSheet.Cells["M" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["N" + j].Value != null)
            {
                BOMSub.AutoT1 = workSheet.Cells["N" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["O" + j].Value != null)
            {
                BOMSub.DirT2 = workSheet.Cells["O" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["P" + j].Value != null)
            {
                BOMSub.NoT2 = workSheet.Cells["P" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["Q" + j].Value != null)
            {
                BOMSub.AutoT2 = workSheet.Cells["Q" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["R" + j].Value != null)
            {
                BOMSub.WLink = workSheet.Cells["R" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells[j, i].Value != null)
            {
                try
                {
                    BOMSub.Quantity = decimal.Parse(workSheet.Cells[j, i].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            if (workSheet.Cells["I" + j].Value != null)
            {
                try
                {
                    BOMSub.BundleSize = int.Parse(workSheet.Cells["I" + j].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            if (workSheet.Cells["AA" + j].Value != null)
            {
                try
                {
                    BOMSub.Strip1 = decimal.Parse(workSheet.Cells["AA" + j].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            if (workSheet.Cells["AQ" + j].Value != null)
            {
                try
                {
                    BOMSub.Strip2 = decimal.Parse(workSheet.Cells["AQ" + j].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            BOMSub.Active = true;
            BOMSub.UpdateUserID = MembershipID;
            BOMSub.CompanyID = CompanyID;
            BOMSub.ParentID = ID;
            var BaseParameterBOMSub01 = new BaseParameter<BOM>();
            BaseParameterBOMSub01.BaseModel = BOMSub;
            await _BOMService.SaveAsync(BaseParameterBOMSub01);
            if (BOMSub.ID > 0)
            {
                BOMDetail BOMDetailSS1 = new BOMDetail();
                if (workSheet.Cells["Y" + j].Value != null)
                {
                    BOMDetailSS1.MaterialCode02 = workSheet.Cells["Y" + j].Value.ToString().Trim();
                }
                if (!string.IsNullOrEmpty(BOMDetailSS1.MaterialCode02))
                {
                    BOMDetailSS1.ParentID = BOMSub.ID;
                    BOMDetailSS1.Active = true;
                    BOMDetailSS1.Note = GlobalHelper.SS1;
                    var BaseParameterBOMDetailSS1 = new BaseParameter<BOMDetail>();
                    BaseParameterBOMDetailSS1.BaseModel = BOMDetailSS1;
                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetailSS1);
                }
                BOMDetail BOMDetailTube1 = new BOMDetail();
                if (workSheet.Cells["Z" + j].Value != null)
                {
                    BOMDetailTube1.MaterialCode02 = workSheet.Cells["Z" + j].Value.ToString().Trim();
                }
                if (!string.IsNullOrEmpty(BOMDetailTube1.MaterialCode02))
                {
                    BOMDetailTube1.ParentID = BOMSub.ID;
                    BOMDetailTube1.Active = true;
                    BOMDetailTube1.Note = GlobalHelper.Tube1;
                    var BaseParameterBOMDetailTube1 = new BaseParameter<BOMDetail>();
                    BaseParameterBOMDetailTube1.BaseModel = BOMDetailTube1;
                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetailTube1);
                }

                BOMDetail BOMDetailSS2 = new BOMDetail();
                if (workSheet.Cells["AN" + j].Value != null)
                {
                    BOMDetailSS2.MaterialCode02 = workSheet.Cells["AN" + j].Value.ToString().Trim();
                }
                if (!string.IsNullOrEmpty(BOMDetailSS2.MaterialCode02))
                {
                    BOMDetailSS2.ParentID = BOMSub.ID;
                    BOMDetailSS2.Active = true;
                    BOMDetailSS2.Note = GlobalHelper.SS2;
                    var BaseParameterBOMDetailSS2 = new BaseParameter<BOMDetail>();
                    BaseParameterBOMDetailSS2.BaseModel = BOMDetailSS2;
                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetailSS2);
                }
                BOMDetail BOMDetailTube2 = new BOMDetail();
                if (workSheet.Cells["AO" + j].Value != null)
                {
                    BOMDetailTube2.MaterialCode02 = workSheet.Cells["AO" + j].Value.ToString().Trim();
                }
                if (!string.IsNullOrEmpty(BOMDetailTube2.MaterialCode02))
                {
                    BOMDetailTube2.ParentID = BOMSub.ID;
                    BOMDetailTube2.Active = true;
                    BOMDetailTube2.Note = GlobalHelper.Tube2;
                    var BaseParameterBOMDetailTube2 = new BaseParameter<BOMDetail>();
                    BaseParameterBOMDetailTube2.BaseModel = BOMDetailTube2;
                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetailTube2);
                }
                BOMDetail BOMDetailTape = new BOMDetail();
                if (workSheet.Cells["AP" + j].Value != null)
                {
                    BOMDetailTape.MaterialCode02 = workSheet.Cells["AP" + j].Value.ToString().Trim();
                }
                if (!string.IsNullOrEmpty(BOMDetailTape.MaterialCode02))
                {
                    BOMDetailTape.ParentID = BOMSub.ID;
                    BOMDetailTape.Active = true;
                    BOMDetailTape.Note = GlobalHelper.Tape;
                    var BaseParameterBOMDetailTape = new BaseParameter<BOMDetail>();
                    BaseParameterBOMDetailTape.BaseModel = BOMDetailTape;
                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetailTape);
                }

                BOMDetail BOMDetailWire = new BOMDetail();
                if (workSheet.Cells["AB" + j].Value != null)
                {
                    BOMDetailWire.MaterialCode02 = workSheet.Cells["AB" + j].Value.ToString().Trim();
                }
                if (!string.IsNullOrEmpty(BOMDetailWire.MaterialCode02))
                {
                    if (workSheet.Cells["AC" + j].Value != null)
                    {
                        BOMDetailWire.WRNo = workSheet.Cells["AC" + j].Value.ToString().Trim();
                    }
                    if (workSheet.Cells["AD" + j].Value != null)
                    {
                        BOMDetailWire.Wire = workSheet.Cells["AD" + j].Value.ToString().Trim();
                    }
                    if (workSheet.Cells["AE" + j].Value != null)
                    {
                        try
                        {
                            BOMDetailWire.Diameter = decimal.Parse(workSheet.Cells["AE" + j].Value.ToString().Trim());
                        }
                        catch (Exception ex)
                        {
                            string mes = ex.Message;
                        }
                    }
                    if (workSheet.Cells["AF" + j].Value != null)
                    {
                        BOMDetailWire.Color = workSheet.Cells["AF" + j].Value.ToString().Trim();
                    }
                    if (workSheet.Cells["AG" + j].Value != null)
                    {
                        try
                        {
                            BOMDetailWire.Quantity02 = decimal.Parse(workSheet.Cells["AG" + j].Value.ToString().Trim());
                        }
                        catch (Exception ex)
                        {
                            string mes = ex.Message;
                        }
                    }
                    BOMDetailWire.ParentID = BOMSub.ID;
                    BOMDetailWire.Active = true;
                    BOMDetailWire.Note = GlobalHelper.WIRE;
                    var BaseParameterBOMDetailWire = new BaseParameter<BOMDetail>();
                    BaseParameterBOMDetailWire.BaseModel = BOMDetailWire;
                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetailWire);
                }

                BOMTerm BOMTerm1 = new BOMTerm();
                if (workSheet.Cells["S" + j].Value != null)
                {
                    BOMTerm1.Code = workSheet.Cells["S" + j].Value.ToString().Trim();
                }
                if (workSheet.Cells["U" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["U" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm1.CCH1 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                if (workSheet.Cells["V" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["V" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm1.CCW1 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                if (workSheet.Cells["W" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["W" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm1.ICH1 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                if (workSheet.Cells["X" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["X" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm1.ICW1 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                BOMTerm1.Name = BOMDetailWire.Wire;
                BOMTerm1.SQ = BOMDetailWire.Diameter;
                BOMTerm1.Note = "1";
                BOMTerm1.ParentID = BOMSub.ID;
                BOMTerm1.Active = true;
                var BaseParameterBOMTerm1 = new BaseParameter<BOMTerm>();
                BaseParameterBOMTerm1.BaseModel = BOMTerm1;
                await _BOMTermService.SaveAsync(BaseParameterBOMTerm1);

                BOMTerm BOMTerm2 = new BOMTerm();
                if (workSheet.Cells["AH" + j].Value != null)
                {
                    BOMTerm2.Code = workSheet.Cells["AH" + j].Value.ToString().Trim();
                }
                if (workSheet.Cells["AJ" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["AJ" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm2.CCH2 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                if (workSheet.Cells["AK" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["AK" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm2.CCW2 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                if (workSheet.Cells["AL" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["AL" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm2.ICH2 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                if (workSheet.Cells["AM" + j].Value != null)
                {
                    try
                    {
                        string Value = workSheet.Cells["AM" + j].Value.ToString().Trim();
                        Value = Value.Split('(')[0];
                        Value = Value.Split('+')[0];
                        Value = Value.Split('-')[0];
                        BOMTerm2.ICW2 = decimal.Parse(Value);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
                BOMTerm2.Name = BOMDetailWire.Wire;
                BOMTerm2.SQ = BOMDetailWire.Diameter;
                BOMTerm2.Note = "2";
                BOMTerm2.ParentID = BOMSub.ID;
                BOMTerm2.Active = true;
                var BaseParameterBOMTerm2 = new BaseParameter<BOMTerm>();
                BaseParameterBOMTerm2.BaseModel = BOMTerm2;
                await _BOMTermService.SaveAsync(BaseParameterBOMTerm2);
            }
            return result;
        }
        private async Task<int> SetParameters2026Async(ExcelWorksheet workSheet, int j, int i, long? MembershipID, long? CompanyID, BOM BOM, BOM BOMSub, List<Material> ListMaterial)
        {
            int result = 0;
            if (workSheet.Cells["A" + j].Value != null)
            {
                BOMSub.Project = workSheet.Cells["A" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["B" + j].Value != null)
            {
                BOMSub.Item = workSheet.Cells["B" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["C" + j].Value != null)
            {
                BOMSub.Stage = workSheet.Cells["C" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["H" + j].Value != null)
            {
                BOMSub.Display = workSheet.Cells["H" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["J" + j].Value != null)
            {
                BOMSub.LeadNo = workSheet.Cells["J" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["K" + j].Value != null)
            {
                BOMSub.Combination = workSheet.Cells["K" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["L" + j].Value != null)
            {
                BOMSub.DirT1 = workSheet.Cells["L" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["M" + j].Value != null)
            {
                BOMSub.NoT1 = workSheet.Cells["M" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["N" + j].Value != null)
            {
                BOMSub.AutoT1 = workSheet.Cells["N" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["O" + j].Value != null)
            {
                BOMSub.DirT2 = workSheet.Cells["O" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["P" + j].Value != null)
            {
                BOMSub.NoT2 = workSheet.Cells["P" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["Q" + j].Value != null)
            {
                BOMSub.AutoT2 = workSheet.Cells["Q" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells["R" + j].Value != null)
            {
                BOMSub.WLink = workSheet.Cells["R" + j].Value.ToString().Trim();
            }
            if (workSheet.Cells[j, i].Value != null)
            {
                try
                {
                    BOMSub.Quantity = decimal.Parse(workSheet.Cells[j, i].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            if (workSheet.Cells["I" + j].Value != null)
            {
                try
                {
                    BOMSub.BundleSize = int.Parse(workSheet.Cells["I" + j].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            if (workSheet.Cells["AA" + j].Value != null)
            {
                try
                {
                    BOMSub.Strip1 = decimal.Parse(workSheet.Cells["AA" + j].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            if (workSheet.Cells["AQ" + j].Value != null)
            {
                try
                {
                    BOMSub.Strip2 = decimal.Parse(workSheet.Cells["AQ" + j].Value.ToString().Trim());
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            BOMSub.Active = true;
            BOMSub.UpdateUserID = MembershipID;
            BOMSub.CompanyID = CompanyID;
            BOMSub.ParentID = BOM.ID;
            BOMSub.ParentName = BOM.MaterialCode;
            BOMSub.Code = BOM.Code;
            BOMSub.Version = BOM.Version;
            BOMSub.Date = BOM.Date;
            var Material = ListMaterial.Where(o => o.Code == BOMSub.MaterialCode).FirstOrDefault();
            if (Material == null)
            {
                Material = new Material();
                Material.Code = BOMSub.MaterialCode;
                Material.CompanyID = BOMSub.CompanyID;
                Material.Active = true;
                Material.CategoryMaterialID = 11;
                await _MaterialRepository.AddAsync(Material);
                ListMaterial.Add(Material);
            }
            BOMSub.MaterialID = Material.ID;
            BOMSub.MaterialName = Material.Name;

            return result;
        }
        private int Initialization2026(BOM BOM, long? CompanyID, long? MembershipID, List<Company> ListCompany, List<Membership> ListMembership)
        {
            int result = 0;
            BOM.Date = BOM.Date ?? GlobalHelper.InitializationDateTime;
            BOM.Active = true;
            BOM.Quantity = 1;
            BOM.CompanyID = CompanyID;
            BOM.UpdateDate = DateTime.Now;
            BOM.CreateDate = BOM.CreateDate ?? BOM.UpdateDate;
            BOM.UpdateUserID = MembershipID;
            BOM.CreateUserID = BOM.CreateUserID ?? BOM.UpdateUserID;
            var Membership = ListMembership.Where(o => o.ID == BOM.CreateUserID).FirstOrDefault();
            if (Membership != null)
            {
                BOM.CreateUserCode = Membership.UserName;
                BOM.CreateUserName = Membership.Name;
            }
            Membership = ListMembership.Where(o => o.ID == BOM.UpdateUserID).FirstOrDefault();
            if (Membership != null)
            {
                BOM.UpdateUserCode = Membership.UserName;
                BOM.UpdateUserName = Membership.Name;
            }
            var Company = ListCompany.Where(o => o.ID == BOM.CompanyID).FirstOrDefault();
            if (Company != null)
            {
                BOM.CompanyName = Company.Name;
            }
            return result;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveByBOMRawMaterialAndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByBOMRawMaterialAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 13].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 13].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 14].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 14].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 15;

                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        BOM.Active = true;
                                                        BOM.UpdateUserID = BaseParameter.MembershipID;
                                                        BOM.CompanyID = BaseParameter.CompanyID;
                                                        var BaseParameterBOM = new BaseParameter<BOM>();
                                                        BaseParameterBOM.BaseModel = BOM;
                                                        await _BOMService.SaveAsync(BaseParameterBOM);
                                                        if (BOM.ID > 0)
                                                        {
                                                            var BOMFile = new BOMFile();
                                                            BOMFile.FileName = URLFile;
                                                            BOMFile.ParentID = BOM.ID;
                                                            BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                            var BaseParameterBOMFile = new BaseParameter<BOMFile>();
                                                            BaseParameterBOMFile.BaseModel = BOMFile;
                                                            await _BOMFileService.SaveAsync(BaseParameterBOMFile);

                                                            var ListBOMDetailUpdate = await _BOMDetailRepository.GetByCondition(o => o.ParentID == BOM.ID).ToListAsync();
                                                            for (var j = 0; j < ListBOMDetailUpdate.Count; j++)
                                                            {
                                                                ListBOMDetailUpdate[j].CompanyID = 0;
                                                                ListBOMDetailUpdate[j].Active = false;
                                                                ListBOMDetailUpdate[j].ParentID = -1;
                                                            }
                                                            var Count = await _BOMDetailRepository.UpdateRangeAsync(ListBOMDetailUpdate);

                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                    if (!string.IsNullOrEmpty(Value))
                                                                    {
                                                                        var BOMDetail = new BOMDetail();
                                                                        if (workSheet.Cells["E" + j].Value != null)
                                                                        {
                                                                            BOMDetail.MaterialCode02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                        }
                                                                        if (!string.IsNullOrEmpty(BOMDetail.MaterialCode02))
                                                                        {
                                                                            if (workSheet.Cells["F" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Description = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["G" + j].Value != null)
                                                                            {
                                                                                try
                                                                                {
                                                                                    BOMDetail.Quantity02 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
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
                                                                                    BOMDetail.QuantityActual = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                                                }
                                                                                catch (Exception ex)
                                                                                {
                                                                                    string mes = ex.Message;
                                                                                }
                                                                            }
                                                                            if (workSheet.Cells["I" + j].Value != null)
                                                                            {
                                                                                BOMDetail.CategoryUnitName02 = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["J" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Display = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["K" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Code = workSheet.Cells["K" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["L" + j].Value != null)
                                                                            {
                                                                                BOMDetail.MaterialCodeRoot = workSheet.Cells["L" + j].Value.ToString().Trim();
                                                                            }
                                                                            BOMDetail.UpdateUserID = BOM.UpdateUserID;
                                                                            BOMDetail.Active = true;
                                                                            BOMDetail.ParentID = BOM.ID;
                                                                            var BaseParameterBOMDetail = new BaseParameter<BOMDetail>();
                                                                            BaseParameterBOMDetail.BaseModel = BOMDetail;
                                                                            await _BOMDetailService.SaveAsync(BaseParameterBOMDetail);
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
                    }
                }
                var BaseParameterBOMDetailSync = new BaseParameter<BOMDetail>();
                await _BOMDetailService.SyncSQLAsync(BaseParameterBOMDetailSync);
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
        [Route("SaveByBOMRawMaterial2026AndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByBOMRawMaterial2026AndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 13].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 13].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 14].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 14].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 15;

                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        BOM.Active = true;
                                                        BOM.UpdateUserID = BaseParameter.MembershipID;
                                                        BOM.CompanyID = BaseParameter.CompanyID;
                                                        var BaseParameterBOM = new BaseParameter<BOM>();
                                                        BaseParameterBOM.BaseModel = BOM;
                                                        await _BOMService.SaveAsync(BaseParameterBOM);
                                                        if (BOM.ID > 0)
                                                        {
                                                            var BOMFile = new BOMFile();
                                                            BOMFile.FileName = URLFile;
                                                            BOMFile.ParentID = BOM.ID;
                                                            BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                            var BaseParameterBOMFile = new BaseParameter<BOMFile>();
                                                            BaseParameterBOMFile.BaseModel = BOMFile;
                                                            await _BOMFileService.SaveAsync(BaseParameterBOMFile);

                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                var BOMDetail = new BOMDetail();
                                                                if (workSheet.Cells["E" + j].Value != null)
                                                                {
                                                                    BOMDetail.MaterialCode02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                }
                                                                if (!string.IsNullOrEmpty(BOMDetail.MaterialCode02))
                                                                {
                                                                    if (workSheet.Cells["F" + j].Value != null)
                                                                    {
                                                                        BOMDetail.Description = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["G" + j].Value != null)
                                                                    {
                                                                        try
                                                                        {
                                                                            BOMDetail.Quantity02 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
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
                                                                            BOMDetail.QuantityActual = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                                        }
                                                                        catch (Exception ex)
                                                                        {
                                                                            string mes = ex.Message;
                                                                        }
                                                                    }
                                                                    if (workSheet.Cells["I" + j].Value != null)
                                                                    {
                                                                        BOMDetail.CategoryUnitName02 = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["J" + j].Value != null)
                                                                    {
                                                                        BOMDetail.Display = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["K" + j].Value != null)
                                                                    {
                                                                        BOMDetail.Code = workSheet.Cells["K" + j].Value.ToString().Trim();
                                                                    }
                                                                    if (workSheet.Cells["L" + j].Value != null)
                                                                    {
                                                                        BOMDetail.MaterialCodeRoot = workSheet.Cells["L" + j].Value.ToString().Trim();
                                                                    }
                                                                    BOMDetail.UpdateUserID = BOM.UpdateUserID;
                                                                    BOMDetail.Active = true;
                                                                    BOMDetail.ParentID = BOM.ID;
                                                                    var BaseParameterBOMDetail = new BaseParameter<BOMDetail>();
                                                                    BaseParameterBOMDetail.BaseModel = BOMDetail;
                                                                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetail);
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
                var BaseParameterBOMDetailSync = new BaseParameter<BOMDetail>();
                await _BOMDetailService.SyncSQLAsync(BaseParameterBOMDetailSync);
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
        [Route("SaveByBOMRawMaterial20260630AndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByBOMRawMaterial20260630AndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 13].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 13].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 14].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 14].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 15;
                                                var ListBOM = await _BOMService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterialConvert = await _MaterialConvertRepository.GetAllToListAsync();
                                                var ListCompany = await _CompanyRepository.GetAllToListAsync();
                                                var ListMembership = await _MembershipRepository.GetAllToListAsync();
                                                var Membership = ListMembership.Where(o => o.ID == BaseParameter.MembershipID).FirstOrDefault();
                                                var ListBOMParent = new List<BOM>();
                                                var ListBOMParentAdd = new List<BOM>();
                                                var ListBOMParentUpdate = new List<BOM>();
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.MaterialCode = BOM.MaterialCode.Trim();
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        var Material = new Material();
                                                        var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        if (MaterialConvert == null)
                                                        {
                                                            Material = ListMaterial.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        }
                                                        else
                                                        {
                                                            Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                        }
                                                        if (Material == null)
                                                        {
                                                            Material = new Material();
                                                            Material.CompanyID = BaseParameter.CompanyID;
                                                            Material.Active = true;
                                                            Material.CategoryMaterialID = 10;
                                                            Material.Code = BOM.MaterialCode;
                                                            await _MaterialRepository.AddAsync(Material);
                                                            ListMaterial.Add(Material);
                                                        }
                                                        if (Material != null && Material.ID > 0)
                                                        {
                                                            BOM.MaterialID = Material.ID;
                                                            BOM.MaterialName = Material.Name;
                                                            var BOMCheck = ListBOM.Where(o => o.MaterialCode == BOM.MaterialCode && o.Code == BOM.Code && o.Version == BOM.Version).FirstOrDefault();
                                                            if (BOMCheck != null && BOMCheck.ID > 0)
                                                            {
                                                                BOM = BOMCheck;
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentUpdate.Add(BOM);
                                                            }
                                                            else
                                                            {
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentAdd.Add(BOM);
                                                                ListBOM.Add(BOM);
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(ListBOMParentAdd);
                                                await _BOMRepository.UpdateRangeAsync(ListBOMParentUpdate);
                                                ListBOMParent.AddRange(ListBOMParentAdd);
                                                ListBOMParent.AddRange(ListBOMParentUpdate);

                                                var ListBOMID = ListBOMParent.Select(o => o.ID).Distinct().ToList();
                                                var ListBOMMaterialID = ListBOMParent.Select(o => o.MaterialID).Distinct().ToList();
                                                var ListBOMCode = ListBOMParent.Select(o => o.Code).Distinct().ToList();
                                                var ListBOMActive = await _BOMRepository.GetByCondition(o => o.ParentID == null && !ListBOMID.Contains(o.ID) && o.CompanyID == BaseParameter.CompanyID && ListBOMMaterialID.Contains(o.MaterialID) && ListBOMCode.Contains(o.Code)).ToListAsync();
                                                for (var j = 0; j < ListBOMActive.Count; j++)
                                                {
                                                    ListBOMActive[j].Active = false;
                                                }
                                                await _BOMRepository.UpdateRangeAsync(ListBOMActive);

                                                var ListBOMFile = new List<BOMFile>();
                                                foreach (var BOM in ListBOMParent)
                                                {
                                                    var BOMFile = new BOMFile();
                                                    BOMFile.UpdateDate = GlobalHelper.InitializationDateTime;
                                                    BOMFile.UpdateUserID = BaseParameter.MembershipID;
                                                    BOMFile.UpdateUserCode = Membership.UserName;
                                                    BOMFile.UpdateUserName = Membership.Name;
                                                    BOMFile.FileName = URLFile;
                                                    BOMFile.ParentID = BOM.ID;
                                                    BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                    ListBOMFile.Add(BOMFile);
                                                }
                                                await _BOMFileRepository.AddRangeAsync(ListBOMFile);

                                                var ListBOMDetailSubUpdate = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                for (var j = 0; j < ListBOMDetailSubUpdate.Count; j++)
                                                {
                                                    ListBOMDetailSubUpdate[j].CompanyID = 0;
                                                    ListBOMDetailSubUpdate[j].Active = false;
                                                    ListBOMDetailSubUpdate[j].ParentID = -1;
                                                }
                                                await _BOMDetailRepository.UpdateRangeAsync(ListBOMDetailSubUpdate);

                                                var ListBOMDetail = new List<BOMDetail>();
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                    if (!string.IsNullOrEmpty(Value))
                                                                    {
                                                                        var BOMDetail = new BOMDetail();
                                                                        if (workSheet.Cells["E" + j].Value != null)
                                                                        {
                                                                            BOMDetail.MaterialCode02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                        }
                                                                        if (!string.IsNullOrEmpty(BOMDetail.MaterialCode02))
                                                                        {
                                                                            if (workSheet.Cells["F" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Description = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["G" + j].Value != null)
                                                                            {
                                                                                try
                                                                                {
                                                                                    BOMDetail.Quantity02 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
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
                                                                                    BOMDetail.QuantityActual = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                                                }
                                                                                catch (Exception ex)
                                                                                {
                                                                                    string mes = ex.Message;
                                                                                }
                                                                            }
                                                                            if (workSheet.Cells["I" + j].Value != null)
                                                                            {
                                                                                BOMDetail.CategoryUnitName02 = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["J" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Display = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["K" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Code = workSheet.Cells["K" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["L" + j].Value != null)
                                                                            {
                                                                                BOMDetail.MaterialCodeRoot = workSheet.Cells["L" + j].Value.ToString().Trim();
                                                                            }
                                                                            var Material = new Material();
                                                                            var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                                            if (MaterialConvert == null)
                                                                            {
                                                                                Material = ListMaterial.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                                            }
                                                                            else
                                                                            {
                                                                                Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                                            }
                                                                            if (Material == null)
                                                                            {
                                                                                Material = new Material();
                                                                                Material.CompanyID = BaseParameter.CompanyID;
                                                                                Material.Active = true;
                                                                                Material.CategoryMaterialID = 9;
                                                                                Material.Code = BOMDetail.MaterialCode02;
                                                                                await _MaterialRepository.AddAsync(Material);
                                                                                ListMaterial.Add(Material);
                                                                            }
                                                                            if (Material != null && Material.ID > 0)
                                                                            {
                                                                                BOMDetail.MaterialID02 = Material.ID;
                                                                                BOMDetail.Active = true;
                                                                                BOMDetail.SortOrder = ListBOMDetail.Count + 10;
                                                                                BOMDetail.ParentID = BOM.ID;
                                                                                BOMDetail.ParentName = BOM.MaterialCode;
                                                                                ListBOMDetail.Add(BOMDetail);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                var ListBOMSub = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                var ListBOMSubID = ListBOMSub.Select(o => o.ID).Distinct().ToList();
                                                var ListBOMDetailSub = await _BOMDetailRepository.GetByCondition(o => ListBOMSubID.Contains(o.ParentID ?? 0)).ToListAsync();

                                                for (var k = 0; k < ListBOMDetail.Count; k++)
                                                {
                                                    var ListBOMDetailSubSub = ListBOMDetailSub.Where(o => o.MaterialID02 == ListBOMDetail[k].MaterialID02).ToList();
                                                    ListBOMDetail[k].QuantitySumActual = 0;
                                                    if (ListBOMDetailSubSub.Count > 0)
                                                    {
                                                        ListBOMDetail[k].QuantitySumActual = ListBOMDetailSubSub.Sum(o => o.Quantity02) ?? 0;
                                                        var BOMDetailSubSub = ListBOMDetailSubSub[0];
                                                        ListBOMDetail[k].Note = BOMDetailSubSub.Note;
                                                        ListBOMDetail[k].Quantity03 = ListBOMDetail[k].Quantity02;
                                                        if (BOMDetailSubSub.Note == GlobalHelper.WIRE)
                                                        {
                                                            ListBOMDetail[k].QuantitySumActual = ListBOMDetail[k].QuantitySumActual / 1000;
                                                            ListBOMDetail[k].Quantity03 = ListBOMDetail[k].Quantity03 * 1000;
                                                        }
                                                    }
                                                    ListBOMDetail[k].QuantitySumCompare = ListBOMDetail[k].QuantitySumActual - ListBOMDetail[k].Quantity02;
                                                    ListBOMDetail[k].PercentSum = 0;
                                                    if (ListBOMDetail[k].QuantitySumActual > 0)
                                                    {
                                                        ListBOMDetail[k].PercentSum = ListBOMDetail[k].QuantitySumCompare / ListBOMDetail[k].QuantitySumActual * 100;
                                                    }
                                                }
                                                await _BOMDetailRepository.AddRangeAsync(ListBOMDetail);

                                                var BaseParameterBOM = new BaseParameter<BOM>();
                                                await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                var BaseParameterBOMDetailSync = new BaseParameter<BOMDetail>();
                await _BOMDetailService.SyncSQLAsync(BaseParameterBOMDetailSync);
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
        [Route("SaveByBOMRawMaterial20260723AndUploadFilesAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByBOMRawMaterial20260723AndUploadFilesAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        if (Request.Form.Files.Count > 0)
                        {
                            var ListRawMaterialCode = new List<string>();
                            var ListRawMaterialFileName = new List<string>();
                            var ListRawMaterialColumnName = new List<string>();
                            var ListRawMaterial_ECN = new List<string>();
                            var ListFileVersion = new List<(string FileName, string CellAddress, string? Version)>();
                            for (var FileIndex = 0; FileIndex < Request.Form.Files.Count; FileIndex++)
                            {
                                var file = Request.Form.Files[FileIndex];
                                if (file != null && file.Length > 0)
                                {
                                    using (var stream = file.OpenReadStream())
                                    using (ExcelPackage package = new ExcelPackage(stream))
                                    {
                                        if (package.Workbook.Worksheets.Count > 0)
                                        {
                                            ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                            if (workSheet != null)
                                            {
                                                var VersionCell = workSheet.Cells[1, 14];
                                                ListFileVersion.Add((file.FileName, VersionCell.Address, VersionCell.Value?.ToString()));
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 13].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 13].Value.ToString().Trim();
                                                }
                                                for (int i = 15; i < 100; i++)
                                                {
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        var MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        if (!string.IsNullOrEmpty(MaterialCode))
                                                        {
                                                            ListRawMaterialCode.Add(MaterialCode);
                                                            ListRawMaterialFileName.Add(file.FileName);
                                                            ListRawMaterialColumnName.Add(workSheet.Cells[1, i].Address);
                                                            ListRawMaterial_ECN.Add(ECN);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            var ValidateMessage = await _BOMService.ValidateBOMUploadL1AndECNAsync(ListRawMaterialCode, ListRawMaterial_ECN, ListRawMaterialFileName, ListRawMaterialColumnName, BaseParameter.CompanyID, ListFileVersion);
                            if (!string.IsNullOrEmpty(ValidateMessage))
                            {
                                result.StatusCode = 400;
                                result.Message = ValidateMessage;
                                return result;
                            }
                            for (var FileIndex = 0; FileIndex < Request.Form.Files.Count; FileIndex++)
                            {
                                var file = Request.Form.Files[FileIndex];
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
                                    BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                    URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                    var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                    using (var stream = new FileStream(physicalPath, FileMode.Create))
                                    {
                                        file.CopyTo(stream);
                                        BaseParameter.BaseModel.FileName = physicalPath;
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
                                                    string ECN = GlobalHelper.InitializationString;
                                                    if (workSheet.Cells[1, 13].Value != null)
                                                    {
                                                        ECN = workSheet.Cells[1, 13].Value.ToString().Trim();
                                                    }
                                                    string Version = GlobalHelper.InitializationString;
                                                    if (workSheet.Cells[1, 14].Value != null)
                                                    {
                                                        Version = workSheet.Cells[1, 14].Value.ToString().Trim();
                                                    }
                                                    int CollumnIndex = 15;
                                                    var ListBOM = await _BOMService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                    var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                    var ListMaterialID = ListMaterial.Select(o => o.ID).Distinct().ToList();
                                                    var ListMaterialConvert = await _MaterialConvertRepository.GetByCondition(o => ListMaterialID.Contains(o.ParentID ?? 0) && o.Active == true && o.Quantity == null).ToListAsync();
                                                    var ListCompany = await _CompanyRepository.GetAllToListAsync();
                                                    var ListMembership = await _MembershipRepository.GetAllToListAsync();
                                                    var Membership = ListMembership.Where(o => o.ID == BaseParameter.MembershipID).FirstOrDefault();
                                                    var ListBOMParent = new List<BOM>();
                                                    var ListBOMParentAdd = new List<BOM>();
                                                    var ListBOMParentUpdate = new List<BOM>();
                                                    for (int i = CollumnIndex; i < 100; i++)
                                                    {
                                                        BOM BOM = new BOM();
                                                        if (workSheet.Cells[1, i].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            BOM.MaterialCode = BOM.MaterialCode.Trim();
                                                            BOM.Code = ECN;
                                                            BOM.Version = Version;
                                                            var Material = new Material();
                                                            var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                            if (MaterialConvert == null)
                                                            {
                                                                Material = ListMaterial.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                            }
                                                            else
                                                            {
                                                                Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                            }
                                                            if (Material == null)
                                                            {
                                                                Material = new Material();
                                                                Material.CompanyID = BaseParameter.CompanyID;
                                                                Material.Active = true;
                                                                Material.CategoryMaterialID = 10;
                                                                Material.Code = BOM.MaterialCode;
                                                                await _MaterialRepository.AddAsync(Material);
                                                                ListMaterial.Add(Material);
                                                            }
                                                            if (Material != null && Material.ID > 0)
                                                            {
                                                                BOM.MaterialID = Material.ID;
                                                                BOM.MaterialName = Material.Name;
                                                                var BOMCheck = ListBOM.Where(o => o.MaterialCode == BOM.MaterialCode && o.Code == BOM.Code && o.Version == BOM.Version).FirstOrDefault();
                                                                if (BOMCheck != null && BOMCheck.ID > 0)
                                                                {
                                                                    BOM = BOMCheck;
                                                                    Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                    ListBOMParentUpdate.Add(BOM);
                                                                }
                                                                else
                                                                {
                                                                    Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                    ListBOMParentAdd.Add(BOM);
                                                                    ListBOM.Add(BOM);
                                                                }
                                                            }
                                                        }
                                                    }
                                                    result.Count = await _BOMRepository.AddRangeAsync(ListBOMParentAdd);
                                                    result.Count = await _BOMRepository.UpdateRangeAsync(ListBOMParentUpdate);
                                                    ListBOMParent.AddRange(ListBOMParentAdd);
                                                    ListBOMParent.AddRange(ListBOMParentUpdate);

                                                    var ListBOMID = ListBOMParent.Select(o => o.ID).Distinct().ToList();
                                                    var ListBOMMaterialID = ListBOMParent.Select(o => o.MaterialID).Distinct().ToList();
                                                    var ListBOMCode = ListBOMParent.Select(o => o.Code).Distinct().ToList();
                                                    var ListBOMActive = await _BOMRepository.GetByCondition(o => o.ParentID == null && !ListBOMID.Contains(o.ID) && o.CompanyID == BaseParameter.CompanyID && ListBOMMaterialID.Contains(o.MaterialID) && ListBOMCode.Contains(o.Code)).ToListAsync();
                                                    for (var j = 0; j < ListBOMActive.Count; j++)
                                                    {
                                                        ListBOMActive[j].Active = false;
                                                    }
                                                    await _BOMRepository.UpdateRangeAsync(ListBOMActive);

                                                    var ListBOMFile = new List<BOMFile>();
                                                    foreach (var BOM in ListBOMParent)
                                                    {
                                                        var BOMFile = new BOMFile();
                                                        BOMFile.UpdateDate = GlobalHelper.InitializationDateTime;
                                                        BOMFile.UpdateUserID = BaseParameter.MembershipID;
                                                        BOMFile.UpdateUserCode = Membership.UserName;
                                                        BOMFile.UpdateUserName = Membership.Name;
                                                        BOMFile.FileName = URLFile;
                                                        BOMFile.ParentID = BOM.ID;
                                                        BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                        ListBOMFile.Add(BOMFile);
                                                    }
                                                    result.Count = await _BOMFileRepository.AddRangeAsync(ListBOMFile);

                                                    var ListBOMDetailSubUpdate = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                    for (var j = 0; j < ListBOMDetailSubUpdate.Count; j++)
                                                    {
                                                        ListBOMDetailSubUpdate[j].CompanyID = 0;
                                                        ListBOMDetailSubUpdate[j].Active = false;
                                                        ListBOMDetailSubUpdate[j].ParentID = -1;
                                                    }
                                                    result.Count = await _BOMDetailRepository.UpdateRangeAsync(ListBOMDetailSubUpdate);

                                                    var ListBOMDetail = new List<BOMDetail>();
                                                    for (int i = CollumnIndex; i < 100; i++)
                                                    {
                                                        BOM BOM = new BOM();
                                                        if (workSheet.Cells[1, i].Value != null)
                                                        {
                                                            BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                        }
                                                        if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                        {
                                                            BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                            if (BOM != null && BOM.ID > 0)
                                                            {
                                                                for (int j = 2; j <= totalRows; j++)
                                                                {
                                                                    if (workSheet.Cells[j, i].Value != null)
                                                                    {
                                                                        var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                        if (!string.IsNullOrEmpty(Value))
                                                                        {
                                                                            var BOMDetail = new BOMDetail();
                                                                            if (workSheet.Cells["E" + j].Value != null)
                                                                            {
                                                                                BOMDetail.MaterialCode02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                                BOMDetail.Name = BOMDetail.MaterialCode02;
                                                                            }
                                                                            if (!string.IsNullOrEmpty(BOMDetail.MaterialCode02))
                                                                            {
                                                                                if (workSheet.Cells["F" + j].Value != null)
                                                                                {
                                                                                    BOMDetail.Description = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                                }
                                                                                if (workSheet.Cells["G" + j].Value != null)
                                                                                {
                                                                                    try
                                                                                    {
                                                                                        BOMDetail.Quantity02 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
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
                                                                                        BOMDetail.QuantityActual = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                                                    }
                                                                                    catch (Exception ex)
                                                                                    {
                                                                                        string mes = ex.Message;
                                                                                    }
                                                                                }
                                                                                if (workSheet.Cells["I" + j].Value != null)
                                                                                {
                                                                                    BOMDetail.CategoryUnitName02 = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                                                }
                                                                                if (workSheet.Cells["J" + j].Value != null)
                                                                                {
                                                                                    BOMDetail.Display = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                                                }
                                                                                if (workSheet.Cells["K" + j].Value != null)
                                                                                {
                                                                                    BOMDetail.Code = workSheet.Cells["K" + j].Value.ToString().Trim();
                                                                                }
                                                                                if (workSheet.Cells["L" + j].Value != null)
                                                                                {
                                                                                    BOMDetail.MaterialCodeRoot = workSheet.Cells["L" + j].Value.ToString().Trim();
                                                                                }
                                                                                if (workSheet.Cells["A" + j].Value != null)
                                                                                {
                                                                                    BOMDetail.Vehicle = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                                                }
                                                                                if (workSheet.Cells["B" + j].Value != null)
                                                                                {
                                                                                    BOMDetail.Family = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                                                }
                                                                                if (!string.IsNullOrEmpty(BOMDetail.Code))
                                                                                {
                                                                                    if (!string.IsNullOrEmpty(BOMDetail.CategoryUnitName02))
                                                                                    {
                                                                                        var Material = new Material();
                                                                                        var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                                                        if (MaterialConvert == null)
                                                                                        {
                                                                                            Material = ListMaterial.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                                                        }
                                                                                        if (Material == null)
                                                                                        {
                                                                                            Material = new Material();
                                                                                            Material.CompanyID = BaseParameter.CompanyID;
                                                                                            Material.Active = true;
                                                                                            Material.CategoryMaterialID = 9;
                                                                                            Material.Code = BOMDetail.MaterialCode02;
                                                                                            await _MaterialRepository.AddAsync(Material);
                                                                                            ListMaterial.Add(Material);
                                                                                        }
                                                                                        if (Material != null && Material.ID > 0)
                                                                                        {
                                                                                            BOMDetail.MaterialID02 = Material.ID;
                                                                                            BOMDetail.Active = true;
                                                                                            BOMDetail.SortOrder = ListBOMDetail.Count + 10;
                                                                                            BOMDetail.ParentID = BOM.ID;
                                                                                            BOMDetail.ParentName = BOM.MaterialCode;
                                                                                            BOMDetail.QuantityActual = BOMDetail.QuantityActual ?? BOMDetail.Quantity02;
                                                                                            ListBOMDetail.Add(BOMDetail);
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
                                                    var ListBOMSub = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                    var ListBOMSubID = ListBOMSub.Select(o => o.ID).Distinct().ToList();
                                                    var ListBOMDetailSub = await _BOMDetailRepository.GetByCondition(o => ListBOMSubID.Contains(o.ParentID ?? 0)).ToListAsync();

                                                    for (var k = 0; k < ListBOMDetail.Count; k++)
                                                    {
                                                        var ListBOMDetailSubSub = ListBOMDetailSub.Where(o => o.MaterialID02 == ListBOMDetail[k].MaterialID02).ToList();
                                                        ListBOMDetail[k].QuantitySumActual = 0;
                                                        if (ListBOMDetailSubSub.Count > 0)
                                                        {
                                                            ListBOMDetail[k].QuantitySumActual = ListBOMDetailSubSub.Sum(o => o.Quantity02) ?? 0;
                                                            var BOMDetailSubSub = ListBOMDetailSubSub[0];
                                                            ListBOMDetail[k].Note = BOMDetailSubSub.Note;
                                                            ListBOMDetail[k].Quantity03 = ListBOMDetail[k].Quantity02;
                                                            if (BOMDetailSubSub.Note == GlobalHelper.WIRE)
                                                            {
                                                                ListBOMDetail[k].QuantitySumActual = ListBOMDetail[k].QuantitySumActual / 1000;
                                                                ListBOMDetail[k].Quantity03 = ListBOMDetail[k].Quantity03 * 1000;
                                                            }
                                                        }
                                                        ListBOMDetail[k].QuantitySumCompare = ListBOMDetail[k].QuantitySumActual - ListBOMDetail[k].Quantity02;
                                                        ListBOMDetail[k].PercentSum = 0;
                                                        if (ListBOMDetail[k].QuantitySumActual > 0)
                                                        {
                                                            ListBOMDetail[k].PercentSum = ListBOMDetail[k].QuantitySumCompare / ListBOMDetail[k].QuantitySumActual * 100;
                                                        }
                                                    }
                                                    await _BOMDetailRepository.AddRangeAsync(ListBOMDetail);

                                                    var BaseParameterBOM = new BaseParameter<BOM>();
                                                    await _BOMService.SyncBOMBySQLAsync(BaseParameterBOM);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                var BaseParameterBOMDetailSync = new BaseParameter<BOMDetail>();
                await _BOMDetailService.SyncSQLAsync(BaseParameterBOMDetailSync);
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
        [Route("SaveByBOMRawMaterial20260707AndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByBOMRawMaterial20260707AndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            string URLFile = GlobalHelper.InitializationString;
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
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
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                                URLFile = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                    BaseParameter.BaseModel.FileName = physicalPath;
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
                                                string ECN = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 13].Value != null)
                                                {
                                                    ECN = workSheet.Cells[1, 13].Value.ToString().Trim();
                                                }
                                                string Version = GlobalHelper.InitializationString;
                                                if (workSheet.Cells[1, 14].Value != null)
                                                {
                                                    Version = workSheet.Cells[1, 14].Value.ToString().Trim();
                                                }
                                                int CollumnIndex = 15;
                                                var ListBOM = await _BOMService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                                var ListMaterialConvert = await _MaterialConvertRepository.GetAllToListAsync();
                                                var ListCompany = await _CompanyRepository.GetAllToListAsync();
                                                var ListMembership = await _MembershipRepository.GetAllToListAsync();
                                                var Membership = ListMembership.Where(o => o.ID == BaseParameter.MembershipID).FirstOrDefault();
                                                var ListBOMParent = new List<BOM>();
                                                var ListBOMParentAdd = new List<BOM>();
                                                var ListBOMParentUpdate = new List<BOM>();
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM.MaterialCode = BOM.MaterialCode.Trim();
                                                        BOM.Code = ECN;
                                                        BOM.Version = Version;
                                                        var Material = new Material();
                                                        var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        if (MaterialConvert == null)
                                                        {
                                                            Material = ListMaterial.Where(o => o.Code == BOM.MaterialCode).FirstOrDefault();
                                                        }
                                                        else
                                                        {
                                                            Material = ListMaterial.Where(o => o.ID == MaterialConvert.ParentID).FirstOrDefault();
                                                        }
                                                        if (Material == null)
                                                        {
                                                            Material = new Material();
                                                            Material.CompanyID = BaseParameter.CompanyID;
                                                            Material.Active = true;
                                                            Material.CategoryMaterialID = 10;
                                                            Material.Code = BOM.MaterialCode;
                                                            await _MaterialRepository.AddAsync(Material);
                                                            ListMaterial.Add(Material);
                                                        }
                                                        if (Material != null && Material.ID > 0)
                                                        {
                                                            BOM.MaterialID = Material.ID;
                                                            BOM.MaterialName = Material.Name;
                                                            var BOMCheck = ListBOM.Where(o => o.MaterialCode == BOM.MaterialCode && o.Code == BOM.Code && o.Version == BOM.Version).FirstOrDefault();
                                                            if (BOMCheck != null && BOMCheck.ID > 0)
                                                            {
                                                                BOM = BOMCheck;
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentUpdate.Add(BOM);
                                                            }
                                                            else
                                                            {
                                                                Initialization2026(BOM, BaseParameter.CompanyID, BaseParameter.MembershipID, ListCompany, ListMembership);
                                                                ListBOMParentAdd.Add(BOM);
                                                                ListBOM.Add(BOM);
                                                            }
                                                        }
                                                    }
                                                }
                                                await _BOMRepository.AddRangeAsync(ListBOMParentAdd);
                                                await _BOMRepository.UpdateRangeAsync(ListBOMParentUpdate);
                                                ListBOMParent.AddRange(ListBOMParentAdd);
                                                ListBOMParent.AddRange(ListBOMParentUpdate);

                                                var ListBOMID = ListBOMParent.Select(o => o.ID).Distinct().ToList();
                                                var ListBOMMaterialID = ListBOMParent.Select(o => o.MaterialID).Distinct().ToList();
                                                var ListBOMCode = ListBOMParent.Select(o => o.Code).Distinct().ToList();
                                                var ListBOMActive = await _BOMRepository.GetByCondition(o => o.ParentID == null && !ListBOMID.Contains(o.ID) && o.CompanyID == BaseParameter.CompanyID && ListBOMMaterialID.Contains(o.MaterialID) && ListBOMCode.Contains(o.Code)).ToListAsync();
                                                for (var j = 0; j < ListBOMActive.Count; j++)
                                                {
                                                    ListBOMActive[j].Active = false;
                                                }
                                                await _BOMRepository.UpdateRangeAsync(ListBOMActive);

                                                var ListBOMFile = new List<BOMFile>();
                                                foreach (var BOM in ListBOMParent)
                                                {
                                                    var BOMFile = new BOMFile();
                                                    BOMFile.UpdateDate = GlobalHelper.InitializationDateTime;
                                                    BOMFile.UpdateUserID = BaseParameter.MembershipID;
                                                    BOMFile.UpdateUserCode = Membership.UserName;
                                                    BOMFile.UpdateUserName = Membership.Name;
                                                    BOMFile.FileName = URLFile;
                                                    BOMFile.ParentID = BOM.ID;
                                                    BOMFile.UpdateUserID = BOM.UpdateUserID;
                                                    ListBOMFile.Add(BOMFile);
                                                }
                                                await _BOMFileRepository.AddRangeAsync(ListBOMFile);

                                                //var ListBOMDetailSubUpdate = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                //for (var j = 0; j < ListBOMDetailSubUpdate.Count; j++)
                                                //{
                                                //    ListBOMDetailSubUpdate[j].CompanyID = 0;
                                                //    ListBOMDetailSubUpdate[j].Active = false;
                                                //    ListBOMDetailSubUpdate[j].ParentID = -1;
                                                //}
                                                //await _BOMDetailRepository.UpdateRangeAsync(ListBOMDetailSubUpdate);

                                                var ListBOMDetail = new List<BOMDetail>();
                                                for (int i = CollumnIndex; i < 100; i++)
                                                {
                                                    BOM BOM = new BOM();
                                                    if (workSheet.Cells[1, i].Value != null)
                                                    {
                                                        BOM.MaterialCode = workSheet.Cells[1, i].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOM.MaterialCode))
                                                    {
                                                        BOM = ListBOMParent.Where(o => o.MaterialCode == BOM.MaterialCode).FirstOrDefault();
                                                        if (BOM != null && BOM.ID > 0)
                                                        {
                                                            for (int j = 2; j <= totalRows; j++)
                                                            {
                                                                if (workSheet.Cells[j, i].Value != null)
                                                                {
                                                                    var Value = workSheet.Cells[j, i].Value.ToString().Trim();
                                                                    if (!string.IsNullOrEmpty(Value))
                                                                    {
                                                                        var BOMDetail = new BOMDetail();
                                                                        if (workSheet.Cells["E" + j].Value != null)
                                                                        {
                                                                            BOMDetail.MaterialCode02 = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                                        }
                                                                        if (!string.IsNullOrEmpty(BOMDetail.MaterialCode02))
                                                                        {
                                                                            if (workSheet.Cells["F" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Description = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["G" + j].Value != null)
                                                                            {
                                                                                try
                                                                                {
                                                                                    BOMDetail.Quantity02 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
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
                                                                                    BOMDetail.QuantityActual = decimal.Parse(workSheet.Cells["H" + j].Value.ToString().Trim());
                                                                                }
                                                                                catch (Exception ex)
                                                                                {
                                                                                    string mes = ex.Message;
                                                                                }
                                                                            }
                                                                            if (workSheet.Cells["I" + j].Value != null)
                                                                            {
                                                                                BOMDetail.CategoryUnitName02 = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["J" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Display = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["K" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Code = workSheet.Cells["K" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["L" + j].Value != null)
                                                                            {
                                                                                BOMDetail.MaterialCodeRoot = workSheet.Cells["L" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["A" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Vehicle = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                                            }
                                                                            if (workSheet.Cells["B" + j].Value != null)
                                                                            {
                                                                                BOMDetail.Family = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                                            }
                                                                            var Material = new Material();
                                                                            var MaterialConvert = ListMaterialConvert.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                                            if (MaterialConvert == null)
                                                                            {
                                                                                Material = ListMaterial.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                                            }
                                                                            else
                                                                            {
                                                                                Material = ListMaterial.Where(o => o.Code == BOMDetail.MaterialCode02).FirstOrDefault();
                                                                            }
                                                                            if (Material == null)
                                                                            {
                                                                                Material = new Material();
                                                                                Material.CompanyID = BaseParameter.CompanyID;
                                                                                Material.Active = true;
                                                                                Material.CategoryMaterialID = 9;
                                                                                Material.Code = BOMDetail.MaterialCode02;
                                                                                await _MaterialRepository.AddAsync(Material);
                                                                                ListMaterial.Add(Material);
                                                                            }
                                                                            if (Material != null && Material.ID > 0)
                                                                            {
                                                                                BOMDetail.MaterialID02 = Material.ID;
                                                                                BOMDetail.Active = true;
                                                                                BOMDetail.SortOrder = ListBOMDetail.Count + 10;
                                                                                BOMDetail.ParentID = BOM.ID;
                                                                                BOMDetail.ParentName = BOM.MaterialCode;
                                                                                ListBOMDetail.Add(BOMDetail);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                var ListBOMSub = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                                                var ListBOMSubID = ListBOMSub.Select(o => o.ID).Distinct().ToList();
                                                var ListBOMDetailSub = await _BOMDetailRepository.GetByCondition(o => ListBOMSubID.Contains(o.ParentID ?? 0)).ToListAsync();

                                                for (var k = 0; k < ListBOMDetail.Count; k++)
                                                {
                                                    var ListBOMDetailSubSub = ListBOMDetailSub.Where(o => o.MaterialID02 == ListBOMDetail[k].MaterialID02).ToList();
                                                    ListBOMDetail[k].QuantitySumActual = 0;
                                                    if (ListBOMDetailSubSub.Count > 0)
                                                    {
                                                        ListBOMDetail[k].QuantitySumActual = ListBOMDetailSubSub.Sum(o => o.Quantity02) ?? 0;
                                                        var BOMDetailSubSub = ListBOMDetailSubSub[0];
                                                        ListBOMDetail[k].Note = BOMDetailSubSub.Note;
                                                        ListBOMDetail[k].Quantity03 = ListBOMDetail[k].Quantity02;
                                                        if (BOMDetailSubSub.Note == GlobalHelper.WIRE)
                                                        {
                                                            ListBOMDetail[k].QuantitySumActual = ListBOMDetail[k].QuantitySumActual / 1000;
                                                            ListBOMDetail[k].Quantity03 = ListBOMDetail[k].Quantity03 * 1000;
                                                        }
                                                    }
                                                    ListBOMDetail[k].QuantitySumCompare = ListBOMDetail[k].QuantitySumActual - ListBOMDetail[k].Quantity02;
                                                    ListBOMDetail[k].PercentSum = 0;
                                                    if (ListBOMDetail[k].QuantitySumActual > 0)
                                                    {
                                                        ListBOMDetail[k].PercentSum = ListBOMDetail[k].QuantitySumCompare / ListBOMDetail[k].QuantitySumActual * 100;
                                                    }
                                                }
                                                foreach (var BOMDetail in ListBOMDetail)
                                                {
                                                    var BaseParameterBOMDetail = new BaseParameter<BOMDetail>();
                                                    BaseParameterBOMDetail.BaseModel = BOMDetail;
                                                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetail);
                                                }
                                                //await _BOMDetailRepository.AddRangeAsync(ListBOMDetail);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                var BaseParameterBOMDetailSync = new BaseParameter<BOMDetail>();
                await _BOMDetailService.SyncSQLAsync(BaseParameterBOMDetailSync);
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
        [Route("SaveByHookRackAndUploadFileAsync")]
        public virtual async Task<BaseResult<BOM>> SaveByHookRackAndUploadFileAsync()
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = new BOM();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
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
                            BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + file.FileName;
                            var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                            using (var stream = new FileStream(physicalPath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                                BaseParameter.BaseModel.FileName = physicalPath;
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
                                            List<trackmtim> Listtrackmtim = new List<trackmtim>();
                                            for (int i = 2; i < totalRows; i++)
                                            {
                                                var trackmtim = new trackmtim();
                                                if (workSheet.Cells["A" + i].Value != null)
                                                {
                                                    trackmtim.BARCODE_NM = workSheet.Cells["A" + i].Value.ToString().Trim();
                                                }
                                                Listtrackmtim.Add(trackmtim);
                                            }
                                            if (Listtrackmtim.Count > 0)
                                            {
                                                var ListtrackmtimBARCODE_NM = Listtrackmtim.Select(o => o.BARCODE_NM).ToList();
                                                var Parameter = string.Join("','", ListtrackmtimBARCODE_NM);
                                                Parameter = "'" + Parameter + "'";
                                                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(16);
                                                List<trackmtim> ListtrackmtimF1 = new List<trackmtim>();
                                                string sql = @"select * from trackmtim WHERE BARCODE_NM in (" + Parameter + ")";
                                                DataSet ds = await HelperMySQL.MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                                for (int i = 0; i < ds.Tables.Count; i++)
                                                {
                                                    DataTable dt = ds.Tables[i];
                                                    ListtrackmtimF1.AddRange(SQLHelper.ToList<trackmtim>(dt));
                                                }

                                                var ListtrackmtimLEAD_NM = ListtrackmtimF1.Select(o => o.LEAD_NM).ToList();
                                                Parameter = string.Join("','", ListtrackmtimLEAD_NM);
                                                Parameter = "'" + Parameter + "'";
                                                var DateRACKDTM = new DateTime(2025, 10, 24);
                                                var RACKDTM = DateRACKDTM.ToString("yyyy-MM-dd 23:59:59");
                                                List<trackmtim> ListtrackmtimF11 = new List<trackmtim>();
                                                sql = @"select * from trackmtim WHERE LEAD_NM in (" + Parameter + ") AND RACKCODE not in ('OUTPUT') AND RACKDTM <= '" + RACKDTM + "'";
                                                ds = await HelperMySQL.MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                                for (int i = 0; i < ds.Tables.Count; i++)
                                                {
                                                    DataTable dt = ds.Tables[i];
                                                    ListtrackmtimF11.AddRange(SQLHelper.ToList<trackmtim>(dt));
                                                }

                                                var ListtrackmtimTRACK_IDX = ListtrackmtimF11.Select(o => o.TRACK_IDX).ToList();
                                                Parameter = string.Join(",", ListtrackmtimTRACK_IDX);
                                                sql = @"DELETE FROM trackmtim WHERE TRACK_IDX in (" + Parameter + ")";
                                                string sqlResult = await HelperMySQL.MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                                                //foreach (var trackmtim in ListtrackmtimF11)
                                                //{
                                                //    sql = @"DELETE FROM trackmtim WHERE TRACK_IDX='" + trackmtim.TRACK_IDX + "'";
                                                //    string sqlResult = await HelperMySQL.MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);
                                                //}


                                                //var DateRACKDTM = new DateTime(2026, 4, 10);
                                                //var RACKDTM = DateRACKDTM.ToString("yyyy-MM-dd HH:mm:ss");
                                                //foreach (var trackmtim in ListtrackmtimF1)
                                                //{
                                                //    sql = @"UPDATE trackmtim SET RACKDTM = '" + RACKDTM + "' WHERE BARCODE_NM='" + trackmtim.BARCODE_NM + "'";
                                                //    string sqlResult = await HelperMySQL.MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);
                                                //}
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
        [HttpGet]
        [Route("BOMCreateAutoAsync")]
        public virtual async Task<BaseResult<BOM>> BOMCreateAutoAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = new BaseParameter<BOM>();
                result = await _BOMService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("CreateAutoAsync")]
        public virtual async Task<BaseResult<BOM>> CreateAutoAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncRADInfoByCompanyIDAsync")]
        public virtual async Task<BaseResult<BOM>> SyncRADInfoByCompanyIDAsync(
            [FromForm] long CompanyID, [FromServices] ICompanyService CompanyService)
        {
            if (CompanyID <= 0)
            {
                return new BaseResult<BOM> { StatusCode = 400, Message = "Vui lòng chọn công ty trước khi đồng bộ từ RAD." };
            }

            if (!long.TryParse(User.FindFirst("ID")?.Value, out var MembershipID) || MembershipID <= 0)
            {
                return new BaseResult<BOM> { StatusCode = 403, Message = "Không xác định được tài khoản có quyền đồng bộ từ RAD." };
            }

            var Companies = await CompanyService.GetByMembershipID_ActiveToListAsync(
                new BaseParameter<Company> { MembershipID = MembershipID, Active = true });
            if (Companies.List?.Any(o => o.ID == CompanyID) != true)
            {
                return new BaseResult<BOM> { StatusCode = 403, Message = "Bạn không có quyền đồng bộ từ RAD cho công ty này." };
            }

            return await _BOMService.SyncRADInfoByCompanyIDAsync(CompanyID);
        }
        [HttpPost]
        [Route("GetByCode_MaterialCodeToListAsync")]
        public virtual async Task<BaseResult<BOM>> GetByCode_MaterialCodeToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GetByCode_MaterialCodeToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_Code_MaterialCodeToListAsync")]
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_Code_MaterialCodeToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GetByCompanyID_Code_MaterialCodeToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_SearchStringToListAsync")]
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_SearchStringToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GetByCompanyID_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_PageAndPageSizeToListAsync")]
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_PageAndPageSizeToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GetByCompanyID_PageAndPageSizeToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_PageAndPageSizeToListAsync20261217")]
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_PageAndPageSizeToListAsync20261217()
        {
            var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
            return await _BOMService.GetByCompanyID_PageAndPageSizeToListAsync20261217(BaseParameter);
        }
        [HttpPost]
        [Route("ExportBOMLeadByIDToExcelAsync")]
        public virtual async Task<BaseResult<BOM>> ExportBOMLeadByIDToExcelAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.ExportBOMLeadByIDToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ExportBOMLeadByECNToExcelAsync")]
        public virtual async Task<BaseResult<BOM>> ExportBOMLeadByECNToExcelAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.ExportBOMLeadByECNToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ExportBOMByCompanyIDToExcelAsync")]
        public virtual async Task<BaseResult<BOM>> ExportBOMByCompanyIDToExcelAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.ExportBOMByCompanyIDToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync")]
        public virtual async Task<BaseResult<BOM>> GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncFinishGoodsListOftrackmtimAsync")]
        public virtual async Task<BaseResult<BOM>> SyncFinishGoodsListOftrackmtimAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.SyncFinishGoodsListOftrackmtimAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("Update2026Async")]
        public virtual async Task<BaseResult<BOM>> Update2026Async()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.Update2026Async(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncERPToMESByIDAsync")]
        public virtual async Task<BaseResult<BOM>> SyncERPToMESByIDAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.SyncERPToMESByIDAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("GetByIDAsync")]
        public override async Task<BaseResult<BOM>> GetByIDAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GetByIDAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDToListAsync")]
        public override async Task<BaseResult<BOM>> GetByParentIDToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByParentIDAndEmptyToListAsync")]
        public override async Task<BaseResult<BOM>> GetByParentIDAndEmptyToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                result = await _BOMService.GetByParentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByApprovalPartNoL1ToListAsync")]
        public virtual async Task<BaseResult<BOM>> GetByApprovalPartNoL1ToListAsync()
        {
            var result = new BaseResult<BOM>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOM>>(Request.Form["BaseParameter"]);
                var membershipIdValue = User.Claims.FirstOrDefault(claim => claim.Type == "ID")?.Value;
                if (!long.TryParse(membershipIdValue, out var membershipId) || membershipId <= 0)
                {
                    result.StatusCode = 401;
                    result.Message = "Unauthorized";
                    return result;
                }

                var membership = await _MembershipRepository
                    .GetByCondition(item => item.ID == membershipId)
                    .Select(item => new { item.UserName })
                    .FirstOrDefaultAsync();
                if (string.IsNullOrWhiteSpace(membership?.UserName))
                {
                    result.StatusCode = 401;
                    result.Message = "Unauthorized";
                    return result;
                }

                result = await _BOMService.GetByApprovalPartNoL1ToListAsync(BaseParameter, membership.UserName);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

