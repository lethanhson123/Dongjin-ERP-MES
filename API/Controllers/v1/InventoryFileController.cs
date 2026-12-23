namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class InventoryFileController : BaseController<InventoryFile, IInventoryFileService>
    {
        private readonly IInventoryFileService _InventoryFileService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IInventoryDetailBarcodeRepository _InventoryDetailBarcodeRepository;
        public InventoryFileController(IInventoryFileService InventoryFileService
            , IWebHostEnvironment WebHostEnvironment
            , IInventoryDetailBarcodeRepository InventoryDetailBarcodeRepository
            ) : base(InventoryFileService, WebHostEnvironment)
        {
            _InventoryFileService = InventoryFileService;
            _WebHostEnvironment = WebHostEnvironment;
            _InventoryDetailBarcodeRepository = InventoryDetailBarcodeRepository;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFilesAsync")]
        public override async Task<BaseResult<InventoryFile>> SaveAndUploadFilesAsync()
        {
            var result = new BaseResult<InventoryFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryFile>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null && BaseParameter.BaseModel != null && BaseParameter.BaseModel.ParentID > 0)
                {
                    if (Request.Form.Files.Count > 0)
                    {
                        for (int i = 0; i < Request.Form.Files.Count; i++)
                        {
                            BaseParameter.BaseModel.ID = 0;
                            var file = Request.Form.Files[i];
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
                                result = await _InventoryFileService.SaveAsync(BaseParameter);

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
                                                var ListInventoryDetailBarcode = await _InventoryDetailBarcodeRepository.GetByParentIDToListAsync(BaseParameter.BaseModel.ParentID.Value);
                                                var ListInventoryDetailBarcodeAdd = new List<InventoryDetailBarcode>();
                                                for (int j = 4; j <= totalRows; j++)
                                                {
                                                    var InventoryDetailBarcode = new InventoryDetailBarcode();
                                                    InventoryDetailBarcode.Date01 = GlobalHelper.InitializationDateTime;
                                                    if (workSheet.Cells["A" + j].Value != null)
                                                    {
                                                        try
                                                        {
                                                            var DateTime = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                            InventoryDetailBarcode.Date01 = GlobalHelper.CovertStringToDateTime(DateTime);
                                                            InventoryDetailBarcode.Date01 = new DateTime(InventoryDetailBarcode.Date01.Value.Year, InventoryDetailBarcode.Date01.Value.Month, InventoryDetailBarcode.Date01.Value.Day, GlobalHelper.InitializationDateTime.Hour, GlobalHelper.InitializationDateTime.Minute, GlobalHelper.InitializationDateTime.Second);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            string msg = ex.Message;
                                                        }
                                                    }
                                                    if (workSheet.Cells["B" + j].Value != null)
                                                    {
                                                        try
                                                        {
                                                            InventoryDetailBarcode.Week = int.Parse(workSheet.Cells["B" + j].Value.ToString().Trim());
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            string msg = ex.Message;
                                                        }
                                                    }
                                                    if (workSheet.Cells["C" + j].Value != null)
                                                    {
                                                        InventoryDetailBarcode.MaterialName = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                        InventoryDetailBarcode.MaterialName = InventoryDetailBarcode.MaterialName.Replace("(", "");
                                                        InventoryDetailBarcode.MaterialName = InventoryDetailBarcode.MaterialName.Replace(")", "");
                                                        InventoryDetailBarcode.MaterialName = InventoryDetailBarcode.MaterialName.Replace(" ", "");
                                                        InventoryDetailBarcode.MaterialName = InventoryDetailBarcode.MaterialName.ToUpper();
                                                    }
                                                    if (workSheet.Cells["D" + j].Value != null)
                                                    {
                                                        InventoryDetailBarcode.Note = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["E" + j].Value != null)
                                                    {
                                                        InventoryDetailBarcode.CategoryUnitName = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["F" + j].Value != null)
                                                    {
                                                        try
                                                        {
                                                            InventoryDetailBarcode.Quantity01 = decimal.Parse(workSheet.Cells["F" + j].Value.ToString().Trim());
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            string msg = ex.Message;
                                                        }
                                                    }
                                                    if (workSheet.Cells["G" + j].Value != null)
                                                    {
                                                        try
                                                        {
                                                            InventoryDetailBarcode.Quantity02 = decimal.Parse(workSheet.Cells["G" + j].Value.ToString().Trim());
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            string msg = ex.Message;
                                                        }
                                                    }
                                                    if (workSheet.Cells["H" + j].Value != null)
                                                    {
                                                        InventoryDetailBarcode.CategoryLocationName = workSheet.Cells["H" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["I" + j].Value != null)
                                                    {
                                                        InventoryDetailBarcode.UpdateUserName01 = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["J" + j].Value != null)
                                                    {
                                                        InventoryDetailBarcode.UpdateUserName02 = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["K" + j].Value != null)
                                                    {
                                                        InventoryDetailBarcode.UpdateUserName03 = workSheet.Cells["K" + j].Value.ToString().Trim();
                                                    }
                                                    InventoryDetailBarcode.UpdateUserID = BaseParameter.BaseModel.UpdateUserID;
                                                    InventoryDetailBarcode.Active = true;
                                                    InventoryDetailBarcode.ParentID = BaseParameter.BaseModel.ParentID;
                                                    InventoryDetailBarcode.Barcode = InventoryDetailBarcode.MaterialName + "$$" + InventoryDetailBarcode.Week;
                                                    var InventoryDetailBarcodeCheck = ListInventoryDetailBarcode.Where(o => o.ParentID == InventoryDetailBarcode.ParentID && o.Week == InventoryDetailBarcode.Week).FirstOrDefault();
                                                    if (InventoryDetailBarcodeCheck == null)
                                                    {
                                                        ListInventoryDetailBarcode.Add(InventoryDetailBarcode);
                                                        ListInventoryDetailBarcodeAdd.Add(InventoryDetailBarcode);
                                                    }
                                                }
                                                await _InventoryDetailBarcodeRepository.AddRangeAsync(ListInventoryDetailBarcodeAdd);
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
        //[HttpPost]
        //[RequestSizeLimit(512 * 1024 * 1024)]
        //[Route("SaveAndUploadFilesAsync")]
        //public override async Task<BaseResult<InventoryFile>> SaveAndUploadFilesAsync()
        //{
        //    var result = new BaseResult<InventoryFile>();
        //    try
        //    {
        //        var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryFile>>(Request.Form["BaseParameter"]);
        //        if (BaseParameter != null && BaseParameter.BaseModel != null && BaseParameter.BaseModel.ParentID > 0)
        //        {
        //            if (Request.Form.Files.Count > 0)
        //            {
        //                for (int i = 0; i < Request.Form.Files.Count; i++)
        //                {
        //                    BaseParameter.BaseModel.ID = 0;
        //                    var file = Request.Form.Files[i];
        //                    if (file == null || file.Length == 0)
        //                    {
        //                    }
        //                    if (file != null)
        //                    {
        //                        string fileExtension = Path.GetExtension(file.FileName);
        //                        BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
        //                        if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Name))
        //                        {
        //                            BaseParameter.BaseModel.FileName = GlobalHelper.SetName(BaseParameter.BaseModel.Name) + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
        //                        }
        //                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
        //                        bool isFolderExists = System.IO.Directory.Exists(folderPath);
        //                        if (!isFolderExists)
        //                        {
        //                            System.IO.Directory.CreateDirectory(folderPath);
        //                        }
        //                        var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
        //                        using (var stream = new FileStream(physicalPath, FileMode.Create))
        //                        {
        //                            file.CopyTo(stream);
        //                            BaseParameter.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
        //                        }
        //                        result = await _InventoryFileService.SaveAsync(BaseParameter);

        //                        FileInfo fileLocation = new FileInfo(physicalPath);
        //                        if (fileLocation.Length > 0)
        //                        {
        //                            using (ExcelPackage package = new ExcelPackage(fileLocation))
        //                            {
        //                                if (package.Workbook.Worksheets.Count > 0)
        //                                {
        //                                    ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
        //                                    if (workSheet != null)
        //                                    {
        //                                        int totalRows = workSheet.Dimension.Rows;
        //                                        var ListInventoryDetailBarcode = await _InventoryDetailBarcodeRepository.GetByParentIDToListAsync(BaseParameter.BaseModel.ParentID.Value);
        //                                        var ListInventoryDetailBarcodeAdd = new List<InventoryDetailBarcode>();
        //                                        var ListInventoryDetailBarcodeUpdate = new List<InventoryDetailBarcode>();
        //                                        for (int j = 2; j <= totalRows; j++)
        //                                        {
        //                                            var InventoryDetailBarcode = new InventoryDetailBarcode();

        //                                            if (workSheet.Cells["B" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.Week = int.Parse(workSheet.Cells["B" + j].Value.ToString().Trim());
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["C" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.FileName = workSheet.Cells["C" + j].Value.ToString().Trim();
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["D" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.MaterialName = workSheet.Cells["D" + j].Value.ToString().Trim();
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["F" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.Barcode = workSheet.Cells["F" + j].Value.ToString().Trim();
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["G" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.CategoryLocationName = workSheet.Cells["G" + j].Value.ToString().Trim();
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["H" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.Description = workSheet.Cells["H" + j].Value.ToString().Trim();
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["I" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.Note = workSheet.Cells["I" + j].Value.ToString().Trim();
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["J" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.Quantity = decimal.Parse(workSheet.Cells["J" + j].Value.ToString().Trim());
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["K" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.Quantity01 = decimal.Parse(workSheet.Cells["K" + j].Value.ToString().Trim());
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["L" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.QuantityGAP01 = decimal.Parse(workSheet.Cells["L" + j].Value.ToString().Trim());
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["M" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    var DateTime = workSheet.Cells["M" + j].Value.ToString().Trim();
        //                                                    InventoryDetailBarcode.Date01 = GlobalHelper.CovertStringToDateTime(DateTime);
        //                                                    InventoryDetailBarcode.Date01 = new DateTime(InventoryDetailBarcode.Date01.Value.Year, InventoryDetailBarcode.Date01.Value.Month, InventoryDetailBarcode.Date01.Value.Day, GlobalHelper.InitializationDateTime.Hour, GlobalHelper.InitializationDateTime.Minute, GlobalHelper.InitializationDateTime.Second);
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            if (workSheet.Cells["N" + j].Value != null)
        //                                            {
        //                                                try
        //                                                {
        //                                                    InventoryDetailBarcode.UpdateUserCode = workSheet.Cells["N" + j].Value.ToString().Trim();
        //                                                }
        //                                                catch (Exception ex)
        //                                                {
        //                                                    string msg = ex.Message;
        //                                                }
        //                                            }
        //                                            InventoryDetailBarcode.ParentID = BaseParameter.BaseModel.ParentID;
        //                                            InventoryDetailBarcode.Active = false;
        //                                            if (InventoryDetailBarcode.Quantity01 > 0)
        //                                            {
        //                                                InventoryDetailBarcode.Active = true;
        //                                            }
        //                                            var InventoryDetailBarcodeCheck = ListInventoryDetailBarcode.Where(o => o.Barcode == InventoryDetailBarcode.Barcode).FirstOrDefault();
        //                                            if (InventoryDetailBarcodeCheck != null && InventoryDetailBarcodeCheck.ID > 0)
        //                                            {
        //                                                InventoryDetailBarcode.ID = InventoryDetailBarcodeCheck.ID;
        //                                                ListInventoryDetailBarcodeUpdate.Add(InventoryDetailBarcode);
        //                                            }
        //                                            else
        //                                            {
        //                                                ListInventoryDetailBarcodeAdd.Add(InventoryDetailBarcode);
        //                                            }
        //                                        }
        //                                        await _InventoryDetailBarcodeRepository.AddRangeAsync(ListInventoryDetailBarcodeAdd);
        //                                        await _InventoryDetailBarcodeRepository.UpdateRangeAsync(ListInventoryDetailBarcodeUpdate);
        //                                    }
        //                                }
        //                            }
        //                        }

        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.Message;
        //    }
        //    return result;
        //}
    }
}

