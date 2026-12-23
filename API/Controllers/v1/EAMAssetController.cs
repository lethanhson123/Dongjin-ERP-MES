using OfficeOpenXml;
using System.Data;
using System.IO.Compression;
using HelperMySQL;
using Helper;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMAssetController : BaseController<EAMAsset, IEAMAssetService>
    {
        private readonly IEAMAssetService _EAMAssetService;
        private readonly IEAMAssetImageService _EAMAssetImageService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly Context.Context.Context _erpContext;
        private readonly IMESMaintenanceHistoryService _mesMaintenanceHistoryService;
        private readonly IEAMAssetTransferService _EAMAssetTransferService;
        public EAMAssetController(IEAMAssetService EAMAssetService, IEAMAssetImageService EAMAssetImageService,
            IWebHostEnvironment WebHostEnvironment, Context.Context.Context erpContext,
            IMESMaintenanceHistoryService mesMaintenanceHistoryService,
            IEAMAssetTransferService EAMAssetTransferService)
            : base(EAMAssetService, WebHostEnvironment)
        {
            _EAMAssetService = EAMAssetService;
            _EAMAssetImageService = EAMAssetImageService;
            _WebHostEnvironment = WebHostEnvironment;
            _erpContext = erpContext;
            _mesMaintenanceHistoryService = mesMaintenanceHistoryService;
            _EAMAssetTransferService = EAMAssetTransferService;
        }

        [HttpGet]
        [Route("GetMESMaintenanceHistory")]
        public async Task<MESMaintenanceHistoryResult> GetMESMaintenanceHistory(
            [FromQuery] long assetId,
            [FromQuery] long? companyId = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            [FromQuery] string? keyword = null,
            [FromQuery] int page = 0,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                if (assetId <= 0)
                {
                    return new MESMaintenanceHistoryResult
                    {
                        StatusCode = 400,
                        Message = "Invalid AssetID.",
                        Page = Math.Max(0, page),
                        PageSize = Math.Clamp(pageSize, 1, 100)
                    };
                }

                return await _mesMaintenanceHistoryService.GetByAssetAsync(
                    assetId,
                    companyId,
                    fromDate,
                    toDate,
                    keyword,
                    page,
                    pageSize);
            }
            catch (Exception ex)
            {
                return new MESMaintenanceHistoryResult
                {
                    StatusCode = 500,
                    Message = ex.Message,
                    AssetID = assetId,
                    Page = Math.Max(0, page),
                    PageSize = Math.Clamp(pageSize, 1, 100)
                };
            }
        }

        // ── Edge-case guards: Override SaveAsync ──────────────────────────────
        [HttpPost]
        [Route("SaveAsync")]
        public override async Task<BaseResult<EAMAsset>> SaveAsync()
        {
            var result = new BaseResult<EAMAsset>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                var bm = BaseParameter?.BaseModel;
                if (bm == null)
                {
                    result.StatusCode = 400;
                    result.Message = "Invalid request body";
                    return result;
                }

                // 0. Name is required
                if (string.IsNullOrWhiteSpace(bm.Name))
                {
                    result.StatusCode = 400;
                    result.Message = "Asset name is required.";
                    return result;
                }

                // 1. Duplicate Code check (only for new assets or when Code changed)
                var code = bm.Code ?? bm.AssetCode;
                if (!string.IsNullOrWhiteSpace(code))
                {
                    var isNew = bm.ID == 0 || bm.ID == null;
                    var existing = await _EAMAssetService.GetByCondition(
                        a => a.Active == true && (a.Code == code || a.AssetCode == code)).ToListAsync();
                    if (isNew && existing.Count > 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Asset code '{code}' already exists.";
                        return result;
                    }
                    if (!isNew && existing.Any(a => a.ID != bm.ID))
                    {
                        result.StatusCode = 400;
                        result.Message = $"Asset code '{code}' already exists.";
                        return result;
                    }
                }

                // 2. Negative PurchasePrice guard
                if (bm.PurchasePrice.HasValue && bm.PurchasePrice.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Purchase price cannot be negative.";
                    return result;
                }

                // 2b. Truncate string fields to match DB column limits
                const int maxVarchar2000 = 2000;
                const int maxVarchar200 = 200;
                const int maxVarchar100 = 100;
                if (!string.IsNullOrEmpty(bm.Description) && bm.Description.Length > maxVarchar2000)
                    bm.Description = bm.Description.Substring(0, maxVarchar2000);
                if (!string.IsNullOrEmpty(bm.Note) && bm.Note.Length > maxVarchar2000)
                    bm.Note = bm.Note.Substring(0, maxVarchar2000);
                if (!string.IsNullOrEmpty(bm.Name) && bm.Name.Length > maxVarchar200)
                    bm.Name = bm.Name.Substring(0, maxVarchar200);
                if (!string.IsNullOrEmpty(bm.Model) && bm.Model.Length > maxVarchar200)
                    bm.Model = bm.Model.Substring(0, maxVarchar200);
                if (!string.IsNullOrEmpty(bm.SerialNumber) && bm.SerialNumber.Length > maxVarchar100)
                    bm.SerialNumber = bm.SerialNumber.Substring(0, maxVarchar100);
                if (!string.IsNullOrEmpty(bm.Supplier) && bm.Supplier.Length > 150)
                    bm.Supplier = bm.Supplier.Substring(0, 150);
                if (!string.IsNullOrEmpty(bm.NameEn) && bm.NameEn.Length > maxVarchar200)
                    bm.NameEn = bm.NameEn.Substring(0, maxVarchar200);
                if (!string.IsNullOrEmpty(bm.DeclarationNumber) && bm.DeclarationNumber.Length > maxVarchar100)
                    bm.DeclarationNumber = bm.DeclarationNumber.Substring(0, maxVarchar100);

                // 3. Default AssetType to DJG if null/empty
                if (string.IsNullOrWhiteSpace(bm.AssetType))
                    bm.AssetType = "DJG";

                // 4. XSS sanitization
                bm.Name = SanitizeXss(bm.Name);
                bm.Model = SanitizeXss(bm.Model);
                bm.SerialNumber = SanitizeXss(bm.SerialNumber);
                bm.Note = SanitizeXss(bm.Note);
                bm.Description = SanitizeXss(bm.Description);
                bm.Supplier = SanitizeXss(bm.Supplier);
                bm.CustomerName = SanitizeXss(bm.CustomerName);
                bm.CustomerAssetCode = SanitizeXss(bm.CustomerAssetCode);
                bm.NameEn = SanitizeXss(bm.NameEn);
                bm.DeclarationNumber = SanitizeXss(bm.DeclarationNumber);

                result = await _EAMAssetService.SaveAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// Build asset query with all filters (search, status, category, assetType, department, location).
        /// </summary>
        private IQueryable<EAMAsset> BuildFilteredQuery(BaseParameter<EAMAsset> bp)
        {
            var query = _EAMAssetService.GetByCondition(o => o.Active == true);

            // CompanyID filter — chỉ show asset của company đang login
            if (bp.CompanyID != null && bp.CompanyID > 0)
            {
                var cid = bp.CompanyID.Value;
                query = query.Where(o => o.CompanyID == cid);
            }

            // Search filter
            if (!string.IsNullOrEmpty(bp.SearchString))
            {
                var search = bp.SearchString.ToLower();
                query = query.Where(o =>
                    (!string.IsNullOrEmpty(o.Code) && o.Code.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(o.Name) && o.Name.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(o.AssetCode) && o.AssetCode.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(o.SerialNumber) && o.SerialNumber.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(o.DjgCode) && o.DjgCode.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(o.CurrentUserName) && o.CurrentUserName.ToLower().Contains(search)) ||
                    (o.CurrentUserID != null && o.CurrentUserID.ToString().Contains(search))
                );
            }

            // Status filter
            if (!string.IsNullOrEmpty(bp.BaseModel.Status))
            {
                var status = bp.BaseModel.Status.ToLower();
                query = query.Where(o => o.Status != null && o.Status.ToLower() == status);
            }

            // Category filter — Asset.Category stores the lookup item ID (e.g. "187"), not the name
            if (!string.IsNullOrEmpty(bp.BaseModel.Category))
            {
                var cat = bp.BaseModel.Category;
                query = query.Where(o => o.Category != null && o.Category == cat);
            }

            // AssetType filter (case-insensitive)
            if (!string.IsNullOrEmpty(bp.BaseModel.AssetType))
            {
                var at = bp.BaseModel.AssetType.ToLower();
                query = query.Where(o => o.AssetType != null && o.AssetType.ToLower() == at);
            }

            // Customer filter. New rows store the lookup Code in CustomerName;
            // include the localized/raw lookup name for legacy rows as well.
            if (!string.IsNullOrWhiteSpace(bp.BaseModel.CustomerName))
            {
                var customerValue = bp.BaseModel.CustomerName.Trim();
                var customer = _erpContext.EAMLookupItem
                    .Where(x => x.Active == true &&
                        (x.Category == "Customer" || x.Category == "customer") &&
                        (x.Code == customerValue || x.Name == customerValue ||
                         x.NameEn == customerValue || x.NameKr == customerValue))
                    .Select(x => new { x.Code, x.Name, x.NameEn, x.NameKr })
                    .FirstOrDefault();

                var customerValues = new[]
                {
                    customerValue,
                    customer?.Code,
                    customer?.Name,
                    customer?.NameEn,
                    customer?.NameKr
                }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!.Trim().ToLower())
                .Distinct()
                .ToArray();

                query = query.Where(o => o.CustomerName != null &&
                    customerValues.Contains(o.CustomerName.ToLower()));
            }

            // Department filter — resolve via ContactPerson → ContactDetail → ContactDepartment
            // Angular sends department Code (ASCII-safe) as CurrentUserName
            if (!string.IsNullOrEmpty(bp.BaseModel.CurrentUserName))
            {
                var deptCode = bp.BaseModel.CurrentUserName;
                var empCodes = GetEmployeeCodesByDepartmentCode(deptCode);
                if (empCodes.Count > 0)
                {
                    // Pomelo MySQL can't translate Contains() with parameter collections.
                    // Materialize filtered IDs first, then continue server-side.
                    var matchedIds = query
                        .Where(o => o.CurrentUserID != null)
                        .Select(o => new { o.ID, o.CurrentUserID })
                        .AsEnumerable()
                        .Where(o => empCodes.Contains(o.CurrentUserID!))
                        .Select(o => o.ID)
                        .ToList();
                    query = query.Where(o => matchedIds.Contains(o.ID));
                }
                else
                {
                    query = query.Where(o => false);
                }
            }

            // Group filter — EAMAsset.GroupID FK to EAMLookupCategory where IsGroup=1
            if (bp.BaseModel.GroupID.HasValue && bp.BaseModel.GroupID.Value > 0)
                query = query.Where(o => o.GroupID == bp.BaseModel.GroupID.Value);

            // Location filter — Angular sends location lookup item ID (number as string)
            if (!string.IsNullOrEmpty(bp.BaseModel.CurrentLocationName) && int.TryParse(bp.BaseModel.CurrentLocationName, out var locId))
                query = query.Where(o => o.CurrentLocationID == locId);

            return query;
        }

        [HttpPost]
        [Route("UploadImages")]
        [RequestSizeLimit(512 * 1024 * 1024)]
        public virtual BaseResult<EAMAsset> UploadImages()
        {
            var result = new BaseResult<EAMAsset>();
            var insertErrors = new List<string>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                var assetId = BaseParameter?.ID > 0
                    ? BaseParameter.ID
                    : BaseParameter?.BaseModel?.ID;
                if (BaseParameter == null || assetId <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "A valid asset is required.";
                    return result;
                }
                BaseParameter.ID = assetId.Value;

                // Validate asset exists BEFORE checking files
                var BaseResult = _EAMAssetService.GetByIDAsync(BaseParameter).Result;
                if (BaseResult.BaseModel == null || BaseResult.BaseModel.ID <= 0)
                {
                    result.StatusCode = 404;
                    result.Message = "Asset was not found.";
                    return result;
                }

                if (Request.Form.Files.Count == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "At least one image is required.";
                    return result;
                }

                if (true)
                {
                    var asset = BaseResult.BaseModel;
                    var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                        { ".jpg", ".jpeg", ".png", ".gif" };
                    for (int i = 0; i < Request.Form.Files.Count; i++)
                    {
                        var file = Request.Form.Files[i];
                        if (file == null || file.Length <= 0)
                            continue;

                        string fileExtension = Path.GetExtension(file.FileName);
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            insertErrors.Add($"Unsupported image type: {fileExtension}");
                            continue;
                        }

                        string fileName = "Asset_" + asset.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + "_" + i + fileExtension.ToLowerInvariant();
                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, "Upload", "EAMAsset");
                        Directory.CreateDirectory(folderPath);
                        string physicalPath = Path.Combine(folderPath, fileName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                        string fileUrl = GetPublicSiteUrl() + "/Upload/EAMAsset/" + fileName;

                        try
                        {
                            var imageRecord = new Data.Model.EAMAssetImage
                            {
                                AssetID = asset.ID,
                                AssetName = asset.Name,
                                FileName = fileUrl,
                                Name = file.FileName,
                                Code = fileName,
                                Active = true,
                                CreateDate = DateTime.Now,
                                UpdateDate = DateTime.Now
                            };
                            var addResult = _EAMAssetImageService.AddAsync(new BaseParameter<Data.Model.EAMAssetImage> { BaseModel = imageRecord }).Result;
                            if (addResult?.StatusCode != 200 || addResult.Count.GetValueOrDefault() <= 0)
                            {
                                if (System.IO.File.Exists(physicalPath))
                                    System.IO.File.Delete(physicalPath);
                                insertErrors.Add($"Image '{file.FileName}' could not be saved.");
                            }
                        }
                        catch (Exception insertEx)
                        {
                            if (System.IO.File.Exists(physicalPath))
                                System.IO.File.Delete(physicalPath);
                            insertErrors.Add(insertEx.Message);
                        }
                    }
                    result.BaseModel = asset;
                    if (insertErrors.Count > 0)
                    {
                        result.StatusCode = 500;
                        result.Message = string.Join("; ", insertErrors);
                    }
                }
                else
                {
                    result.StatusCode = 404;
                    result.Message = "Asset was not found.";
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// Attach images to assets in bulk from a server-side manifest.
        /// The physical image files are expected to already exist under
        /// wwwroot/Upload/EAMAsset (written by the offline extraction script
        /// EAM_Angular/xls/import_asset_images.py that pulls pictures out of the
        /// original 'PKI/DJG ASSET 2017-2026.xlsx' files). This endpoint only
        /// resolves each item's asset code and inserts EAMAssetImage rows, so the
        /// 300 MB source workbook never has to travel over HTTP.
        ///
        /// Idempotent: a row is skipped when EAMAssetImage already has the same
        /// AssetID + stored file Code, so re-running does not duplicate images.
        /// </summary>
        public class AttachImportedImageItem
        {
            public string? Code { get; set; }
            /// <summary>Alternate identifiers for the same asset (e.g. accounting code vs
            /// customer asset code — the live DB may key PKI assets on either).</summary>
            public List<string>? AltCodes { get; set; }
            public string? FileName { get; set; }
            public string? ContentUrl { get; set; }
            public string? ImageName { get; set; }
        }

        public class AttachImportedImagesRequest
        {
            public string? UserName { get; set; }
            public List<AttachImportedImageItem> Items { get; set; } = new();
        }

        [HttpPost]
        [Route("AttachImportedImages")]
        [RequestSizeLimit(20 * 1024 * 1024)]
        public async Task<IActionResult> AttachImportedImages([FromBody] AttachImportedImagesRequest request)
        {
            var unmatched = new List<string>();
            var errors = new List<string>();
            int attached = 0, skipped = 0;

            try
            {
                if (request == null || request.Items == null || request.Items.Count == 0)
                    return BadRequest(new { success = false, message = "No items supplied.", attached = 0, skipped = 0, unmatched, errors });

                // Resolve the acting user for the audit stamp (same pattern as UploadExcelAssets).
                Membership importUser = null;
                if (!string.IsNullOrWhiteSpace(request.UserName))
                {
                    importUser = _erpContext.Membership.AsNoTracking()
                        .FirstOrDefault(m => m.UserName == request.UserName || m.Name == request.UserName);
                }

                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, "Upload", "EAMAsset");

                // Cache code -> asset so a file with many rows for one asset does not re-query.
                var assetByCode = new Dictionary<string, EAMAsset>(StringComparer.OrdinalIgnoreCase);

                var toAdd = new List<Data.Model.EAMAssetImage>();
                foreach (var item in request.Items)
                {
                    var code = (item?.Code ?? "").Trim();
                    var storedFileName = (item?.FileName ?? "").Trim();
                    if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(storedFileName))
                    {
                        skipped++;
                        continue;
                    }

                    // Physical file must exist — the extraction script must run first.
                    var physicalPath = Path.Combine(folderPath, storedFileName);
                    if (!System.IO.File.Exists(physicalPath))
                    {
                        errors.Add($"Missing file on server: {storedFileName} (code '{code}')");
                        continue;
                    }

                    // Resolve asset by any identifier column, trying the primary code first
                    // then any alternates (PKI live rows may be keyed on either the
                    // accounting code or the customer asset code).
                    EAMAsset asset = null;
                    var candidateCodes = new List<string> { code };
                    if (item.AltCodes != null)
                        candidateCodes.AddRange(item.AltCodes.Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()));
                    foreach (var cand in candidateCodes.Distinct(StringComparer.OrdinalIgnoreCase))
                    {
                        if (assetByCode.TryGetValue(cand, out asset) && asset != null)
                            break;
                        asset = _erpContext.EAMAsset.FirstOrDefault(a => a.Active == true &&
                            (a.AssetCode == cand || a.CustomerAssetCode == cand || a.Code == cand));
                        if (asset != null)
                        {
                            // Cache under every candidate so later rows reuse the same asset.
                            foreach (var k in candidateCodes) assetByCode[k] = asset;
                            break;
                        }
                    }
                    if (asset == null)
                    {
                        unmatched.Add(code);
                        continue;
                    }

                    // Idempotency: skip if this exact stored file is already linked.
                    bool alreadyLinked = _erpContext.EAMAssetImage.Any(x =>
                        x.AssetID == asset.ID && x.Code == storedFileName);
                    if (alreadyLinked)
                    {
                        skipped++;
                        continue;
                    }

                    var imageRecord = new Data.Model.EAMAssetImage
                    {
                        AssetID = asset.ID,
                        AssetName = asset.Name,
                        FileName = GetPublicSiteUrl() + "/Upload/EAMAsset/" + storedFileName,
                        Name = string.IsNullOrWhiteSpace(item.ImageName) ? storedFileName : item.ImageName,
                        Code = storedFileName,
                        Active = true,
                        CompanyID = asset.CompanyID ?? GlobalHelper.CompanyID,
                        CreateDate = DateTime.Now,
                        CreateUserID = importUser?.ID,
                        CreateUserCode = importUser?.UserName,
                        CreateUserName = importUser?.Name ?? importUser?.UserName ?? request.UserName,
                        UpdateDate = DateTime.Now
                    };
                    imageRecord.UpdateUserID = imageRecord.CreateUserID;
                    imageRecord.UpdateUserCode = imageRecord.CreateUserCode;
                    imageRecord.UpdateUserName = imageRecord.CreateUserName;
                    toAdd.Add(imageRecord);
                }

                if (toAdd.Count > 0)
                {
                    _erpContext.EAMAssetImage.AddRange(toAdd);
                    await _erpContext.SaveChangesAsync();
                    attached = toAdd.Count;
                }

                return Ok(new
                {
                    success = true,
                    message = $"Attached {attached} image(s), skipped {skipped}.",
                    attached,
                    skipped,
                    unmatched = unmatched.Distinct().ToList(),
                    errors
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, attached, skipped, unmatched, errors });
            }
        }

        /// <summary>
        /// One-step import of asset images straight from the original workbook
        /// (e.g. 'PKI ASSET 2017-2026.xlsx' / 'DJG ASSET 2017-2026.xlsx').
        ///
        /// The workbook is a ZIP; images are embedded as drawing anchors
        /// (xdr:twoCellAnchor) positioned at (col,row). Column 16 = "PICTURE OF
        /// MACHINE", column 17 = "STAMP PICTURE". For each anchor we read the
        /// asset code from the same worksheet row, extract the media part, save
        /// it under wwwroot/Upload/EAMAsset and insert an EAMAssetImage row.
        ///
        /// Idempotent: an image is skipped when the same AssetID + stored file
        /// name already exists, so re-uploading does not duplicate pictures.
        /// This mirrors the offline script EAM_Angular/xls/import_asset_images.py,
        /// but runs entirely server-side from the uploaded file.
        /// </summary>
        // 0-based code columns to try, in priority order, per source kind.
        private static readonly Dictionary<string, int[]> ImageSourceCodeColumns =
            new(StringComparer.OrdinalIgnoreCase)
            {
                // DJG: column C (idx 2) = STAMP CODE.
                { "djg", new[] { 2 } },
                // PKI: column B (idx 1) = STAMP NO., fallback column E (idx 4) = STAMP CODE.
                { "pki", new[] { 1, 4 } },
            };

        private const int ImageColMachine = 16; // 1-based (col P) -> PICTURE OF MACHINE
        private const int ImageColStamp = 17;   // 1-based (col Q) -> STAMP PICTURE

        [HttpPost]
        [Route("AttachImagesFromSourceFile")]
        [RequestSizeLimit(1024L * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 1024L * 1024 * 1024)]
        public async Task<IActionResult> AttachImagesFromSourceFile()
        {
            var unmatched = new List<string>();
            var errors = new List<string>();
            int attached = 0, skipped = 0, extracted = 0;
            var codesInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var kind = (Request.Form["kind"].ToString() ?? "").Trim().ToLowerInvariant();
            var importUserName = Request.Form["userName"].ToString();

            try
            {
                if (Request.Form.Files.Count == 0)
                    return BadRequest(new { success = false, message = "No file uploaded.", attached, skipped, unmatched, errors });

                var file = Request.Form.Files[0];
                if (file.Length == 0)
                    return BadRequest(new { success = false, message = "Empty file.", attached, skipped, unmatched, errors });
                if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new { success = false, message = "Only .xlsx files are supported.", attached, skipped, unmatched, errors });
                if (!ImageSourceCodeColumns.TryGetValue(kind, out var codeColumns))
                    return BadRequest(new { success = false, message = "kind must be 'djg' or 'pki'.", attached, skipped, unmatched, errors });

                // Audit stamp (same pattern as other import endpoints).
                Membership importUser = null;
                if (!string.IsNullOrWhiteSpace(importUserName))
                {
                    importUser = _erpContext.Membership.AsNoTracking()
                        .FirstOrDefault(m => m.UserName == importUserName || m.Name == importUserName);
                }

                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, "Upload", "EAMAsset");
                Directory.CreateDirectory(folderPath);

                // Buffer the upload so we can open it as a ZIP (works with both
                // memory and disk-backed multipart streams).
                var tempPath = Path.Combine(Path.GetTempPath(), "eam_imgsrc_" + Guid.NewGuid().ToString("N") + ".xlsx");
                try
                {
                    using (var fs = new FileStream(tempPath, FileMode.Create))
                    {
                        await file.CopyToAsync(fs);
                    }

                    // 1. Read the anchored images from the drawing part.
                    //    anchor list: list of (excelRow1Based, excelCol1Based, mediaEntryPath)
                    var anchors = ReadImageAnchors(tempPath, out var sheetPath);

                    // 2. Read the code column of every worksheet row referenced by an anchor.
                    var rowCodes = ReadRowCodes(tempPath, anchors.Select(a => a.Row).Distinct().ToList(), codeColumns);

                    // 3. Extract each image and attach it.
                    using var zip = System.IO.Compression.ZipFile.OpenRead(tempPath);
                    var assetByCode = new Dictionary<string, EAMAsset>(StringComparer.OrdinalIgnoreCase);
                    var counters = new Dictionary<string, int>(StringComparer.Ordinal);
                    // Per-asset set of stored file names already used (in DB or queued in
                    // this batch). Seeded from the DB so that an asset spread across
                    // multiple split parts does NOT collide on AssetImg_XXX_machine_1 and
                    // get dropped by the idempotency check. We intentionally allow duplicate
                    // image content (the source workbook has copy-pasted pictures); the
                    // priority is to keep both the machine and stamp pictures attached.
                    var assetUsedCodes = new Dictionary<long, HashSet<string>>();
                    var toAdd = new List<Data.Model.EAMAssetImage>();

                    foreach (var anchor in anchors.OrderBy(a => a.Row).ThenBy(a => a.Col))
                    {
                        var candidates = rowCodes.TryGetValue(anchor.Row, out var c) ? c : null;
                        if (candidates == null || candidates.Count == 0)
                            continue; // row has no asset code -> cannot map

                        var imageLabel = anchor.Col == ImageColMachine ? "machine"
                                        : anchor.Col == ImageColStamp ? "stamp" : null;
                        if (imageLabel == null)
                            continue; // anchor in a non-picture column

                        var code = candidates[0];
                        foreach (var cand in candidates) codesInFile.Add(cand);

                        var entry = zip.GetEntry(anchor.MediaPath);
                        if (entry == null)
                        {
                            errors.Add($"Row {anchor.Row}: media '{anchor.MediaPath}' not found in file.");
                            continue;
                        }
                        var ext = Path.GetExtension(anchor.MediaPath).ToLowerInvariant();
                        if (string.IsNullOrEmpty(ext)) ext = ".png";

                        // Resolve the asset FIRST so the stored file name can be numbered
                        // per asset rather than per source code. The same asset may be
                        // keyed on a different code in another split part (accounting code
                        // vs customer asset code), and a single asset may be split across
                        // two parts; numbering per code would collide and the idempotency
                        // check below would drop the second picture.
                        EAMAsset asset = null;
                        foreach (var cand in candidates)
                        {
                            if (assetByCode.TryGetValue(cand, out asset) && asset != null)
                                break;
                            asset = _erpContext.EAMAsset.FirstOrDefault(a => a.Active == true &&
                                (a.AssetCode == cand || a.CustomerAssetCode == cand || a.Code == cand));
                            if (asset != null)
                            {
                                foreach (var k in candidates) assetByCode[k] = asset;
                                break;
                            }
                        }
                        if (asset == null)
                        {
                            unmatched.Add(code);
                            continue;
                        }

                        // Seed (and lazily load) the set of stored file names already used
                        // for this asset — from the DB on first touch, plus anything queued
                        // in this batch. Each anchor gets a fresh, unused name, so the same
                        // asset spread over several parts never collides.
                        if (!assetUsedCodes.TryGetValue(asset.ID, out var usedCodes))
                        {
                            usedCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            var existing = _erpContext.EAMAssetImage
                                .Where(x => x.AssetID == asset.ID)
                                .Select(x => x.Code)
                                .ToList();
                            foreach (var ec in existing)
                                if (!string.IsNullOrWhiteSpace( ec))
                                    usedCodes.Add(ec!);
                            assetUsedCodes[asset.ID] = usedCodes;
                        }

                        var safeCode = SafeFileSlug(code);
                        string storedFileName;
                        int seq;
                        while (true)
                        {
                            seq = 0;
                            var counterKey = safeCode + "|" + imageLabel;
                            counters.TryGetValue(counterKey, out seq);
                            seq++;
                            counters[counterKey] = seq;
                            storedFileName = $"AssetImg_{safeCode}_{imageLabel}_{seq}{ext}";
                            if (!usedCodes.Contains(storedFileName))
                                break;
                        }
                        usedCodes.Add(storedFileName);

                        // Persist the extracted image (name is unique -> no overwrite).
                        var physicalPath = Path.Combine(folderPath, storedFileName);
                        using (var es = entry.Open())
                        using (var os = new FileStream(physicalPath, FileMode.Create, FileAccess.Write))
                        {
                            await es.CopyToAsync(os);
                        }
                        extracted++;

                        var imageRecord = new Data.Model.EAMAssetImage
                        {
                            AssetID = asset.ID,
                            AssetName = asset.Name,
                            FileName = GetPublicSiteUrl() + "/Upload/EAMAsset/" + storedFileName,
                            Name = imageLabel == "machine" ? "PICTURE OF MACHINE" : "STAMP PICTURE",
                            Code = storedFileName,
                            Active = true,
                            CompanyID = asset.CompanyID ?? GlobalHelper.CompanyID,
                            CreateDate = DateTime.Now,
                            CreateUserID = importUser?.ID,
                            CreateUserCode = importUser?.UserName,
                            CreateUserName = importUser?.Name ?? importUser?.UserName ?? importUserName,
                            UpdateDate = DateTime.Now
                        };
                        imageRecord.UpdateUserID = imageRecord.CreateUserID;
                        imageRecord.UpdateUserCode = imageRecord.CreateUserCode;
                        imageRecord.UpdateUserName = imageRecord.CreateUserName;
                        toAdd.Add(imageRecord);
                    }

                    if (toAdd.Count > 0)
                    {
                        _erpContext.EAMAssetImage.AddRange(toAdd);
                        await _erpContext.SaveChangesAsync();
                        attached = toAdd.Count;
                    }
                }
                finally
                {
                    try { if (System.IO.File.Exists(tempPath)) System.IO.File.Delete(tempPath); } catch { }
                }

                return Ok(new
                {
                    success = true,
                    message = $"Extracted {extracted} image(s), attached {attached}, skipped {skipped}.",
                    extracted,
                    attached,
                    skipped,
                    matchedCodes = codesInFile.Count,
                    unmatched = unmatched.Distinct().ToList(),
                    errors
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, attached, skipped, unmatched, errors });
            }
        }

        private class ImageAnchor
        {
            public int Row { get; set; }      // 1-based Excel row
            public int Col { get; set; }      // 1-based Excel column
            public string MediaPath { get; set; } = "";
        }

        /// <summary>
        /// Parse xl/drawings/drawing1.xml (+ its rels) and return every image
        /// anchor with its target media entry path.
        /// </summary>
        private static List<ImageAnchor> ReadImageAnchors(string xlsxPath, out string sheetPath)
        {
            sheetPath = null;
            var result = new List<ImageAnchor>();
            using var zip = System.IO.Compression.ZipFile.OpenRead(xlsxPath);

            var drawing = zip.GetEntry("xl/drawings/drawing1.xml");
            var rels = zip.GetEntry("xl/drawings/_rels/drawing1.xml.rels");
            if (drawing == null || rels == null)
                return result;

            // rId -> 'xl/media/imageN.png'
            var rid2target = new Dictionary<string, string>(StringComparer.Ordinal);
            var relDoc = XDocument.Load(rels.Open());
            foreach (var rel in relDoc.Root!.Elements())
            {
                var id = rel.Attribute("Id")?.Value;
                var target = rel.Attribute("Target")?.Value;
                if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(target)) continue;
                var normalized = target.Replace("../", "");
                rid2target[id] = normalized.StartsWith("xl/") ? normalized : "xl/" + normalized;
            }

            XNamespace xdr = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing";
            XNamespace r = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
            var drawDoc = XDocument.Load(drawing.Open());
            foreach (var anchor in drawDoc.Descendants(xdr + "twoCellAnchor"))
            {
                var from = anchor.Element(xdr + "from");
                if (from == null) continue;
                var rowEl = from.Element(xdr + "row");
                var colEl = from.Element(xdr + "col");
                var blip = anchor.Descendants().FirstOrDefault(e => e.Name.LocalName == "blip");
                var embed = blip?.Attribute(r + "embed")?.Value;
                if (rowEl == null || colEl == null || string.IsNullOrEmpty(embed)) continue;
                if (!rid2target.TryGetValue(embed, out var mediaPath)) continue;

                result.Add(new ImageAnchor
                {
                    Row = int.Parse(rowEl.Value) + 1,
                    Col = int.Parse(colEl.Value) + 1,
                    MediaPath = mediaPath
                });
            }
            return result;
        }

        /// <summary>
        /// Read every candidate asset code for each 1-based worksheet row from the
        /// given code columns, in priority order (shared strings included).
        /// Returning ALL candidates lets the caller match on whichever column the
        /// live DB happens to key on (PKI rows may be stored under either the
        /// accounting code or the customer asset code).
        /// </summary>
        private static Dictionary<int, List<string>> ReadRowCodes(string xlsxPath, List<int> rows, int[] codeColumns)
        {
            var result = new Dictionary<int, List<string>>();
            if (rows.Count == 0) return result;

            using var zip = System.IO.Compression.ZipFile.OpenRead(xlsxPath);
            var sheet = zip.GetEntry("xl/worksheets/sheet1.xml");
            if (sheet == null) return result;

            // Shared strings table.
            var shared = new List<string>();
            var sst = zip.GetEntry("xl/sharedStrings.xml");
            if (sst != null)
            {
                var sstDoc = XDocument.Load(sst.Open());
                foreach (var si in sstDoc.Root!.Elements())
                {
                    var t = si.Descendants().Where(e => e.Name.LocalName == "t").Select(e => e.Value);
                    shared.Add(string.Concat(t));
                }
            }

            int maxCol = codeColumns.Length == 0 ? 0 : codeColumns.Max();
            var rowSet = new HashSet<int>(rows);
            var doc = XDocument.Load(sheet.Open());
            XNamespace ns = doc.Root!.Name.Namespace;
            // Rows live inside <sheetData>; search descendants to be layout-agnostic.
            foreach (var rowEl in doc.Descendants(ns + "row"))
            {
                if (!int.TryParse(rowEl.Attribute("r")?.Value, out var rowIdx)) continue;
                if (!rowSet.Contains(rowIdx)) continue;

                string[] cells = new string[maxCol + 1];
                foreach (var cell in rowEl.Elements(ns + "c"))
                {
                    var refAttr = cell.Attribute("r")?.Value;
                    if (string.IsNullOrEmpty(refAttr)) continue;
                    var colIdx = ColumnRefToIndex(refAttr) - 1; // 0-based
                    if (colIdx < 0 || colIdx > maxCol) continue;
                    var type = cell.Attribute("t")?.Value;
                    string value;
                    if (type == "s")
                    {
                        var v = cell.Element(ns + "v")?.Value;
                        value = int.TryParse(v, out var si) && si >= 0 && si < shared.Count ? shared[si] : "";
                    }
                    else if (type == "inlineStr")
                    {
                        value = string.Concat(cell.Descendants(ns + "t").Select(e => e.Value));
                    }
                    else
                    {
                        value = cell.Element(ns + "v")?.Value ?? "";
                    }
                    cells[colIdx] = value;
                }

                var candidates = new List<string>();
                foreach (var cc in codeColumns)
                {
                    if (cc < cells.Length && !string.IsNullOrWhiteSpace(cells[cc]))
                    {
                        var v = NormalizeImageCode(cells[cc]);
                        if (!string.IsNullOrEmpty(v) && !candidates.Contains(v, StringComparer.OrdinalIgnoreCase))
                            candidates.Add(v);
                    }
                }
                result[rowIdx] = candidates;
            }
            return result;
        }

        /// <summary>Convert a cell reference like 'P41' or 'AB7' to a 1-based column index.</summary>
        private static int ColumnRefToIndex(string cellRef)
        {
            int idx = 0, i = 0;
            while (i < cellRef.Length && char.IsLetter(cellRef[i]))
            {
                idx = idx * 26 + (char.ToUpperInvariant(cellRef[i]) - 'A' + 1);
                i++;
            }
            return idx; // 1-based
        }

        /// <summary>
        /// Original cells may hold junk like 'TSCIRCUIT=\nDJG-A.00002-001'; take the
        /// text after the last '=' and collapse whitespace (matches the Python script).
        /// </summary>
        private static string NormalizeImageCode(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            var s = raw.Replace("\r", " ").Replace("\n", " ").Trim();
            var eq = s.LastIndexOf('=');
            if (eq >= 0) s = s.Substring(eq + 1).Trim();
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ").Trim();
            return s;
        }

        private static string SafeFileSlug(string code)
        {
            var s = System.Text.RegularExpressions.Regex.Replace(code ?? "", @"[^A-Za-z0-9_.-]+", "_").Trim('_');
            return string.IsNullOrEmpty(s) ? "UNKNOWN" : s;
        }

        [HttpPost]
        [Route("GetImagesByAssetID")]
        public virtual BaseResult<Data.Model.EAMAssetImage> GetImagesByAssetID()
        {
            var result = new BaseResult<Data.Model.EAMAssetImage>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Data.Model.EAMAssetImage>>(Request.Form["BaseParameter"]);
                var assetId = BaseParameter?.ID > 0
                    ? BaseParameter.ID
                    : BaseParameter?.BaseModel?.AssetID;
                if (assetId > 0)
                {
                    var images = _erpContext.EAMAssetImage
                        .Where(x => x.AssetID == assetId && x.Active == true)
                        .OrderBy(x => x.CreateDate)
                        .ToList();
                    foreach (var image in images)
                        image.FileName = NormalizeStoredFileUrl(image.FileName);
                    result.List = images;
                    result.StatusCode = 200;
                }
                else
                {
                    result.StatusCode = 400;
                    result.Message = "A valid asset is required.";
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
        [Route("DeleteImage")]
        public virtual BaseResult<Data.Model.EAMAssetImage> DeleteImage()
        {
            var result = new BaseResult<Data.Model.EAMAssetImage>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Data.Model.EAMAssetImage>>(Request.Form["BaseParameter"]);
                var assetId = BaseParameter?.ID > 0
                    ? BaseParameter.ID
                    : BaseParameter?.BaseModel?.AssetID;
                if (assetId > 0 && !string.IsNullOrEmpty(BaseParameter?.SearchString))
                {
                    // Find image by FileName URL and soft-delete
                    var image = _erpContext.EAMAssetImage
                        .Where(x => x.AssetID == assetId && x.Active == true)
                        .ToList()
                        .FirstOrDefault(x => x.FileName == BaseParameter.SearchString
                            || NormalizeStoredFileUrl(x.FileName) == BaseParameter.SearchString);
                    if (image != null)
                    {
                        image.Active = false;
                        _erpContext.SaveChanges();
                    }
                    else
                    {
                        result.StatusCode = 404;
                        result.Message = "Image was not found.";
                        return result;
                    }
                    result.StatusCode = 200;
                }
                else
                {
                    result.StatusCode = 400;
                    result.Message = "A valid asset and image are required.";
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
        [Route("GetAssetListIndicators")]
        public virtual async Task<object> GetAssetListIndicators()
        {
            try
            {
                var rawAssetIds = Request.Form["assetIds"].FirstOrDefault();
                var assetIds = string.IsNullOrWhiteSpace(rawAssetIds)
                    ? Array.Empty<long>()
                    : JsonConvert.DeserializeObject<long[]>(rawAssetIds) ?? Array.Empty<long>();
                var ids = assetIds.Where(id => id > 0).Distinct().ToList();
                long? companyId = null;
                if (long.TryParse(Request.Form["companyId"].FirstOrDefault(), out var requestedCompanyId)
                    && requestedCompanyId > 0)
                {
                    companyId = requestedCompanyId;
                }

                if (ids.Count == 0)
                    return Ok(Array.Empty<object>());

                var imageCounts = _erpContext.EAMAssetImage
                    .Where(item => item.Active == true && item.AssetID.HasValue && ids.Contains(item.AssetID.Value))
                    .GroupBy(item => item.AssetID!.Value)
                    .Select(group => new { AssetID = group.Key, Count = group.Count() })
                    .ToDictionary(item => item.AssetID, item => item.Count);

                // The history indicator must use the same MES source as the detail tab
                // (Lịch sử bảo trì MES), so both show the same number.
                var mesCounts = await _mesMaintenanceHistoryService.GetCountsByAssetsAsync(ids, companyId);

                return Ok(ids.Select(id => new
                {
                    AssetID = id,
                    ImageCount = imageCounts.GetValueOrDefault(id),
                    HistoryCount = mesCounts.Counts.GetValueOrDefault(id)
                }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Trả mã phiếu điều chuyển đang chờ duyệt cho từng tài sản, để màn Asset hiện
        /// cột "Phiếu điều chuyển". Tách riêng khỏi GetAssetListIndicators để lỗi/tốc độ
        /// của luồng phiếu không ảnh hưởng tới danh sách tài sản.
        /// </summary>
        [HttpPost]
        [Route("GetAssetTransferCodes")]
        public virtual async Task<object> GetAssetTransferCodes()
        {
            try
            {
                var rawAssetIds = Request.Form["assetIds"].FirstOrDefault();
                var assetIds = string.IsNullOrWhiteSpace(rawAssetIds)
                    ? Array.Empty<long>()
                    : JsonConvert.DeserializeObject<long[]>(rawAssetIds) ?? Array.Empty<long>();
                var ids = assetIds.Where(id => id > 0).Distinct().ToList();

                if (ids.Count == 0)
                    return Ok(Array.Empty<object>());

                var codes = await _EAMAssetTransferService.GetPendingTransferCodeByAssetIdAsync(ids);
                return Ok(ids.Where(id => codes.ContainsKey(id) && !string.IsNullOrEmpty(codes[id]))
                    .Select(id => new
                    {
                        AssetID = id,
                        TransferRequestCode = codes[id],
                        Status = "PendingApproval"
                    }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost]
        [Route("GetFilteredKpi")]
        public virtual object GetFilteredKpi()
        {
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                var query = BuildFilteredQuery(bp);
                var all = query.ToList();
                var active = all.Where(o => string.IsNullOrEmpty(o.Status) || (o.Status.ToLower() != "disposed" && o.Status.ToLower() != "proposed_disposal")).ToList();
                var now = DateTime.Now;

                return new
                {
                    StatusCode = 200,
                    // BUG-fix: "Tổng tài sản" must equal the number of rows in the table
                    // (all rows matching the current filter), not the disposed-excluded
                    // subset — otherwise the KPI showed 369 while the table showed 370.
                    TotalAssets = all.Count,
                    InUse = active.Count(o => (o.Status ?? "").ToLower().Replace(" ", "_") == "in_use"),
                    InStock = active.Count(o => (o.Status ?? "").ToLower().Replace(" ", "_") == "in_stock"),
                    InRepair = active.Count(o => (o.Status ?? "").ToLower().Replace(" ", "_") == "in_repair"),
                    Maintenance = active.Count(o => (o.Status ?? "").ToLower().Replace(" ", "_") == "maintenance"),
                    ProposedDisposal = all.Count(o => (o.Status ?? "").ToLower().Replace(" ", "_") == "proposed_disposal"),
                    TotalValue = active.Sum(o => o.PurchasePrice ?? 0),
                    // USD là dữ liệu NHẬP RIÊNG (PriceUSD từ cột "Price (USD)" của Excel),
                    // KHÔNG quy đổi từ PurchasePrice theo tỷ giá. Cộng thẳng PriceUSD.
                    TotalValueUsd = active.Sum(o => o.PriceUSD ?? 0),
                    NeedsMaintenance = active.Count(o => o.NextMaintenanceDate.HasValue && (o.NextMaintenanceDate.Value - now).TotalDays <= 7),
                    TotalCount = all.Count
                };
            }
            catch (Exception ex)
            {
                return new { StatusCode = 500, Message = ex.Message };
            }
        }

        [HttpPost]
        [Route("GetByCompanyIDToListAsync")]
        public override async Task<BaseResult<EAMAsset>> GetByCompanyIDToListAsync()
        {
            var result = new BaseResult<EAMAsset>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                var query = BuildFilteredQuery(bp);

                result.Count = query.Count();

                var page = bp.Page ?? 0;
                var pageSize = bp.PageSize ?? 10;
                result.List = query
                    .OrderByDescending(o => o.CreateDate).ThenByDescending(o => o.ID)
                    .Skip(page * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByCompanyIDAndActiveToListAsync")]
        public override async Task<BaseResult<EAMAsset>> GetByCompanyIDAndActiveToListAsync()
        {
            var result = new BaseResult<EAMAsset>();
            try
            {
                var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request.Form["BaseParameter"]);
                var query = BuildFilteredQuery(bp);

                result.Count = query.Count();

                var page = bp.Page ?? 0;
                var pageSize = bp.PageSize ?? 10;
                result.List = query
                    .OrderByDescending(o => o.CreateDate).ThenByDescending(o => o.ID)
                    .Skip(page * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        private string GetPublicSiteUrl()
        {
            var configuredUrl = GlobalHelper.URLSite?.TrimEnd('/');
            var requestHost = $"{Request.Scheme}://{Request.Host}".TrimEnd('/');
            if (string.IsNullOrWhiteSpace(configuredUrl)
                || (configuredUrl.Contains("localhost", StringComparison.OrdinalIgnoreCase)
                    && !Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    && !Request.Host.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase)))
            {
                return requestHost;
            }
            return configuredUrl;
        }

        private string? NormalizeStoredFileUrl(string? fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
                return fileUrl;

            if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var uri)
                && uri.AbsolutePath.StartsWith("/Upload/", StringComparison.OrdinalIgnoreCase))
            {
                return GetPublicSiteUrl() + uri.AbsolutePath;
            }

            if (fileUrl.StartsWith("/Upload/", StringComparison.OrdinalIgnoreCase))
                return GetPublicSiteUrl() + fileUrl;

            return fileUrl;
        }

        private List<string> GetEmployeeCodesByDepartmentCode(string deptCode)
        {
            var result = new List<string>();
            try
            {
                string sql = @"SELECT DISTINCT cp.EmployeeCode
                    FROM ContactPerson cp
                    INNER JOIN ContactDetail cd ON cp.Id = cd.ContactPersonId
                    INNER JOIN ContactDepartment cdp ON cd.ContactDepartmentId = cdp.Id
                    WHERE cdp.Code = '" + deptCode + "'";
                DataSet ds = MySQLHelper.FillDataSetBySQL(GlobalHelper.RD_MariaDBConectionString, sql);
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        var code = row["EmployeeCode"]?.ToString();
                        if (!string.IsNullOrEmpty(code))
                            result.Add(code);
                    }
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// Comprehensive XSS sanitization.
        /// Decodes HTML entities first, then strips tags, event handlers, and javascript: URIs.
        /// </summary>
        private static string SanitizeXss(string? input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            // Decode HTML entities so &lt;script&gt; becomes <script> before stripping
            var decoded = System.Net.WebUtility.HtmlDecode(input);

            // Strip HTML tags
            var stripped = System.Text.RegularExpressions.Regex.Replace(decoded, "<[^>]*>", "");

            // Strip event handlers: on*=
            stripped = System.Text.RegularExpressions.Regex.Replace(stripped, @"on\w+\s*=", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // Strip javascript: URIs
            stripped = System.Text.RegularExpressions.Regex.Replace(stripped, @"javascript\s*:", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // Strip vbscript: URIs
            stripped = System.Text.RegularExpressions.Regex.Replace(stripped, @"vbscript\s*:", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // Strip expression() CSS
            stripped = System.Text.RegularExpressions.Regex.Replace(stripped, @"expression\s*\(", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            return stripped.Trim();
        }

        /// <summary>
        /// Override base GetAllToListAsync to return assets sorted by CreateDate DESC, ID DESC (newest first).
        /// The base controller returns unsorted results.
        /// </summary>
        [HttpPost]
        [Route("GetAllToListAsync")]
        public override async Task<BaseResult<EAMAsset>> GetAllToListAsync()
        {
            var result = new BaseResult<EAMAsset>();
            try
            {
                // FIX (multi-tenant leak): restrict to the logged-in company by default.
                // Previously this only filtered Active, so assets with CompanyID = NULL
                // (orphans) or of other companies were shown to the current user.
                // Nhưng nếu client CHỦ ĐỘNG gửi CompanyID (từ bộ lọc sidebar "Đơn vị"),
                // ưu tiên giá trị đó; CompanyID <= 0 (0/"Tất cả đơn vị") => bỏ filter,
                // trả về tài sản mọi đơn vị.
                long? cid = GlobalHelper.CompanyID;
                try
                {
                    var bp = JsonConvert.DeserializeObject<BaseParameter<EAMAsset>>(Request?.Form?["BaseParameter"]);
                    if (bp?.CompanyID != null)
                    {
                        // client gửi rõ: 0 = Tất cả, >0 = lọc đơn vị đó
                        cid = bp.CompanyID > 0 ? bp.CompanyID : null;
                    }
                }
                catch { /* body missing/opaque -> fall back to configured CompanyID */ }

                var query = _EAMAssetService.GetByCondition(o => o.Active == true);
                if (cid != null && cid > 0)
                {
                    var companyId = cid.Value;
                    query = query.Where(o => o.CompanyID == companyId);
                }
                result.List = query
                    .OrderByDescending(o => o.CreateDate)
                    .ThenByDescending(o => o.ID)
                    .ToList();

                // Chuẩn hoá Supplier về TÊN nhà cung cấp trước khi trả về.
                // Một số bản ghi cũ lưu ID (hoặc Code) thay vì Name, khiến lưới tài sản
                // và tab chi tiết hiển thị số ID ("194") thay vì tên nhà cung cấp.
                // Map ID/Code -> Name, sau đó tra ngược Name -> tên theo ngôn ngữ hiện tại
                // (dropdown "Nhà cung cấp" trong modal sửa hiển thị NameEn/NameKr).
                var supplierItems = _erpContext.EAMLookupItem
                    .Where(x => x.Category == "supplier" && x.Active == true)
                    .ToList();
                if (supplierItems.Count > 0)
                {
                    var supplierByKey = new Dictionary<string, EAMLookupItem>(StringComparer.OrdinalIgnoreCase);
                    foreach (var s in supplierItems)
                    {
                        // Ưu tiên Name khi trùng key
                        if (!supplierByKey.ContainsKey(s.Name ?? string.Empty)) supplierByKey[s.Name ?? string.Empty] = s;
                        if (!string.IsNullOrEmpty(s.Code) && !supplierByKey.ContainsKey(s.Code!)) supplierByKey[s.Code!] = s;
                        if (!string.IsNullOrEmpty(s.NameEn) && !supplierByKey.ContainsKey(s.NameEn!)) supplierByKey[s.NameEn!] = s;
                        if (!string.IsNullOrEmpty(s.NameKr) && !supplierByKey.ContainsKey(s.NameKr!)) supplierByKey[s.NameKr!] = s;
                        var idKey = s.ID.ToString();
                        if (!supplierByKey.ContainsKey(idKey)) supplierByKey[idKey] = s;
                    }

                    foreach (var asset in result.List)
                    {
                        if (string.IsNullOrWhiteSpace(asset.Supplier)) continue;
                        var key = asset.Supplier!.Trim();
                        if (!supplierByKey.TryGetValue(key, out var matched)) continue;
                        // Luôn ghi lại Name (không phụ thuộc ngôn ngữ) để lần lưu sau
                        // (edit/transfer) không ghi đè bằng ID nữa.
                        var canonicalName = matched.Name ?? key;
                        if (!string.Equals(key, canonicalName, StringComparison.Ordinal))
                        {
                            // Chỉ đổi giá trị trả về cho client; KHÔNG ghi DB ở endpoint đọc.
                            asset.Supplier = canonicalName;
                        }
                    }
                }

                result.Count = result.List.Count;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetNextCode")]
        public virtual IActionResult GetNextCode([FromBody] string prefix)
        {
            try
            {
                var code = _EAMAssetService.GetNextCode(prefix ?? "DJG-XXX-XXX-");
                return Ok(new { code });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { code = "DJG-XXX-XXX-0001", message = ex.Message });
            }
        }

        /// <summary>
        /// Save multiple assets from the Bulk Add form (JSON payload).
        /// Resolves lookup names to IDs similar to UploadExcelAssets.
        /// </summary>
        [HttpPost]
        [Route("SaveBulkAssets")]
        public async Task<IActionResult> SaveBulkAssets([FromBody] BulkAssetRequest request)
        {
            var errors = new List<string>();
            int importedCount = 0;
            int skippedCount = 0;

            try
            {
                if (request?.Items == null || request.Items.Count == 0)
                    return Ok(new { success = false, message = "No items provided.", imported = 0, skipped = 0, errors = new List<string>() });

                // Pre-load lookup data for resolution
                var categories = _erpContext.EAMLookupItem.Where(x => x.Category == "asset_category" && x.Active == true).ToList();
                var locations = _erpContext.EAMLookupItem.Where(x => x.Category == "location" && x.Active == true).ToList();
                var suppliers = _erpContext.EAMLookupItem.Where(x => x.Category == "supplier" && x.Active == true).ToList();

                // Load employees from RD DB
                var employeeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                try
                {
                    string sqlEmp = "SELECT EmployeeCode, FullName FROM ContactPerson WHERE IsActive = 1";
                    DataSet dsEmp = MySQLHelper.FillDataSetBySQL(GlobalHelper.RD_MariaDBConectionString, sqlEmp);
                    if (dsEmp.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsEmp.Tables[0].Rows)
                        {
                            var code = row["EmployeeCode"]?.ToString()?.Trim();
                            var name = row["FullName"]?.ToString()?.Trim();
                            if (!string.IsNullOrEmpty(code)) employeeMap[code] = name ?? code;
                        }
                    }
                }
                catch { /* RD DB unavailable */ }

                for (int i = 0; i < request.Items.Count; i++)
                {
                    var item = request.Items[i];
                    int rowNum = i + 1;

                    try
                    {
                        // 1. Resolve Category (accepts ID or Name)
                        EAMLookupItem category = null;
                        if (!string.IsNullOrEmpty(item.Category))
                        {
                            category = categories.FirstOrDefault(c =>
                                String.Equals(c.Name, item.Category, StringComparison.OrdinalIgnoreCase) ||
                                String.Equals(c.Code, item.Category, StringComparison.OrdinalIgnoreCase) ||
                                c.ID.ToString() == item.Category);
                        }
                        if (category == null)
                        {
                            errors.Add($"Dòng {rowNum}: Loại thiết bị '{item.Category}' không hợp lệ.");
                            skippedCount++;
                            continue;
                        }

                        // 2. Resolve Location (accepts Name)
                        long? locationId = null;
                        if (!string.IsNullOrEmpty(item.Location))
                        {
                            var loc = locations.FirstOrDefault(l =>
                                String.Equals(l.Name, item.Location, StringComparison.OrdinalIgnoreCase) ||
                                String.Equals(l.Code, item.Location, StringComparison.OrdinalIgnoreCase));
                            if (loc != null) locationId = loc.ID;
                        }

                        // 3. Resolve Supplier (accepts Name)
                        string supplierName = item.Supplier;
                        if (!string.IsNullOrEmpty(supplierName))
                        {
                            var sup = suppliers.FirstOrDefault(s =>
                                String.Equals(s.Name, supplierName, StringComparison.OrdinalIgnoreCase));
                            if (sup != null) supplierName = sup.Name; // Normalize
                        }

                        // 4. Check duplicate Code
                        if (!string.IsNullOrEmpty(item.Code))
                        {
                            var exists = await _EAMAssetService.GetByCondition(a => a.Active == true && (a.Code == item.Code || a.AssetCode == item.Code)).AnyAsync();
                            if (exists)
                            {
                                errors.Add($"Dòng {rowNum}: Mã '{item.Code}' đã tồn tại.");
                                skippedCount++;
                                continue;
                            }
                        }

                        // 5. Build Asset entity
                        var asset = new EAMAsset
                        {
                            Name = item.Model ?? item.SerialNumber ?? item.Code ?? $"Asset-{DateTime.Now:yyyyMMddHHmmss}", // Fallback name
                            AssetCode = item.Code,
                            Code = item.Code,
                            SerialNumber = item.SerialNumber,
                            Model = item.Model,
                            Category = category.Name,
                            CurrentLocationID = locationId,
                            CurrentLocationName = item.Location,
                            Status = item.Status ?? "in_stock",
                            Supplier = supplierName,
                            Note = item.Note,
                            Active = true,
                            AssetType = "DJG",
                            CreateDate = DateTime.Now
                        };

                        // Parse dates/numbers
                        if (!string.IsNullOrEmpty(item.PurchaseDate) && DateTime.TryParse(item.PurchaseDate, out var pDate))
                            asset.PurchaseDate = pDate;
                        if (item.Price.HasValue)
                            asset.PurchasePrice = item.Price.Value;

                        // Sanitize
                        asset.Name = SanitizeXss(asset.Name);
                        asset.Model = SanitizeXss(asset.Model);
                        asset.SerialNumber = SanitizeXss(asset.SerialNumber);
                        asset.Note = SanitizeXss(asset.Note);

                        // Save Asset
                        var bp = new BaseParameter<EAMAsset> { BaseModel = asset };
                        var saveResult = await _EAMAssetService.SaveAsync(bp);

                        if (saveResult?.BaseModel?.ID > 0)
                        {
                            importedCount++;

                            // 6. Create Transaction (Allocation) if user is assigned
                            if (!string.IsNullOrEmpty(item.Employee) && employeeMap.ContainsKey(item.Employee))
                            {
                                var transaction = new EAMTransaction
                                {
                                    Type = "allocation",
                                    Date = DateTime.Now,
                                    AssetID = asset.ID,
                                    AssetName = asset.Name,
                                    GiverUserName = "System",
                                    ReceiverUserID = item.Employee,
                                    ReceiverUserName = employeeMap.TryGetValue(item.Employee, out var empName) ? empName : item.Employee,
                                    Active = true,
                                    CreateDate = DateTime.Now
                                };
                                // Note: Saving transaction requires EAMTransactionService which might not be injected here.
                                // For now, we skip transaction creation in bulk to avoid dependency issues,
                                // or we assume the user will allocate manually later.
                                // Actually, let's try to save it if we can access the context directly.
                                _erpContext.EAMTransaction.Add(transaction);
                                await _erpContext.SaveChangesAsync();
                            }
                        }
                        else
                        {
                            errors.Add($"Dòng {rowNum}: Lưu thất bại - {saveResult?.Message ?? "Unknown error"}");
                            skippedCount++;
                        }
                    }
                    catch (Exception exRow)
                    {
                        errors.Add($"Dòng {rowNum}: Lỗi - {exRow.Message}");
                        skippedCount++;
                    }
                }

                return Ok(new
                {
                    success = importedCount > 0,
                    message = importedCount > 0 ? $"Imported {importedCount} assets." : "No assets imported.",
                    imported = importedCount,
                    skipped = skippedCount,
                    errors = errors
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, imported = 0, skipped = 0, errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost]
        [Route("UploadExcelAssets")]
        [RequestSizeLimit(100 * 1024 * 1024)]
        public async Task<IActionResult> UploadExcelAssets()
        {
            var result = new { success = false, message = "", imported = 0, skipped = 0, errors = new List<string>() };
            var errors = new List<string>();
            int importedCount = 0;   // rows actually INSERTED (new assets)
            int updatedCount = 0;    // rows that OVERWROTE an existing asset (matched by code)
            int skippedCount = 0;

            try
            {
                if (Request.Form.Files.Count == 0)
                    return BadRequest(new { success = false, message = "No file uploaded." });

                var file = Request.Form.Files[0];
                if (file.Length == 0)
                    return BadRequest(new { success = false, message = "Empty file." });
                if (file.Length > 100 * 1024 * 1024 || !Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new { success = false, message = "Only non-empty .xlsx files up to 100 MB are supported." });

                // Resolve the acting user from the client payload so imported rows get the
                // same audit stamp as manual saves (Create/Update By, Code, ID, Date).
                var importUserName = Request.Form["userName"].ToString();
                Membership importUser = null;
                if (!string.IsNullOrWhiteSpace(importUserName))
                {
                    importUser = _erpContext.Membership.AsNoTracking()
                        .FirstOrDefault(m => m.UserName == importUserName || m.Name == importUserName);
                }

                // Load caches for mapping
                var categories = _erpContext.EAMLookupItem.Where(x => x.Category == "asset_category" && x.Active == true).ToList();
                var locations = _erpContext.EAMLookupItem.Where(x => x.Category == "location" && x.Active == true).ToList();

                // Quyền đơn vị của user import: lấy từ MembershipCompany (ParentID = Membership.ID).
                // User thuộc công ty nào thì mới được import tài sản vào công ty đó. User không có
                // bản ghi MembershipCompany nào (admin/system) → danh sách rỗng → cho phép tất cả.
                var allowedCompanyIds = new HashSet<long>();
                if (importUser != null)
                {
                    var mcList = _erpContext.MembershipCompany
                        .Where(mc => mc.ParentID == importUser.ID && mc.Active == true && mc.CompanyID != null)
                        .Select(mc => mc.CompanyID.Value)
                        .ToList();
                    foreach (var id in mcList) allowedCompanyIds.Add(id);
                }

                // Load employees from RD DB (ContactPerson)
                // Using raw SQL helper as per existing pattern in this controller
                var employees = new List<dynamic>();
                try {
                    string sqlEmp = "SELECT EmployeeCode, FullName FROM ContactPerson WHERE Active = 1"; // Simplified, assuming table structure or using existing helper logic
                    // Actually, let's use the MySQLHelper pattern found in GetEmployeeCodesByDepartmentCode but select all
                    // Note: GlobalHelper.RD_MariaDBConectionString is used for ContactPerson
                    DataSet dsEmp = MySQLHelper.FillDataSetBySQL(GlobalHelper.RD_MariaDBConectionString, "SELECT EmployeeCode, FullName FROM ContactPerson");
                    if(dsEmp.Tables.Count > 0) {
                        foreach(DataRow row in dsEmp.Tables[0].Rows) {
                            employees.Add(new { Code = row["EmployeeCode"].ToString(), Name = row["FullName"].ToString() });
                        }
                    }
                } catch { /* Ignore employee load error, fallback to text match */ }

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        // Find the correct data sheet by name; skip hidden _LookupData sheet
                        ExcelWorksheet worksheet = package.Workbook.Worksheets["Asset Import Template"]
                                                ?? package.Workbook.Worksheets["Device Managerment (IT)"];
                        if (worksheet == null)
                        {
                            // Fallback: pick first visible sheet
                            foreach (var s in package.Workbook.Worksheets)
                            {
                                if (s.Hidden == OfficeOpenXml.eWorkSheetHidden.Visible && !s.Name.StartsWith("_"))
                                {
                                    worksheet = s;
                                    break;
                                }
                            }
                        }

                        if (worksheet == null)
                            return BadRequest(new { success = false, message = "Could not find worksheet." });

                        int rowCount = worksheet.Dimension.Rows;

                        // Load additional lookup caches for the 21-column input template
                        var assetGroups = _erpContext.EAMLookupItem.Where(x => x.Category == "ASSET_GROUP" && x.Active == true).ToList();
                        var conditions = _erpContext.EAMLookupItem.Where(x => x.Category == "delivery_condition" && x.Active == true).ToList();
                        var suppliers = _erpContext.EAMLookupItem.Where(x => x.Category == "supplier" && x.Active == true).ToList();

                        // Mapping dictionaries — support both VI and EN names for multilingual import
                        var catMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var c in categories)
                        {
                            if (!string.IsNullOrEmpty(c.Name)) catMap[c.Name] = c.ID.ToString();
                            if (!string.IsNullOrEmpty(c.NameEn)) catMap[c.NameEn] = c.ID.ToString();
                            if (!string.IsNullOrEmpty(c.Code)) catMap[c.Code] = c.ID.ToString();
                        }

                        var grpMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var g in assetGroups)
                        {
                            if (!string.IsNullOrEmpty(g.Name)) grpMap[g.Name] = g.ID.ToString();
                            if (!string.IsNullOrEmpty(g.NameEn)) grpMap[g.NameEn] = g.ID.ToString();
                            if (!string.IsNullOrEmpty(g.Code)) grpMap[g.Code] = g.ID.ToString();
                        }

                        var condMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var cd in conditions)
                        {
                            if (!string.IsNullOrEmpty(cd.Name)) condMap[cd.Name] = cd.Code;
                            if (!string.IsNullOrEmpty(cd.NameEn)) condMap[cd.NameEn] = cd.Code;
                            if (!string.IsNullOrEmpty(cd.Code)) condMap[cd.Code] = cd.Code;
                        }

                        var locMap = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                        foreach (var l in locations)
                        {
                            if (!string.IsNullOrEmpty(l.Name)) locMap[l.Name] = l.ID;
                            if (!string.IsNullOrEmpty(l.NameEn)) locMap[l.NameEn] = l.ID;
                            if (!string.IsNullOrEmpty(l.Code)) locMap[l.Code] = l.ID;
                        }

                        // Resolved display name per location id (so transaction LocationName is
                        // the canonical name, never the raw user-typed code/casing).
                        var locNameById = locations.ToDictionary(l => l.ID, l => l.Name ?? "");

                        // ── Company (đơn vị sở hữu) ──────────────────────────────────
                        // Cột 24 = "Company" (mã đơn vị). CHỈ đọc khi header cột 24 đúng
                        // là "Company" — file cũ để cột 24 là công thức "Verification
                        // Status", nếu đọc bừa sẽ báo lỗi "Unknown company".
                        var hasCompanyCol = string.Equals(
                            worksheet.Cells[1, 24].Value?.ToString().Trim(), "Company",
                            StringComparison.OrdinalIgnoreCase);
                        var companyByCode = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                        if (hasCompanyCol)
                        {
                            var companies = _erpContext.Company.Where(x => x.Active == true)
                                .Select(x => new { x.ID, x.Code, x.Name }).ToList();
                            foreach (var cmp in companies)
                            {
                                if (!string.IsNullOrEmpty(cmp.Code)) companyByCode[cmp.Code] = cmp.ID;
                                if (!string.IsNullOrEmpty(cmp.Name)) companyByCode[cmp.Name] = cmp.ID;
                            }
                        }
                        long defaultCompanyId = GlobalHelper.CompanyID ?? 0;

                        // Track codes already processed in THIS file to detect duplicate rows
                        // (previously the 2nd row silently overwrote the 1st via upsert).
                        var seenCodesInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        // DjgCode prefix → next sequence, seeded from the DB on first use and
                        // incremented in-memory so rows sharing a prefix in the same batch do
                        // not collide (GetNextCode only sees already-saved rows).
                        var djgSeqByPrefix = new Dictionary<string, int>(StringComparer.Ordinal);

                        // Deferred writes: nothing is persisted until EVERY row is valid.
                        var pendingAssets = new List<(EAMAsset asset, bool isUpdate, long? locId, string locName, int row)>();

                        // Start from row 2 (skip header)
                        for (int row = 2; row <= rowCount; row++)
                        {
                            try
                            {
                                // 20-column bilingual layout: type, identity, lookup and accounting fields.
                                var assetType = worksheet.Cells[row, 2].Value?.ToString().Trim();
                                var assetName = worksheet.Cells[row, 3].Value?.ToString().Trim();

                                // Fully blank rows (e.g. trailing empty Excel rows) are ignored
                                // silently and never counted as errors.
                                if (string.IsNullOrEmpty(assetName)
                                    && string.IsNullOrEmpty(assetType)
                                    && string.IsNullOrEmpty(worksheet.Cells[row, 4].Value?.ToString()?.Trim()))
                                    continue;
                                if (string.IsNullOrEmpty(assetName))
                                {
                                    errors.Add($"Row {row}: Asset Name is required.");
                                    continue;
                                }

                                var accountingCode = worksheet.Cells[row, 4].Value?.ToString().Trim();
                                var customerAssetCode = worksheet.Cells[row, 5].Value?.ToString().Trim();
                                var customerName = worksheet.Cells[row, 6].Value?.ToString().Trim();
                                var groupVal = worksheet.Cells[row, 7].Value?.ToString().Trim();
                                var categoryVal = worksheet.Cells[row, 8].Value?.ToString().Trim();
                                var supplier = worksheet.Cells[row, 9].Value?.ToString().Trim();
                                var model = worksheet.Cells[row, 10].Value?.ToString().Trim();
                                var serial = worksheet.Cells[row, 11].Value?.ToString().Trim();
                                var purchaseDateStr = worksheet.Cells[row, 12].Value?.ToString().Trim();
                                var priceStr = worksheet.Cells[row, 13].Value?.ToString().Trim();
                                var invoiceNumber = worksheet.Cells[row, 14].Value?.ToString().Trim();
                                var locationVal = worksheet.Cells[row, 15].Value?.ToString().Trim();
                                var conditionVal = worksheet.Cells[row, 16].Value?.ToString().Trim();
                                var factoryDivision = worksheet.Cells[row, 17].Value?.ToString().Trim();
                                var depreciationMonthsStr = worksheet.Cells[row, 18].Value?.ToString().Trim();
                                var warrantyUntilStr = worksheet.Cells[row, 19].Value?.ToString().Trim();
                                var note = worksheet.Cells[row, 20].Value?.ToString().Trim();
                                // Extra intake fields (columns 21-23, appended so legacy
                                // 20-column files keep working). "Verification Status" is a
                                // display-only formula column and has been moved past these.
                                var nameEn = worksheet.Cells[row, 21].Value?.ToString().Trim();
                                var declarationNumber = worksheet.Cells[row, 22].Value?.ToString().Trim();
                                var priceUsdStr = worksheet.Cells[row, 23].Value?.ToString().Trim();
                                // Cột 24 = Company (mã đơn vị sở hữu). Chỉ đọc khi có cột.
                                var companyVal = hasCompanyCol
                                    ? worksheet.Cells[row, 24].Value?.ToString().Trim()
                                    : null;

                                // Resolve đơn vị sở hữu theo thứ tự ưu tiên:
                                // 1) cột "Company" trong file (nếu có giá trị); mã lạ -> báo lỗi dòng;
                                // 2) đơn vị mặc định (đang đăng nhập).
                                long rowCompanyId = defaultCompanyId;
                                if (!string.IsNullOrEmpty(companyVal))
                                {
                                    if (companyByCode.TryGetValue(companyVal, out var cidRow))
                                    {
                                        rowCompanyId = cidRow;
                                    }
                                    else
                                    {
                                        errors.Add($"Row {row}: Unknown company '{companyVal}'.");
                                        continue;
                                    }
                                }

                                // Phân quyền: tài sản chỉ được import vào đơn vị thuộc QUYỀN
                                // của người đăng nhập (bảng MembershipCompany), KHÔNG so với
                                // GlobalHelper.CompanyID (appsettings hardcode = DJG). Nếu user
                                // ghi đơn vị X mà X không nằm trong danh sách được phép → từ chối.
                                // User không có bản ghi MembershipCompany nào → cho phép tất cả
                                // (admin/system upload tự do).
                                if (allowedCompanyIds.Count > 0 && rowCompanyId > 0
                                    && !allowedCompanyIds.Contains(rowCompanyId))
                                {
                                    errors.Add($"Row {row}: Đơn vị '{companyVal}' trong file không thuộc quyền của bạn. Bạn chỉ được import tài sản vào đơn vị được gán (MembershipCompany).");
                                    continue;
                                }

                                var normalizedAssetType = string.IsNullOrWhiteSpace(assetType)
                                    ? ""
                                    : (string.Equals(assetType, "customer", StringComparison.OrdinalIgnoreCase) ? "Customer" : "DJG");
                                int? depreciationMonths = int.TryParse(depreciationMonthsStr, out var dep) && dep >= 0 ? dep : null;
                                DateTime? warrantyUntil = DateTime.TryParse(warrantyUntilStr, out var warranty) ? warranty : null;

                                if (string.IsNullOrEmpty(normalizedAssetType))
                                {
                                    errors.Add($"Row {row}: Asset Type is required (DJG or Customer).");
                                    continue;
                                }
                                if (normalizedAssetType == "DJG" && string.IsNullOrEmpty(groupVal))
                                {
                                    errors.Add($"Row {row}: Group is required for DJG assets.");
                                    continue;
                                }

                                // Guard against the SAME code appearing twice in one file. The 2nd
                                // occurrence would otherwise silently overwrite the 1st via upsert,
                                // losing data while still reporting "imported".
                                var rowCodeKey = normalizedAssetType == "Customer"
                                    ? (customerAssetCode ?? accountingCode)
                                    : accountingCode;
                                if (!string.IsNullOrEmpty(rowCodeKey))
                                {
                                    if (!seenCodesInFile.Add(rowCodeKey))
                                    {
                                        errors.Add($"Row {row}: Duplicate code '{rowCodeKey}' already exists in this file.");
                                        continue;
                                    }
                                }

                                // 1. Resolve Group (required)
                                string groupId = null;
                                if (!string.IsNullOrEmpty(groupVal))
                                {
                                    grpMap.TryGetValue(groupVal, out groupId);
                                    if (groupId == null)
                                    {
                                        var gMatch = grpMap.Keys.FirstOrDefault(k => k.Equals(groupVal, StringComparison.OrdinalIgnoreCase));
                                        if (gMatch != null) groupId = grpMap[gMatch];
                                    }
                                }
                                // DJG assets must map to a real group. Without this, an unknown group
                                // name slipped through and produced an asset with no group + a garbage code.
                                if (normalizedAssetType == "DJG" && string.IsNullOrEmpty(groupId))
                                {
                                    errors.Add($"Row {row}: Unknown group '{groupVal}' for DJG asset.");
                                    continue;
                                }

                                // 2. Resolve Category (required)
                                string categoryId = "";
                                if (!string.IsNullOrEmpty(categoryVal))
                                {
                                    catMap.TryGetValue(categoryVal, out categoryId);
                                    if (categoryId == null)
                                    {
                                        var cMatch = catMap.Keys.FirstOrDefault(k => k.Equals(categoryVal, StringComparison.OrdinalIgnoreCase));
                                        if (cMatch != null) categoryId = catMap[cMatch];
                                    }
                                }
                                if (string.IsNullOrEmpty(categoryId))
                                {
                                    // Fallback to 'OTHER' if available
                                    catMap.TryGetValue("OTHER", out categoryId);
                                    if (string.IsNullOrEmpty(categoryId))
                                        catMap.TryGetValue("Thiết bị khác", out categoryId);
                                }
                                if (string.IsNullOrEmpty(categoryId))
                                {
                                    errors.Add($"Row {row}: Unknown category '{categoryVal}'");
                                    continue;
                                }

                                // Resolve Location from column 15. Nếu ô có giá trị nhưng
                                // KHÔNG khớp bất kỳ Name/NameEn/Code nào trong lookup 'location'
                                // thì báo lỗi rõ ràng — trước đây bị bỏ qua âm thầm khiến tài sản
                                // nhập về CurrentLocationID = NULL ("import không có location").
                                long? currentLocationId = null;
                                string resolvedLocationName = "";
                                if (!string.IsNullOrEmpty(locationVal))
                                {
                                    locMap.TryGetValue(locationVal, out var locId);
                                    if (locId > 0)
                                    {
                                        currentLocationId = locId;
                                        locNameById.TryGetValue(locId, out resolvedLocationName);
                                        resolvedLocationName ??= "";
                                    }
                                    else
                                    {
                                        errors.Add($"Row {row}: Unknown location '{locationVal}'. Vui lòng chọn từ dropdown hoặc dùng đúng Code/Name/NameEn trong danh mục Location.");
                                        continue;
                                    }
                                }

                                // 4. Parse additional fields
                                DateTime? purchaseDate = null;
                                if (worksheet.Cells[row, 12].Value is DateTime cellDate)
                                {
                                    purchaseDate = cellDate;
                                }
                                else if (!string.IsNullOrEmpty(purchaseDateStr))
                                {
                                    if (DateTime.TryParseExact(purchaseDateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var dt))
                                        purchaseDate = dt;
                                    else if (DateTime.TryParse(purchaseDateStr, out var dt2))
                                        purchaseDate = dt2;
                                }
                                // Price: prefer the raw numeric cell value. Only fall back to string
                                // parsing (which is culture-sensitive) when the cell is textual.
                                decimal? price = null;
                                var rawPriceCell = worksheet.Cells[row, 13].Value;
                                if (rawPriceCell is double dPrice)
                                {
                                    price = (decimal)dPrice;
                                }
                                else if (rawPriceCell is decimal mPrice)
                                {
                                    price = mPrice;
                                }
                                else if (rawPriceCell is int iPrice)
                                {
                                    price = iPrice;
                                }
                                else if (rawPriceCell is long lPrice)
                                {
                                    price = lPrice;
                                }
                                else if (!string.IsNullOrEmpty(priceStr))
                                {
                                    price = ParseImportedPrice(priceStr);
                                }
                                if (price.HasValue && price.Value < 0)
                                {
                                    errors.Add($"Row {row}: Purchase Price must not be negative ('{priceStr}').");
                                    continue;
                                }

                                // Price (USD): raw numeric cell preferred, else string parse.
                                decimal? priceUsd = null;
                                var rawPriceUsdCell = worksheet.Cells[row, 23].Value;
                                if (rawPriceUsdCell is double dPriceUsd)
                                {
                                    priceUsd = (decimal)dPriceUsd;
                                }
                                else if (rawPriceUsdCell is decimal mPriceUsd)
                                {
                                    priceUsd = mPriceUsd;
                                }
                                else if (rawPriceUsdCell is int iPriceUsd)
                                {
                                    priceUsd = iPriceUsd;
                                }
                                else if (rawPriceUsdCell is long lPriceUsd)
                                {
                                    priceUsd = lPriceUsd;
                                }
                                else if (!string.IsNullOrEmpty(priceUsdStr))
                                {
                                    // USD column is always parsed with the invariant (US) convention:
                                    // '.' is the decimal separator, ',' is the thousands separator.
                                    priceUsd = ParseImportedPrice(priceUsdStr, usDecimalSeparator: true);
                                }
                                if (priceUsd.HasValue && priceUsd.Value < 0)
                                {
                                    errors.Add($"Row {row}: Price USD must not be negative ('{priceUsdStr}').");
                                    continue;
                                }

                                // Condition is a physical condition only; new Excel imports enter the warehouse.
                                string conditionCode = null;
                                if (!string.IsNullOrEmpty(conditionVal))
                                    condMap.TryGetValue(conditionVal, out conditionCode);
                                if (string.IsNullOrEmpty(conditionCode))
                                {
                                    errors.Add($"Row {row}: Unknown Condition '{conditionVal}'");
                                    continue;
                                }

                                var combinedNote = note;

                                // 5. Create Asset with 23-column data
                                var asset = new EAMAsset
                                {
                                    Name = assetName,
                                    Category = categoryId,
                                    AssetCode = accountingCode,
                                    CustomerAssetCode = customerAssetCode,
                                    CustomerName = customerName,
                                    SerialNumber = serial,
                                    Model = model,
                                    CurrentLocationID = currentLocationId,
                                    Condition = conditionCode,
                                    Status = "in_stock",
                                    PurchaseDate = purchaseDate,
                                    PurchasePrice = price,
                                    PriceUSD = priceUsd,
                                    Supplier = supplier,
                                    InvoiceNumber = invoiceNumber,
                                    DeclarationNumber = declarationNumber,
                                    NameEn = nameEn,
                                    DepreciationMonths = depreciationMonths,
                                    WarrantyUntil = warrantyUntil,
                                    FactoryDivision = factoryDivision,
                                    Note = combinedNote,
                                    Active = true,
                                    // FIX: import tạo entity trực tiếp qua DbContext nên KHÔNG đi
                                    // qua EAMAssetService.InitializationSave (nơi set
                                    // CompanyID ?? GlobalHelper.CompanyID). Thiếu dòng này thì
                                    // asset nhập có CompanyID = NULL, mà GetAllToListAsync lọc
                                    // WHERE CompanyID == <company đang login> -> dòng mới lưu
                                    // được nhưng VÔ HÌNH trong danh sách ("import thành công
                                    // nhưng không thấy tài sản").
                                    // rowCompanyId = đơn vị từ cột "Company" (nếu có), ngược lại
                                    // là đơn vị đang đăng nhập.
                                    CompanyID = rowCompanyId,
                                    CreateDate = DateTime.Now,
                                    AssetType = normalizedAssetType
                                };

                                // Set Group if resolved (GroupID is long?)
                                if (!string.IsNullOrEmpty(groupId) && long.TryParse(groupId, out var grpIdLong))
                                    asset.GroupID = grpIdLong;

                                // Stamp the acting user (mirrors BaseRepository.Initialization for
                                // manual saves). Applied to both the create and update branches below.
                                if (importUser != null)
                                {
                                    asset.CreateUserID = importUser.ID;
                                    asset.CreateUserCode = importUser.UserName;
                                    asset.CreateUserName = string.IsNullOrEmpty(importUser.Name) ? importUser.UserName : importUser.Name;
                                }
                                else if (!string.IsNullOrWhiteSpace(importUserName))
                                {
                                    asset.CreateUserName = importUserName;
                                }
                                asset.UpdateDate = asset.CreateDate;
                                asset.UpdateUserID = asset.CreateUserID;
                                asset.UpdateUserCode = asset.CreateUserCode;
                                asset.UpdateUserName = asset.CreateUserName;

                                // Upsert: match on Accounting Code, or (for Customer assets) on the
                                // Customer Asset Code. Previously Customer rows had no AssetCode so
                                // every re-import created a duplicate row.
                                EAMAsset existingAsset = null;
                                if (!string.IsNullOrEmpty(accountingCode))
                                {
                                    existingAsset = await _erpContext.EAMAsset
                                        .FirstOrDefaultAsync(a => a.Active == true &&
                                            (a.AssetCode == accountingCode || a.Code == accountingCode));
                                }
                                if (existingAsset == null && normalizedAssetType == "Customer" && !string.IsNullOrEmpty(customerAssetCode))
                                {
                                    existingAsset = await _erpContext.EAMAsset
                                        .FirstOrDefaultAsync(a => a.Active == true &&
                                            a.CustomerAssetCode == customerAssetCode);
                                }

                                if (existingAsset != null)
                                {
                                    // Update existing asset with new data from Excel
                                    existingAsset.Name = assetName;
                                    existingAsset.Category = categoryId;
                                    existingAsset.SerialNumber = serial;
                                    existingAsset.Model = model;
                                    existingAsset.CurrentLocationID = currentLocationId;
                                    // Preserve the existing operational status during an import update.
                                    existingAsset.PurchaseDate = purchaseDate;
                                    existingAsset.PurchasePrice = price;
                                    existingAsset.PriceUSD = priceUsd;
                                    existingAsset.Supplier = supplier;
                                    existingAsset.Note = combinedNote;
                                    existingAsset.InvoiceNumber = invoiceNumber;
                                    existingAsset.DeclarationNumber = declarationNumber;
                                    existingAsset.NameEn = nameEn;
                                    existingAsset.CustomerAssetCode = customerAssetCode;
                                    existingAsset.CustomerName = customerName;
                                    existingAsset.Condition = conditionCode;
                                    // Preserve the existing operational status during an import update.
                                    existingAsset.DepreciationMonths = depreciationMonths;
                                    existingAsset.WarrantyUntil = warrantyUntil;
                                    existingAsset.FactoryDivision = factoryDivision;
                                    existingAsset.AssetType = normalizedAssetType;
                                    existingAsset.UpdateDate = DateTime.Now;
                                    // Heal rows imported before the CompanyID fix: those rows
                                    // were saved with CompanyID = NULL and are therefore hidden
                                    // from GetAllToListAsync (which filters by logged-in
                                    // company). Only back-fill when NULL/0, never overwrite a
                                    // row that already belongs to a company.
                                    // Nếu file có cột Company và đơn vị khác dòng cũ -> cập nhật
                                    // sang đơn vị mới (người dùng chủ động đổi đơn vị sở hữu).
                                    if (existingAsset.CompanyID == null || existingAsset.CompanyID <= 0)
                                    {
                                        if (rowCompanyId > 0) existingAsset.CompanyID = rowCompanyId;
                                    }
                                    else if (hasCompanyCol && !string.IsNullOrEmpty(companyVal) && rowCompanyId > 0)
                                    {
                                        existingAsset.CompanyID = rowCompanyId;
                                    }
                                    if (importUser != null)
                                    {
                                        existingAsset.UpdateUserID = importUser.ID;
                                        existingAsset.UpdateUserCode = importUser.UserName;
                                        existingAsset.UpdateUserName = string.IsNullOrEmpty(importUser.Name) ? importUser.UserName : importUser.Name;
                                    }
                                    else if (!string.IsNullOrWhiteSpace(importUserName))
                                    {
                                        existingAsset.UpdateUserName = importUserName;
                                    }
                                    if (!string.IsNullOrEmpty(groupId) && long.TryParse(groupId, out var grpIdUpd))
                                        existingAsset.GroupID = grpIdUpd;
                                    // Keep existing DjgCode — do not regenerate on update
                                    asset = existingAsset;
                                }
                                else
                                {
                                    // DJG assets get a generated DjgCode using the same logic as the
                                    // intake form (GetNextCode). Customer assets are identified by
                                    // CustomerAssetCode/AccountingCode and must NOT receive a DJG code.
                                    if (normalizedAssetType == "DJG" && !string.IsNullOrEmpty(groupId) && !string.IsNullOrEmpty(categoryId))
                                    {
                                        try
                                        {
                                            var grpItem = assetGroups.FirstOrDefault(g => g.ID.ToString() == groupId);
                                            // abbr = 2 ký tự đầu của MÃ LOẠI tài sản (LAPTOP→LA, CPU→CP...)
                                            // — giống màn nhập tay (asset-list.generateDJGCode) và mã cũ.
                                            var catItem = categories.FirstOrDefault(c => c.ID.ToString() == categoryId);
                                            string catCode;
                                            if (!string.IsNullOrEmpty(catItem?.Code))
                                            {
                                                catCode = catItem.Code.ToUpper();
                                            }
                                            else if (!string.IsNullOrEmpty(catItem?.Name))
                                            {
                                                // Derive abbreviation from category name if code missing
                                                var words = catItem.Name.Split(new[] { ' ', '-', '/' }, StringSplitOptions.RemoveEmptyEntries);
                                                if (words.Length >= 2)
                                                    catCode = string.Concat(words.Take(2).Select(w => w[0])).ToUpper();
                                                else if (words.Length == 1 && words[0].Length >= 2)
                                                    catCode = words[0].Substring(0, 2).ToUpper();
                                                else
                                                    catCode = "XX";
                                            }
                                            else
                                            {
                                                catCode = "XX";
                                            }
                                            var abbr = catCode.Length >= 2 ? catCode.Substring(0, 2) : catCode.PadRight(2, 'X');
                                            // Segment đầu = SortOrder của nhóm (không phải GroupID) để khớp
                                            // màn nhập tay (asset-list.generateDJGCode) và mã đã migrate.
                                            var grpSort = (grpItem?.SortOrder ?? 0).ToString().PadLeft(3, '0');
                                            var prefix = $"DJ-{grpSort}-{categoryId.PadLeft(3, '0')}-{abbr}-";
                                            // GetNextCode only sees saved rows, so reserve a running
                                            // sequence per prefix for the whole batch to avoid collisions.
                                            if (!djgSeqByPrefix.TryGetValue(prefix, out var nextSeq))
                                            {
                                                var existing = _EAMAssetService.GetNextCode(prefix); // e.g. "...-0007"
                                                var tail = existing.Substring(prefix.Length);
                                                nextSeq = int.TryParse(tail, out var parsed) ? parsed : 1;
                                            }
                                            asset.DjgCode = $"{prefix}{nextSeq:D4}";
                                            djgSeqByPrefix[prefix] = nextSeq + 1;
                                        }
                                        catch
                                        {
                                            asset.DjgCode = $"IMPORT-{row}-{DateTime.Now.Ticks}";
                                        }
                                    }
                                    _erpContext.EAMAsset.Add(asset);
                                }

                                // Defer persistence until the whole file has been validated.
                                pendingAssets.Add((asset, existingAsset != null, currentLocationId, resolvedLocationName, row));
                            }
                            catch (Exception exRow)
                            {
                                errors.Add($"Row {row}: {exRow.Message}");
                            }
                        }

                        // ── Phase B: only write when EVERY row is valid (all-or-nothing) ──
                        if (errors.Count > 0)
                        {
                            return BadRequest(new
                            {
                                success = false,
                                message = $"File có {errors.Count} lỗi. Vui lòng sửa và upload lại — chưa có dữ liệu nào được lưu.",
                                imported = 0,
                                skipped = 0,
                                errors = errors
                            });
                        }

                        // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure)
                        // KHÔNG cho phép tự mở transaction thủ công — phải bọc trong
                        // CreateExecutionStrategy() để toàn bộ khối là một đơn vị retry được.
                        // Thiếu bước này thì BeginTransactionAsync ném lỗi
                        // "does not support user-initiated transactions" và import fail.
                        var strategy = _erpContext.Database.CreateExecutionStrategy();
                        await strategy.ExecuteAsync(async () =>
                        {
                            using var dbTx = await _erpContext.Database.BeginTransactionAsync();
                            try
                            {
                                // Persist assets (inserts + updates) in one shot to obtain new IDs.
                                await _erpContext.SaveChangesAsync();
                                // Report inserts and overwrites separately: a row whose code matched an
                                // existing asset is an UPDATE (its data replaces the old record), not a
                                // new asset. Previously both were counted as "imported", so the UI claimed
                                // "Đã thêm N tài sản" while some of those were silent overwrites.
                                importedCount = pendingAssets.Count(p => !p.isUpdate);
                                updatedCount  = pendingAssets.Count(p =>  p.isUpdate);

                                // Create import transactions now that asset IDs exist.
                                foreach (var p in pendingAssets)
                                {
                                    _erpContext.EAMTransaction.Add(new EAMTransaction
                                    {
                                        Type = "import",
                                        Date = DateTime.Now,
                                        AssetID = p.asset.ID,
                                        AssetName = p.asset.Name,
                                        LocationID = p.locId,
                                        LocationName = p.locName,
                                        Note = $"Imported from Excel row {p.row}",
                                        Active = true,
                                        CreateDate = DateTime.Now
                                    });
                                }
                                await _erpContext.SaveChangesAsync();
                                await dbTx.CommitAsync();
                            }
                            catch
                            {
                                await dbTx.RollbackAsync();
                                throw;
                            }
                        });
                    }
                }

                var importMessage = updatedCount > 0
                    ? $"Import completed. Thêm mới {importedCount} tài sản, cập nhật (ghi đè) {updatedCount} tài sản đã có."
                    : "Import completed.";
                return Ok(new { success = true, message = importMessage, imported = importedCount, updated = updatedCount, skipped = skippedCount, errors = errors });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, imported = importedCount, updated = updatedCount, skipped = skippedCount, errors = errors });
            }
        }

        /// <summary>
        /// Parse a purchase price typed as text. Supports Vietnamese thousand-separated
        /// values ("1.500.000" → 1500000) as well as plain decimal values ("1234567.89").
        /// Previously all values were parsed with the vi-VN culture, so a plain decimal
        /// like "1234567.89" was read as 123456789 (dots treated as thousand separators).
        /// </summary>
        /// <summary>
        /// Parse a price string coming from the import sheet.
        /// <paramref name="usDecimalSeparator"/> controls how the separators are read:
        ///   - false (default, VND / Purchase Price): the separators are ambiguous, so we
        ///     heuristically treat a '.', ',' or a lone separator followed by exactly 3 digits
        ///     as a thousands grouping ("1.500.000" → 1500000) while shorter groups stay decimal.
        ///   - true (Price USD): the value is ALWAYS read with the US/invariant convention —
        ///     '.' is the decimal point and ',' is the thousands separator. This is what the
        ///     USD column uses, so "2739.944" is 2739.944 USD, never 2739944.
        /// </summary>
        private static decimal? ParseImportedPrice(string raw, bool usDecimalSeparator = false)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            var s = raw.Trim().Replace("₫", "").Replace("VND", "").Replace(" ", "").Trim();
            if (s.Length == 0) return null;

            // USD column: unambiguous US convention — drop ',' (thousands), '.' stays decimal.
            if (usDecimalSeparator)
            {
                var us = s.Replace(",", "");
                if (decimal.TryParse(us, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var vUs))
                    return vUs;
                // Fall back to letting .NET handle oddities (sign, etc.).
                if (decimal.TryParse(us, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var vUsAny))
                    return vUsAny;
                return null;
            }

            var hasComma = s.Contains(',');
            var hasDot = s.Contains('.');

            // Ambiguous: both separators present, or a lone separator followed by exactly
            // 3 digits and no decimal intent → treat separators as thousands grouping.
            if (hasComma && hasDot)
            {
                // Last occurring separator is the decimal point.
                var lastComma = s.LastIndexOf(',');
                var lastDot = s.LastIndexOf('.');
                var normalized = lastDot > lastComma
                    ? s.Replace(",", "")                                   // 1,234,567.89
                    : s.Replace(".", "").Replace(",", ".");                // 1.234.567,89
                if (decimal.TryParse(normalized, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var vBoth))
                    return vBoth;
            }
            else if (hasDot)
            {
                var parts = s.Split('.');
                // A lone dot is NOT a thousands separator when the integral part has more
                // than 3 digits: vi-VN groups the WHOLE integral part ("2.739.944"), so a
                // string like "2739.944" or "3072.472" is a genuine decimal (2739.944), not
                // 2739944. Only treat dots as thousands grouping when the leading group is
                // 1–3 digits and every following group is exactly 3 digits ("1.500.000").
                var thousandsLike = parts.Length >= 3
                    && parts[0].Length >= 1 && parts[0].Length <= 3
                    && parts.Skip(1).All(p => p.Length == 3);
                if (thousandsLike)
                {
                    if (decimal.TryParse(s.Replace(".", ""), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var vThousands))
                        return vThousands;
                }
                // Otherwise it is a genuine decimal point ("1234567.89", "2739.944").
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var vDecimal))
                    return vDecimal;
            }

            // Plain value, or comma as decimal separator.
            if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var vInvariant))
                return vInvariant;
            if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.GetCultureInfo("vi-VN"), out var vVi))
                return vVi;
            return null;
        }

        /// <summary>
        /// Danh sách đơn vị (Company) active — dùng cho dropdown chọn Company ở
        /// form Nhập kho và (nếu cần) ở màn import. Trả {ID, Code, Name}.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [Route("GetImportCompanies")]
        public IActionResult GetImportCompanies()
        {
            try
            {
                var list = _erpContext.Company
                    .Where(x => x.Active == true && x.Code != null && x.Code != "")
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Code)
                    .Select(x => new { x.ID, x.Code, x.Name })
                    .ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("DownloadTemplate")]
        public IActionResult DownloadTemplate([FromQuery] string lang = "vi")
        {
            try
            {
                lang = (lang ?? "vi").Trim().ToLowerInvariant();
                if (lang != "en" && lang != "ko") lang = "vi";

                // Generate template dynamically with dropdown data from DB lookup items.
                // Dropdowns reflect real data so users always see current valid values.
                var assetGroups = _erpContext.EAMLookupItem
                    .Where(x => x.Category == "ASSET_GROUP" && x.Active == true)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
                    .ToList();
                var assetGroupValues = assetGroups.Select(x => lang == "en" ? (x.NameEn ?? x.Name) : lang == "ko" ? (x.NameKr ?? x.Name) : x.Name).ToList();

                var categories = _erpContext.EAMLookupItem
                    .Where(x => x.Category == "asset_category" && x.Active == true)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
                    .ToList();
                var categoryValues = categories.Select(x => lang == "en" ? (x.NameEn ?? x.Name) : lang == "ko" ? (x.NameKr ?? x.Name) : x.Name).ToList();

                var conditions = _erpContext.EAMLookupItem
                    .Where(x => x.Category == "delivery_condition" && x.Active == true)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
                    .ToList();
                var conditionValues = conditions.Select(x => lang == "en" ? (x.NameEn ?? x.Name) : lang == "ko" ? (x.NameKr ?? x.Name) : x.Name).ToList();

                var locations = _erpContext.EAMLookupItem
                    .Where(x => x.Category == "location" && x.Active == true)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
                    .ToList();
                var locationValues = locations.Select(x => lang == "en" ? (x.NameEn ?? x.Name) : lang == "ko" ? (x.NameKr ?? x.Name) : x.Name).ToList();

                var suppliers = _erpContext.EAMLookupItem
                    .Where(x => x.Category == "supplier" && x.Active == true)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
                    .ToList();
                var supplierValues = suppliers.Select(x => lang == "en" ? (x.NameEn ?? x.Name) : lang == "ko" ? (x.NameKr ?? x.Name) : x.Name).ToList();

                // Danh mục KHÁCH HÀNG (lookup category 'Customer') — cho dropdown cột
                // "Customer Name" (cột 6). Dùng Code làm giá trị (EAMAsset.CustomerName
                // lưu theo Code, ví dụ PKI/ZDA) để khớp với dữ liệu đã có và với bộ lọc
                // "Khách hàng" ở sidebar. Fallback về Name khi item không có Code.
                var customers = _erpContext.EAMLookupItem
                    .Where(x => x.Category == "Customer" && x.Active == true)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
                    .ToList();
                var customerValues = customers
                    .Select(x => string.IsNullOrWhiteSpace(x.Code) ? x.Name : x.Code)
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Distinct()
                    .ToList();

                // Danh sách đơn vị (Company) cho dropdown cột "Company" — dùng Code làm
                // giá trị hợp lệ khi import (backend map Code -> CompanyID).
                var companyValues = _erpContext.Company
                    .Where(x => x.Active == true && x.Code != null && x.Code != "")
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Code)
                    .Select(x => x.Code)
                    .ToList();

                using var package = new ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Asset Import Template");

                // Headers for DJG and customer assets (24 input columns).
                // Column 24 = Company (đơn vị sở hữu) — KHÔNG bắt buộc; để trống thì
                // backend fallback về CompanyID đang đăng nhập. "Verification Status"
                // là cột công thức hiển thị nên nằm SAU cùng (cột 25).
                var headers = new[]
                {
                    "STT", "Asset Type *", "Asset Name *", "Accounting Code",
                    "Customer Asset Code", "Customer Name", "Group", "Category *",
                    "Supplier", "Model", "Serial Number", "Purchase Date", "Purchase Price",
                    "Invoice Number", "Location", "Condition *", "Factory Division",
                    "Depreciation Months", "Warranty Until", "Notes",
                    "Asset Name (EN)", "Declaration Number", "Price (USD)",
                    "Company"
                };

                for (int c = 0; c < headers.Length; c++)
                {
                    ws.Cells[1, c + 1].Value = headers[c];
                    ws.Cells[1, c + 1].Style.Font.Bold = true;
                    ws.Cells[1, c + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells[1, c + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(47, 84, 150));
                    ws.Cells[1, c + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    ws.Cells[1, c + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    ws.Cells[1, c + 1].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    ws.Cells[1, c + 1].Style.WrapText = true;
                }

                // Highlight required columns (red header)
                foreach (var reqCol in new[] { 2, 3, 8, 16 }) // Asset Type, Asset Name, Category, Condition
                {
                    ws.Cells[1, reqCol].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(192, 0, 0));
                }

                // Auto-fit column widths
                for (int c = 1; c <= headers.Length; c++)
                {
                    ws.Column(c).Width = Math.Max(14, headers[c - 1].Length + 3);
                }

                // Hidden sheet for dropdown lists (avoids 255-char inline formula limit)
                var lookupWs = package.Workbook.Worksheets.Add("_LookupData");
                lookupWs.Hidden = OfficeOpenXml.eWorkSheetHidden.Hidden;
                int lookupCol = 1;

                // Helper: write items to the hidden sheet and expose them as a workbook name.
                // Excel list validation cannot use a direct range on another worksheet.
                string WriteLookupList(List<string> items, string listName)
                {
                    if (items.Count == 0) return null;
                    for (int r = 0; r < items.Count; r++)
                        lookupWs.Cells[r + 1, lookupCol].Value = items[r];
                    var lookupRange = lookupWs.Cells[1, lookupCol, items.Count, lookupCol];
                    package.Workbook.Names.Add(listName, lookupRange);
                    lookupCol++;
                    return listName;
                }

                // Pre-write all lookup lists to hidden sheet
                var groupRef = WriteLookupList(assetGroupValues, "AssetGroupList");
                var categoryRef = WriteLookupList(categoryValues, "AssetCategoryList");
                var supplierRef = WriteLookupList(supplierValues, "AssetSupplierList");
                var locationRef = WriteLookupList(locationValues, "AssetLocationList");
                var conditionRef = WriteLookupList(conditionValues, "AssetConditionList");
                var companyRef = WriteLookupList(companyValues, "AssetCompanyList");
                var customerRef = WriteLookupList(customerValues, "AssetCustomerList");

                // Helper to add dropdown validation using a workbook-defined list name
                void AddDropdown(int col, string listRef, bool required)
                {
                    if (listRef == null) return;
                    var range = ws.Cells[2, col, 1000, col];
                    var dv = range.DataValidation.AddListDataValidation();
                    dv.Formula.ExcelFormula = listRef;
                    dv.AllowBlank = !required;
                    dv.ShowErrorMessage = true;
                    dv.ErrorTitle = "Invalid Value";
                    dv.Error = "Please select from the dropdown list.";
                }

                // Apply dropdowns referencing hidden sheet ranges
                AddDropdown(7, groupRef, false);       // Group
                AddDropdown(8, categoryRef, true);     // Category
                AddDropdown(9, supplierRef, false);    // Supplier
                AddDropdown(6, customerRef, false);    // Customer Name (khách hàng — không bắt buộc)
                AddDropdown(15, locationRef, false);   // Location
                AddDropdown(16, conditionRef, true);   // Condition
                AddDropdown(24, companyRef, false);    // Company (đơn vị sở hữu — không bắt buộc)

                // Asset Type dropdown (DJG or Customer).
                var typeRange = ws.Cells[2, 2, 1000, 2];
                var typeDv = typeRange.DataValidation.AddListDataValidation();
                typeDv.Formula.ExcelFormula = "\"DJG,Customer\"";
                typeDv.AllowBlank = false;

                // Factory Division dropdown (small fixed set — safe inline)
                var divRange = ws.Cells[2, 17, 1000, 17];
                var divDv = divRange.DataValidation.AddListDataValidation();
                divDv.Formula.ExcelFormula = "\"DJG,PKI,Other\"";
                divDv.AllowBlank = true;

                // Verification Status formula (column 25 — after the 3 appended intake
                // columns 21-23 and the new Company column 24). Display-only.
                ws.Cells[1, 25].Value = "Verification Status";
                ws.Cells[1, 25].Style.Font.Bold = true;
                ws.Cells[1, 25].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[1, 25].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                ws.Cells[1, 25].Style.Font.Color.SetColor(System.Drawing.Color.White);
                ws.Column(25).Width = 20;
                for (int r = 2; r <= 1000; r++)
                {
                    ws.Cells[r, 25].Formula = $"IF(AND(J{r}=\"\",K{r}=\"\"),\"Chưa xác minh\",\"Đã xác minh\")";
                }

                // Freeze top row
                ws.View.FreezePanes(2, 1);

                // Guide sheet
                var guide = package.Workbook.Worksheets.Add("Guide");
                var guideLines = new[]
                {
                    "HƯỚNG DẪN NHẬP TÀI SẢN / ASSET IMPORT GUIDE",
                    "",
                    "TIẾNG VIỆT:",
                    "1. Điền thông tin vào sheet \"Asset Import Template\" (từ dòng 2).",
                    "2. Cột có dấu (*) là bắt buộc: Asset Name, Category, Condition. Group bắt buộc với tài sản DJG.",
                    "3. Cột có dropdown hãy click mũi tên để chọn — KHÔNG gõ tay.",
                    "4. Legacy Model/Serial: giữ nguyên dữ liệu cũ từ file kế toán.",
                    "5. Model và Serial Number: để trống nếu không biết. Hệ thống tự đánh dấu \"Chưa xác minh\".",
                    "6. Ngày tháng: định dạng dd/mm/yyyy.",
                    "7. Status độc lập với Condition: chọn trạng thái vận hành phù hợp; để trống sẽ mặc định Trong kho.",
                    "8. Asset Name (EN) / Declaration Number / Price (USD): không bắt buộc. Price (USD) là giá USD gốc của tờ khai, tách biệt với Purchase Price (VND).",
                    "9. Company: chọn ĐƠN VỊ sở hữu tài sản (DJG/PKI/ZDA...). KHÔNG bắt buộc — để trống sẽ dùng đơn vị đang đăng nhập.",
                    "10. Customer Name: chọn KHÁCH HÀNG (PKI/ZDA...) từ dropdown cho tài sản loại Customer — KHÔNG gõ tay.",
                    "",
                    "ENGLISH:",
                    "1. Fill asset info in \"Asset Import Template\" sheet (from row 2).",
                    "2. Columns marked (*) are required: Asset Name, Category, Condition. Group is required for DJG assets.",
                    "3. For dropdown columns, click the arrow to select — do NOT type manually.",
                    "4. Legacy Model/Serial: keep original data from accounting files.",
                    "5. Model and Serial Number: leave blank if unknown. System auto-marks as unverified.",
                    "6. Date format: dd/mm/yyyy.",
                    "7. Status is independent from Condition; blank Status defaults to In stock.",
                    "8. Asset Name (EN) / Declaration Number / Price (USD): optional. Price (USD) is the original USD price on the declaration, separate from Purchase Price (VND).",
                    "9. Company: pick the OWNING unit (DJG/PKI/ZDA...). Optional — blank defaults to the logged-in unit.",
                    "10. Customer Name: pick the CUSTOMER (PKI/ZDA...) from the dropdown for Customer-type assets — do NOT type manually.",
                };
                for (int i = 0; i < guideLines.Length; i++)
                {
                    guide.Cells[i + 1, 1].Value = guideLines[i];
                    if (i == 0) { guide.Cells[i + 1, 1].Style.Font.Bold = true; guide.Cells[i + 1, 1].Style.Font.Size = 14; }
                    else if (guideLines[i] == "TIẾNG VIỆT:" || guideLines[i] == "ENGLISH:") { guide.Cells[i + 1, 1].Style.Font.Bold = true; guide.Cells[i + 1, 1].Style.Font.Size = 12; }
                }
                guide.Column(1).Width = 100;

                var bytes = package.GetAsByteArray();
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "EAM_Asset_Import_Template.xlsx");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
