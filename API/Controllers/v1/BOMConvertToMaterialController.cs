using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMConvertToMaterialController : BaseController<BOMConvertToMaterial, IBOMConvertToMaterialService>
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMConvertToMaterialService _BOMConvertToMaterialService;
        private readonly IBOMConvertToMaterialDetailRepository _BOMConvertToMaterialDetailRepository;
        private static readonly System.Text.Json.JsonSerializerOptions NdjsonSerializerOptions = new(System.Text.Json.JsonSerializerDefaults.Web);

        public BOMConvertToMaterialController(IBOMConvertToMaterialService BOMConvertToMaterialService
            , IWebHostEnvironment WebHostEnvironment
            , IBOMConvertToMaterialDetailRepository BOMConvertToMaterialDetailRepository


            ) : base(BOMConvertToMaterialService, WebHostEnvironment)
        {
            _BOMConvertToMaterialService = BOMConvertToMaterialService;
            _WebHostEnvironment = WebHostEnvironment;
            _BOMConvertToMaterialDetailRepository = BOMConvertToMaterialDetailRepository;
        }
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<BOMConvertToMaterial>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            result.BaseModel = new BOMConvertToMaterial();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMConvertToMaterial>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0 && BaseParameter.MembershipID > 0)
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
                                string controllerName = this.GetType().Name;
                                string fileExtension = Path.GetExtension(file.FileName);

                                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                                bool isFolderExists = System.IO.Directory.Exists(folderPath);
                                if (!isFolderExists)
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }
                                BaseParameter.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + controllerName + "-" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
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
                                                    var BOMConvertToMaterial = new BOMConvertToMaterial();

                                                    if (workSheet.Cells["A" + j].Value != null)
                                                    {
                                                        BOMConvertToMaterial.MaterialCode = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                    }
                                                    if (workSheet.Cells["C" + j].Value != null)
                                                    {
                                                        BOMConvertToMaterial.BOMECN = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(BOMConvertToMaterial.MaterialCode))
                                                    {
                                                        if (workSheet.Cells["B" + j].Value != null)
                                                        {
                                                            try
                                                            {
                                                                BOMConvertToMaterial.Quantity = int.Parse(workSheet.Cells["B" + j].Value.ToString().Trim());
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                string mes = ex.Message;
                                                            }
                                                        }
                                                        if (BOMConvertToMaterial.Quantity > 0)
                                                        {
                                                            BOMConvertToMaterial.Code = Code;
                                                            BOMConvertToMaterial.UpdateUserID = BaseParameter.MembershipID;
                                                            BOMConvertToMaterial.CompanyID = BaseParameter.CompanyID;
                                                            var BaseParameterBOMConvertToMaterial = new BaseParameter<BOMConvertToMaterial>();
                                                            BaseParameterBOMConvertToMaterial.BaseModel = BOMConvertToMaterial;
                                                            BaseParameterBOMConvertToMaterial.Active = BaseParameter.Active;
                                                            result = await _BOMConvertToMaterialService.SaveAsync(BaseParameterBOMConvertToMaterial);
                                                        }
                                                    }
                                                }
                                                result.Message = Code;
                                                var ListBOMConvertToMaterialDetail = new List<BOMConvertToMaterialDetail>();
                                                var ListBOMConvertToMaterialDetailSub = await _BOMConvertToMaterialDetailRepository.GetByCondition(o => o.Code == Code && o.ParentID > 0).ToListAsync();
                                                var ListBOMConvertToMaterialDetailSubMaterialCode = ListBOMConvertToMaterialDetailSub.Select(o => o.MaterialCode).Distinct().ToList();
                                                foreach (var MaterialCode in ListBOMConvertToMaterialDetailSubMaterialCode)
                                                {
                                                    var ListBOMConvertToMaterialDetailSubSub = ListBOMConvertToMaterialDetailSub.Where(o => o.MaterialCode == MaterialCode).ToList();
                                                    if (ListBOMConvertToMaterialDetailSubSub.Count > 0)
                                                    {
                                                        var BOMConvertToMaterialDetail = new BOMConvertToMaterialDetail();
                                                        BOMConvertToMaterialDetail.Code = Code;
                                                        BOMConvertToMaterialDetail.MaterialID = ListBOMConvertToMaterialDetailSubSub[0].MaterialID;
                                                        BOMConvertToMaterialDetail.MaterialCode = ListBOMConvertToMaterialDetailSubSub[0].MaterialCode;
                                                        BOMConvertToMaterialDetail.MaterialName = ListBOMConvertToMaterialDetailSubSub[0].MaterialName;
                                                        BOMConvertToMaterialDetail.Note = ListBOMConvertToMaterialDetailSubSub[0].Note;
                                                        BOMConvertToMaterialDetail.Quantity = ListBOMConvertToMaterialDetailSubSub.Sum(o => o.Quantity);
                                                        ListBOMConvertToMaterialDetail.Add(BOMConvertToMaterialDetail);
                                                    }
                                                }
                                                await _BOMConvertToMaterialDetailRepository.AddRangeAsync(ListBOMConvertToMaterialDetail);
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
        [Route("CreateBatchCode")]
        public BaseResult<BOMConvertToMaterial> CreateBatchCode()
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            result.Message = GlobalHelper.InitializationDateTimeCode;
            return result;
        }

        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync20261120")]
        public async Task<IActionResult> SaveAndUploadFileAsync20261120()
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            result.BaseModel = new BOMConvertToMaterial();
            string Code = string.Empty;
            Response.StatusCode = StatusCodes.Status200OK;
            Response.ContentType = "application/x-ndjson; charset=utf-8";
            Response.Headers["Cache-Control"] = "no-cache, no-transform";
            Response.Headers.Append("X-Accel-Buffering", "no");
            try
            {
                await Response.StartAsync();
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMConvertToMaterial>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null || BaseParameter.MembershipID == null || BaseParameter.MembershipID <= 0)
                {
                    await WriteNdjsonEventAsync(new { type = "error", message = "Thông tin người dùng không hợp lệ." });
                    return new EmptyResult();
                }

                // Frontend sinh mã đợt trước khi gọi để lưu cùng dữ liệu import.
                Code = !string.IsNullOrEmpty(BaseParameter.Code) ? BaseParameter.Code : GlobalHelper.InitializationDateTimeCode;
                if (Request.Form.Files.Count == 0)
                {
                    await WriteNdjsonEventAsync(new { type = "error", message = "Vui lòng chọn file Excel." });
                    return new EmptyResult();
                }

                var file = Request.Form.Files[0];
                if (file == null || file.Length == 0)
                {
                    await WriteNdjsonEventAsync(new { type = "error", message = "File Excel rỗng hoặc không hợp lệ." });
                    return new EmptyResult();
                }

                string modelName = BaseParameter.BaseModel.GetType().Name;
                string fileName = modelName + "-" + GlobalHelper.InitializationDateTimeCode0001 + "_" + Path.GetFileName(file.FileName);
                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, modelName);
                System.IO.Directory.CreateDirectory(folderPath);
                BaseParameter.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + modelName + "/" + fileName;
                var physicalPath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream, HttpContext.RequestAborted);
                }

                var fileLocation = new FileInfo(physicalPath);
                using (ExcelPackage package = new ExcelPackage(fileLocation))
                {
                    if (package.Workbook.Worksheets.Count == 0 || package.Workbook.Worksheets[1] == null)
                    {
                        await WriteNdjsonEventAsync(new { type = "error", message = "File Excel không có worksheet." });
                        return new EmptyResult();
                    }

                    ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                    int totalRows = workSheet.Dimension.Rows;
                    var ListBOMConvertToMaterial = new List<BOMConvertToMaterial>();
                    for (int j = 2; j <= totalRows; j++)
                    {
                        var BOMConvertToMaterial = new BOMConvertToMaterial();
                        if (workSheet.Cells["A" + j].Value != null)
                        {
                            BOMConvertToMaterial.MaterialCode = workSheet.Cells["A" + j].Value.ToString().Trim();
                        }
                        if (workSheet.Cells["C" + j].Value != null)
                        {
                            BOMConvertToMaterial.BOMECN = workSheet.Cells["C" + j].Value.ToString().Trim();
                        }
                        if (!string.IsNullOrEmpty(BOMConvertToMaterial.MaterialCode) && workSheet.Cells["B" + j].Value != null)
                        {
                            try
                            {
                                BOMConvertToMaterial.Quantity = int.Parse(workSheet.Cells["B" + j].Value.ToString().Trim());
                            }
                            catch (Exception)
                            {
                            }
                        }
                        if (!string.IsNullOrEmpty(BOMConvertToMaterial.MaterialCode) && BOMConvertToMaterial.Quantity > 0)
                        {
                            BOMConvertToMaterial.Code = Code;
                            BOMConvertToMaterial.UpdateUserID = BaseParameter.MembershipID;
                            BOMConvertToMaterial.CompanyID = BaseParameter.CompanyID;
                            BOMConvertToMaterial.FileName = BaseParameter.BaseModel.FileName;
                            ListBOMConvertToMaterial.Add(BOMConvertToMaterial);
                        }
                    }

                    await WriteNdjsonEventAsync(new { type = "progress", processed = 0, total = ListBOMConvertToMaterial.Count });
                    var BaseParameterBatch = new BaseParameter<BOMConvertToMaterial>
                    {
                        Active = BaseParameter.Active,
                        CompanyID = BaseParameter.CompanyID,
                        MembershipID = BaseParameter.MembershipID
                    };
                    result = await _BOMConvertToMaterialService.SaveAsync20261120(
                        BaseParameterBatch, ListBOMConvertToMaterial,
                        async (processed, total) =>
                        {
                            await WriteNdjsonEventAsync(new { type = "progress", processed, total });
                        });
                    result.Message = Code;
                    await WriteNdjsonEventAsync(new { type = "done", success = true, data = result, message = Code });
                }
            }
            catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
            {
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                await WriteNdjsonEventAsync(new { type = "error", message = ex.Message });
            }

            return new EmptyResult();
        }

        private async Task WriteNdjsonEventAsync(object eventData)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(eventData, NdjsonSerializerOptions);
            await Response.WriteAsync(json + "\n");
            await Response.Body.FlushAsync();
        }


        [HttpPost]
        [Route("ExportByCodeToExcelAsync")]
        public virtual async Task<BaseResult<BOMConvertToMaterial>> ExportByCodeToExcelAsync()
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMConvertToMaterial>>(Request.Form["BaseParameter"]);
                result = await _BOMConvertToMaterialService.ExportByCodeToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByBegin_EndToListAsync")]
        public virtual async Task<BaseResult<BOMConvertToMaterial>> GetByBegin_EndToListAsync()
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMConvertToMaterial>>(Request.Form["BaseParameter"]);
                result = await _BOMConvertToMaterialService.GetByBegin_EndToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
    }
}

