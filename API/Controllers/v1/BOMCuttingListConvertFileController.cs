namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertFileController : BaseController<BOMCuttingListConvertFile, IBOMCuttingListConvertFileService>
    {
        private const string UploadFolderName = "BOMCuttingListConvertFile";

        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMCuttingListConvertFileService _BOMCuttingListConvertFileService;
        private readonly IBOMCuttingListConvertCarModelService _BOMCuttingListConvertCarModelService;
        private readonly IBOMCuttingListConvertCuttingService _BOMCuttingListConvertCuttingService;

        public BOMCuttingListConvertFileController(IBOMCuttingListConvertFileService BOMCuttingListConvertFileService
            , IBOMCuttingListConvertCarModelService BOMCuttingListConvertCarModelService
            , IBOMCuttingListConvertCuttingService BOMCuttingListConvertCuttingService
            , IWebHostEnvironment WebHostEnvironment
            ) : base(BOMCuttingListConvertFileService, WebHostEnvironment)
        {
            _BOMCuttingListConvertFileService = BOMCuttingListConvertFileService;
            _BOMCuttingListConvertCarModelService = BOMCuttingListConvertCarModelService;
            _BOMCuttingListConvertCuttingService = BOMCuttingListConvertCuttingService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("GetAllWithConvertedToListAsync")]
        public virtual async Task<BaseResult<BOMCuttingListConvertFile>> GetAllWithConvertedToListAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertFile>>(Request.Form["BaseParameter"]);
                result = await _BOMCuttingListConvertFileService.GetAllWithConvertedToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        // Lấy danh sách distinct Description cho dropdown Type
        [HttpPost]
        [Route("GetDistinctDescriptionToListAsync")]
        public virtual async Task<IActionResult> GetDistinctDescriptionToListAsync()
        {
            try
            {
                var list = await _BOMCuttingListConvertFileService.GetDistinctDescriptionToListAsync();
                return Ok(new { Success = true, Data = list });
            }
            catch (Exception ex)
            {
                return Ok(new { Success = false, Error = ex.Message, Data = new List<string>() });
            }
        }

        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<BOMCuttingListConvertFile>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertFile>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (Request.Form.Files.Count > 0)
                    {
                        var file = Request.Form.Files[0];
                        if (file == null || file.Length == 0)
                        {
                            result.StatusCode = 400;
                            result.Message = "The selected file is empty.";
                            return result;
                        }

                        if (file != null && file.Length > 0)
                        {
                            string sanitizedFileName = Path.GetFileName(file.FileName);
                            if (string.IsNullOrWhiteSpace(sanitizedFileName))
                            {
                                result.StatusCode = 400;
                                result.Message = "The selected file name is invalid.";
                                return result;
                            }

                            // 1. Tính MD5 Hash từ nội dung file để kiểm tra trùng lặp
                            string fileHash;
                            using (var md5 = System.Security.Cryptography.MD5.Create())
                            {
                                using (var stream = file.OpenReadStream())
                                {
                                    byte[] hashBytes = await md5.ComputeHashAsync(stream);
                                    fileHash = BitConverter.ToString(hashBytes).Replace("-", "").ToUpperInvariant();
                                }
                            }

                            // 2. Tìm file đã có trong DB theo Hash (không phụ thuộc ParentID)
                            var existingFile = await _BOMCuttingListConvertFileService.GetByCodeAsync(fileHash);
                            if (existingFile != null)
                            {
                                // Trùng Hash chỉ cập nhật bản ghi file; không tạo lại dữ liệu chi tiết trong DB.
                                string existingPhysicalPath = GetCurrentServerPhysicalPath(existingFile.FileName);
                                string uploadedPhysicalPath = await SaveUploadedPhysicalFileAsync(file, sanitizedFileName);
                                existingFile.FileName = BuildUploadedFileUrl(sanitizedFileName);

                                existingFile.FileSize = GlobalHelper.GetFileSizeDisplay(file.Length);
                                // Cập nhật CarModelID nếu được truyền vào
                                if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.BOMCuttingListConvertCarModelID.HasValue && BaseParameter.BaseModel.BOMCuttingListConvertCarModelID.Value > 0)
                                {
                                    existingFile.BOMCuttingListConvertCarModelID = BaseParameter.BaseModel.BOMCuttingListConvertCarModelID.Value;
                                }

                                // Cập nhật L1ID và L1Code nếu được truyền vào
                                if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.BOMCuttingListConvertL1ID.HasValue && BaseParameter.BaseModel.BOMCuttingListConvertL1ID.Value > 0)
                                {
                                    existingFile.BOMCuttingListConvertL1ID = BaseParameter.BaseModel.BOMCuttingListConvertL1ID.Value;
                                }
                                if (BaseParameter.BaseModel != null && !string.IsNullOrEmpty(BaseParameter.BaseModel.L1Code))
                                {
                                    existingFile.L1Code = BaseParameter.BaseModel.L1Code;
                                }

                                existingFile.Name = sanitizedFileName;
                                existingFile.UpdateDate = DateTime.Now;
                                existingFile.UpdateUserID = BaseParameter.MembershipID;
                                BaseParameter.BaseModel = existingFile;
                                result = await _BOMCuttingListConvertFileService.UpdateAsync(BaseParameter);
                                if ((result.Count ?? 0) > 0 && !string.Equals(existingPhysicalPath, uploadedPhysicalPath, StringComparison.OrdinalIgnoreCase))
                                {
                                    DeletePhysicalFile(existingPhysicalPath);
                                }
                                result.BaseModel = existingFile;
                                result.Message = "File already exists in the system; file information was updated without reimporting detail data.";
                                result.StatusCode = 200;
                                return result;
                            }

                            // Trường hợp C: File mới hoàn toàn -> Ghi file vật lý và lưu DB mới
                            long FileSizeByte = file.Length;
                            BaseParameter.BaseModel.Code = fileHash;
                            BaseParameter.BaseModel.Name = sanitizedFileName;
                            BaseParameter.BaseModel.FileSize = GlobalHelper.GetFileSizeDisplay(FileSizeByte);
                            BaseParameter.BaseModel.ParentID = null;
                            BaseParameter.BaseModel.CompanyID = null;
                            BaseParameter.BaseModel.Active = true;
                            BaseParameter.BaseModel.UpdateUserID = BaseParameter.MembershipID;

                            await SaveUploadedPhysicalFileAsync(file, sanitizedFileName);
                            BaseParameter.BaseModel.FileName = BuildUploadedFileUrl(sanitizedFileName);
                        }
                    }
                    else
                    {
                        result.StatusCode = 400;
                        result.Message = "Please select a file to upload.";
                        return result;
                    }
                    result = await _BOMCuttingListConvertFileService.SaveAsync(BaseParameter);
                    result.Message = "File uploaded successfully.";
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
        [Route("ExportToExcelAsync")]
        public virtual async Task<BaseResult<BOMCuttingListConvertFile>> ExportToExcelAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertFile>>(Request.Form["BaseParameter"]);
                result = await _BOMCuttingListConvertFileService.ExportToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        // Đọc và so sánh 2 file Excel (File mới và File cũ tham khảo) từ Tab Compare
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("CompareExcelFilesAsync")]
        public virtual async Task<BaseResult<BOMCuttingListCompareResult>> CompareExcelFilesAsync()
        {
            var result = new BaseResult<BOMCuttingListCompareResult>();
            try
            {
                var newFile = Request.Form.Files["newFile"] ?? Request.Form.Files[0];
                var referenceFile = Request.Form.Files["referenceFile"];
                long? referenceFileID = null;
                if (long.TryParse(Request.Form["referenceFileID"], out long parsedReferenceFileID) && parsedReferenceFileID > 0)
                {
                    referenceFileID = parsedReferenceFileID;
                }

                if (newFile == null || newFile.Length == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Please select a New File.";
                    return result;
                }

                if ((referenceFile == null || referenceFile.Length == 0) && !referenceFileID.HasValue)
                {
                    result.StatusCode = 400;
                    result.Message = "Please upload or select a Reference File from the system.";
                    return result;
                }

                long? carModelID = null;
                if (long.TryParse(Request.Form["carModelID"], out long parsedCarModelID))
                {
                    carModelID = parsedCarModelID;
                }

                long? l1ID = null;
                if (long.TryParse(Request.Form["l1ID"], out long parsedL1ID))
                {
                    l1ID = parsedL1ID;
                }

                string? selectedSuffix = Request.Form["selectedSuffix"].FirstOrDefault()?.Trim();
                long? selectedSuffixDataSourceID = long.TryParse(Request.Form["selectedSuffixDataSourceID"], out long parsedSuffixDataSourceID)
                    ? parsedSuffixDataSourceID
                    : null;
                string? selectedProject = Request.Form["selectedProject"].FirstOrDefault()?.Trim();
                string? selectedItem = Request.Form["selectedItem"].FirstOrDefault()?.Trim();
                string? selectedGroup = Request.Form["selectedGroup"].FirstOrDefault()?.Trim();

                // Thực hiện so sánh 2 file Excel và trích xuất dữ liệu trong bộ nhớ bằng EPPlus Service.
                using (var newStream = newFile.OpenReadStream())
                {
                    if (referenceFile != null && referenceFile.Length > 0)
                    {
                        using var uploadedReferenceStream = referenceFile.OpenReadStream();
                        result = await _BOMCuttingListConvertFileService.CompareExcelFilesAsync(
                            newStream, newFile.FileName, uploadedReferenceStream, referenceFile.FileName, carModelID, l1ID, selectedSuffix, selectedSuffixDataSourceID, selectedProject, selectedItem, selectedGroup);
                    }
                    else
                    {
                        var existingFile = await _BOMCuttingListConvertFileService
                            .GetByCondition(fileItem => fileItem.ID == referenceFileID!.Value)
                            .FirstOrDefaultAsync();
                        if (existingFile == null)
                        {
                            result.StatusCode = 400;
                            result.Message = $"Không tìm thấy file tham khảo có ID = {referenceFileID.Value} trong database.";
                            return result;
                        }

                        if (!string.Equals(existingFile.Description, "CCL_CUSTOMER", StringComparison.OrdinalIgnoreCase))
                        {
                            result.StatusCode = 400;
                            result.Message = $"File '{existingFile.Name}' có loại '{existingFile.Description}', không phải CCL_CUSTOMER.";
                            return result;
                        }

                        string physicalPath = GetCurrentServerPhysicalPath(existingFile.FileName);
                        if (!System.IO.File.Exists(physicalPath))
                        {
                            result.StatusCode = 400;
                            result.Message = $"File vật lý '{existingFile.Name}' không tồn tại tại đường dẫn '{physicalPath}' trên server. Vui lòng upload lại từ máy tính.";
                            return result;
                        }

                        await using var existingReferenceStream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                        result = await _BOMCuttingListConvertFileService.CompareExcelFilesAsync(
                            newStream, newFile.FileName, existingReferenceStream, existingFile.Name ?? Path.GetFileName(physicalPath), carModelID, l1ID, selectedSuffix, selectedSuffixDataSourceID, selectedProject, selectedItem, selectedGroup);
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
        [Route("ConvertExcelFileAsync")]
        public virtual async Task<BaseResult<BOMCuttingListConvertConvertResult>> ConvertExcelFileAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertConvertResult>();
            try
            {
                var newFile = Request.Form.Files["newFile"] ?? Request.Form.Files.FirstOrDefault();
                if (newFile == null || newFile.Length == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Vui lòng chọn file mới.";
                    return result;
                }

                if (!long.TryParse(Request.Form["carModelID"], out long carModelID) || carModelID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Vui lòng chọn Car Model hợp lệ.";
                    return result;
                }

                string project = Request.Form["project"].ToString();
                string item = Request.Form["item"].ToString();
                if (string.IsNullOrWhiteSpace(project) || string.IsNullOrWhiteSpace(item))
                {
                    result.StatusCode = 400;
                    result.Message = "Project và Item không được để trống.";
                    return result;
                }

                using (var fileStream = newFile.OpenReadStream())
                {
                    result = await _BOMCuttingListConvertFileService.ConvertExcelFileAsync(
                        fileStream, newFile.FileName, carModelID, project, item);
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        // Đọc File mới và trả về danh sách mã L1 được xếp hạng theo dữ liệu Car Model.
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("GetReferenceFileSuggestionsAsync")]
        public virtual async Task<BaseResult<BOMCuttingListConvertFileSuggestionResult>> GetReferenceFileSuggestionsAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertFileSuggestionResult>();
            try
            {
                var newFile = Request.Form.Files["newFile"] ?? Request.Form.Files.FirstOrDefault();
                if (newFile == null || newFile.Length == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Vui lòng chọn File mới.";
                    return result;
                }

                if (!long.TryParse(Request.Form["carModelID"], out long carModelID) || carModelID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Vui lòng chọn Car Model.";
                    return result;
                }

                await using var newFileStream = newFile.OpenReadStream();
                result = await _BOMCuttingListConvertFileService.GetReferenceFileSuggestionsAsync(
                    newFileStream, newFile.FileName, carModelID);
            }
            catch (Exception exception)
            {
                result.StatusCode = 500;
                result.Message = exception.Message;
            }

            return result;
        }

        // Upload và validate 43 cột chuẩn cho file Data Source từ Tab Data Source
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("UploadDataSourceFileAsync")]
        public virtual async Task<BaseResult<BOMCuttingListConvertFile>> UploadDataSourceFileAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertFile>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertFile>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter is null.";
                    return result;
                }

                if (Request.Form.Files.Count == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Please select a file to upload.";
                    return result;
                }

                var file = Request.Form.Files[0];
                if (file == null || file.Length == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "The selected file is empty.";
                    return result;
                }

                string sanitizedFileName = Path.GetFileName(file.FileName);
                if (string.IsNullOrWhiteSpace(sanitizedFileName))
                {
                    result.StatusCode = 400;
                    result.Message = "The selected file name is invalid.";
                    return result;
                }

                // 1. Validate bắt buộc phải chọn Car Model (Dòng xe) cho file Data Source
                if (BaseParameter.BaseModel == null || BaseParameter.BaseModel.BOMCuttingListConvertCarModelID == null || BaseParameter.BaseModel.BOMCuttingListConvertCarModelID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Please select a Car Model before uploading Data Source file.";
                    return result;
                }

                // 2. Validate cấu trúc 43 cột đầu tiên (A -> AQ) của file Data Source bằng EPPlus
                using (var stream = file.OpenReadStream())
                {
                    var validation = _BOMCuttingListConvertFileService.ValidateDataSourceFile(stream, file.FileName);
                    if (!validation.Success)
                    {
                        result.StatusCode = 400;
                        result.Message = validation.ErrorMessage;
                        return result;
                    }
                }

                // 3. Tính MD5 Hash từ nội dung file để kiểm tra trùng lặp
                string fileHash;
                using (var md5 = System.Security.Cryptography.MD5.Create())
                {
                    using (var stream = file.OpenReadStream())
                    {
                        byte[] hashBytes = await md5.ComputeHashAsync(stream);
                        fileHash = BitConverter.ToString(hashBytes).Replace("-", "").ToUpperInvariant();
                    }
                }

                // 4. Lấy thông tin Car Model để lấy Name gán vào ParentName
                long carModelID = BaseParameter.BaseModel.BOMCuttingListConvertCarModelID.Value;
                string carModelName = string.Empty;
                var carModel = await _BOMCuttingListConvertCarModelService.GetByCondition(o => o.ID == carModelID).FirstOrDefaultAsync();
                if (carModel != null)
                {
                    carModelName = carModel.Name ?? string.Empty;
                }

                long fileID = 0;

                 // 5. Chỉ đối chiếu Hash với các Data Source đang Active của Car Model hiện tại.
                   var activeDataSourceFiles = await _BOMCuttingListConvertFileService
                       .GetByCondition(o => o.BOMCuttingListConvertCarModelID == carModelID
                           && o.Description == "DATA_SOURCE"
                           && o.Active == true)
                       .ToListAsync();
                   var existingFile = activeDataSourceFiles.FirstOrDefault(o =>
                       string.Equals(o.Code, fileHash, StringComparison.OrdinalIgnoreCase));
                   bool isExistingFile = existingFile != null;
                   var uploadedFileModel = BaseParameter.BaseModel;
                   if (existingFile == null)
                   {
                       // Khi hash thay đổi, chỉ tắt các Data Source đang hiển thị của đúng Car Model này.
                       if (activeDataSourceFiles.Count > 0)
                      {
                          DateTime softDeleteDate = DateTime.Now;
                          foreach (var activeDataSourceFile in activeDataSourceFiles)
                          {
                              activeDataSourceFile.Active = false;
                              activeDataSourceFile.UpdateDate = softDeleteDate;
                              activeDataSourceFile.UpdateUserID = BaseParameter.MembershipID;
                          }

                          foreach (var activeDataSourceFile in activeDataSourceFiles)
                          {
                              BaseParameter.BaseModel = activeDataSourceFile;
                              await _BOMCuttingListConvertFileService.UpdateAsync(BaseParameter);
                          }
                      }

                      BaseParameter.BaseModel = uploadedFileModel;
                  }
                    if (existingFile != null)
                    {
                       fileID = existingFile.ID;
                       string existingPhysicalPath = GetCurrentServerPhysicalPath(existingFile.FileName);
                       string uploadedPhysicalPath = await SaveUploadedPhysicalFileAsync(file, sanitizedFileName);
                       existingFile.BOMCuttingListConvertCarModelID = carModelID;
                       existingFile.Description = "DATA_SOURCE";
                       existingFile.Active = true;
                      existingFile.FileSize = GlobalHelper.GetFileSizeDisplay(file.Length);
                      existingFile.Name = sanitizedFileName;
                      existingFile.FileName = BuildUploadedFileUrl(sanitizedFileName);
                      existingFile.UpdateDate = DateTime.Now;
                      existingFile.UpdateUserID = BaseParameter.MembershipID;
                      BaseParameter.BaseModel = existingFile;
                      result = await _BOMCuttingListConvertFileService.UpdateAsync(BaseParameter);
                      if ((result.Count ?? 0) > 0 && !string.Equals(existingPhysicalPath, uploadedPhysicalPath, StringComparison.OrdinalIgnoreCase))
                      {
                          DeletePhysicalFile(existingPhysicalPath);
                      }
                }
                else
                {
                    // 6. File mới hoàn toàn -> Ghi file vật lý và lưu DB với Description = 'DATA_SOURCE' và BOMCuttingListConvertCarModelID
                    long FileSizeByte = file.Length;
                     BaseParameter.BaseModel.Code = fileHash;
                     BaseParameter.BaseModel.Name = sanitizedFileName;
                    BaseParameter.BaseModel.Description = "DATA_SOURCE";
                    BaseParameter.BaseModel.FileSize = GlobalHelper.GetFileSizeDisplay(FileSizeByte);
                    BaseParameter.BaseModel.ParentID = null;
                    BaseParameter.BaseModel.CompanyID = null;
                    BaseParameter.BaseModel.Active = true;
                    BaseParameter.BaseModel.UpdateUserID = BaseParameter.MembershipID;

                     await SaveUploadedPhysicalFileAsync(file, sanitizedFileName);
                     BaseParameter.BaseModel.FileName = BuildUploadedFileUrl(sanitizedFileName);

                    result = await _BOMCuttingListConvertFileService.SaveAsync(BaseParameter);
                    fileID = result.BaseModel != null ? result.BaseModel.ID : 0;
                }

                // 7. Chỉ đồng bộ dữ liệu chi tiết khi đây là Hash mới.
                if (!isExistingFile)
                {
                    using (var stream = file.OpenReadStream())
                    {
                        int insertedCount = await _BOMCuttingListConvertCuttingService.SyncFromExcelStreamAsync(stream, fileID, carModelID, carModelName, BaseParameter.MembershipID);
                        result.Message = $"Uploaded successfully. Added {insertedCount} new rows into Cutting list.";
                    }
                }
                else
                {
                    result.Message = "Data Source file already exists; file information was updated without reimporting detail data.";
                }
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        // Lấy đường dẫn vật lý của file trên server hiện tại từ URL đã lưu trong DB.
        private string GetCurrentServerPhysicalPath(string? fileUrl)
        {
            string fileName = string.Empty;
            if (!string.IsNullOrWhiteSpace(fileUrl))
            {
                if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var fileUri))
                {
                    fileName = Path.GetFileName(fileUri.LocalPath);
                }
                else
                {
                    fileName = Path.GetFileName(fileUrl);
                }
            }

            return Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload!, UploadFolderName, fileName);
        }

        // Lưu đè file vật lý theo tên upload đã chuẩn hóa và trả về đường dẫn trên server hiện tại.
        private async Task<string> SaveUploadedPhysicalFileAsync(IFormFile file, string sanitizedFileName)
        {
            string fileName = Path.GetFileName(sanitizedFileName);
            string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload!, UploadFolderName);
            Directory.CreateDirectory(folderPath);

            string physicalPath = Path.Combine(folderPath, fileName);
            await using var fileStream = new FileStream(physicalPath, FileMode.Create);
            await file.CopyToAsync(fileStream);
            return physicalPath;
        }

        private void DeletePhysicalFile(string physicalPath)
        {
            try
            {
                if (System.IO.File.Exists(physicalPath))
                {
                    System.IO.File.Delete(physicalPath);
                }
            }
            catch (Exception)
            {
            }
        }

        // Tạo URL công khai tương ứng với file đã lưu trên server hiện tại.
        private string BuildUploadedFileUrl(string fileName)
        {
            return GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + UploadFolderName + "/" + fileName;
        }
    }
}
