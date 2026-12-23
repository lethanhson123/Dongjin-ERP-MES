using System.Text.RegularExpressions;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Data.Model;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMSparePartController : BaseController<EAMSparePart, IEAMSparePartService>
    {
        private readonly IEAMSparePartService _EAMSparePartService;
        private readonly Context.Context.Context _erpContext;

        public EAMSparePartController(
            IEAMSparePartService EAMSparePartService,
            Context.Context.Context erpContext,
            IWebHostEnvironment WebHostEnvironment) : base(EAMSparePartService, WebHostEnvironment)
        {
            _EAMSparePartService = EAMSparePartService;
            _erpContext = erpContext;
        }

        [HttpPost]
        [Route("GetAllWithBomDemand")]
        public virtual async Task<BaseResult<EAMSparePart>> GetAllWithBomDemand()
        {
            var result = new BaseResult<EAMSparePart>();
            try
            {
                result = await _EAMSparePartService.GetAllWithBomDemandAsync();
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("CreateLinkedSparePart")]
        public virtual async Task<BaseResult<EAMSparePart>> CreateLinkedSparePart()
        {
            var result = new BaseResult<EAMSparePart>();
            try
            {
                var baseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMSparePart>>(Request.Form["BaseParameter"]);
                var model = baseParameter?.BaseModel;
                if (model == null)
                {
                    result.StatusCode = 400;
                    result.Message = "Invalid spare part data.";
                    return result;
                }

                var isNew = model.ID <= 0;
                model.Code = model.Code?.Trim();
                model.Name = Regex.Replace(model.Name ?? "", "<[^>]*>", "").Trim();
                model.Description = Regex.Replace(model.Description ?? "", "<[^>]*>", "").Trim();
                model.TechnicalSpecs = Regex.Replace(model.TechnicalSpecs ?? "", "<[^>]*>", "").Trim();

                if (string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.Name))
                {
                    result.StatusCode = 400;
                    result.Message = "Spare part code and name are required.";
                    return result;
                }
                if ((model.CurrentStock ?? 0) < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Current stock cannot be negative.";
                    return result;
                }
                if ((model.UnitPrice ?? 0) < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Unit price cannot be negative.";
                    return result;
                }
                if ((model.MinStock ?? 0) < 0 || (model.MaxStock ?? 0) < 0
                    || (model.MaxStock ?? 0) > 0 && (model.MinStock ?? 0) > model.MaxStock)
                {
                    result.StatusCode = 400;
                    result.Message = "Stock limits are invalid.";
                    return result;
                }

                var duplicate = _EAMSparePartService.GetByCondition(
                    part => part.Active == true && part.Code == model.Code)
                    .Any(part => part.ID != model.ID);
                if (duplicate)
                {
                    result.StatusCode = 400;
                    result.Message = $"Spare part code '{model.Code}' already exists.";
                    return result;
                }

                model.ID = isNew ? 0 : model.ID;
                model.Active = true;

                if ((model.UnitPrice ?? 0) > 999999999m)
                {
                    result.StatusCode = 400;
                    result.Message = "Unit price exceeds maximum allowed value (999,999,999).";
                    return result;
                }
                if (!string.IsNullOrEmpty(model.Code) && !Regex.IsMatch(model.Code, @"^[a-zA-Z0-9\-_\.]+$"))
                {
                    result.StatusCode = 400;
                    result.Message = "Code can only contain letters, numbers, dash, underscore and dot.";
                    return result;
                }
                result = await _EAMSparePartService.CreateLinkedSparePartAsync(baseParameter, isNew);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = $"{ex.GetType().Name}: {ex.Message}";
                if (ex.InnerException != null)
                    result.Message += $" | Inner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}";
            }
            return result;
        }

        [HttpGet]
        [Route("DownloadTemplate")]
        public IActionResult DownloadTemplate([FromQuery] string lang = "vi")
        {
            lang = (lang ?? "vi").Trim().ToLowerInvariant();
            if (lang != "en" && lang != "ko") lang = "vi";

            var lookups = LoadImportLookups();

            // Localized dropdown values so an English/Korean user sees matching labels
            // (mirrors the Asset import template). Falls back to Name when a translation
            // is missing.
            string Loc(EAMLookupItem x) => lang == "en"
                ? (!string.IsNullOrWhiteSpace(x.NameEn) ? x.NameEn : x.Name)
                : lang == "ko"
                    ? (!string.IsNullOrWhiteSpace(x.NameKr) ? x.NameKr : x.Name)
                    : x.Name;

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Spare Part Import Template");

            // STT is the row-number column (same as the Asset template) so users get a
            // consistent layout. Data columns start at column 2.
            var headers = new[] { "STT", "Code *", "Name *", "Category", "Stamp Code", "Group", "Technical Specs", "Model", "Unit", "Supplier", "Min Stock", "Max Stock", "Location" };
            for (var i = 0; i < headers.Length; i++)
            {
                ws.Cells[1, i + 1].Value = headers[i];
                ws.Cells[1, i + 1].Style.Font.Bold = true;
                ws.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(47, 84, 150));
                ws.Cells[1, i + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                ws.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[1, i + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[1, i + 1].Style.WrapText = true;
            }
            // Highlight required columns (red header)
            foreach (var reqCol in new[] { 2, 3 }) // Code, Name
            {
                ws.Cells[1, reqCol].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(192, 0, 0));
            }
            // Auto-fit column widths
            for (var i = 0; i < headers.Length; i++)
            {
                ws.Column(i + 1).Width = Math.Max(14, headers[i].Length + 3);
            }

            var guide = package.Workbook.Worksheets.Add("Guide");
            var guideLines = new[]
            {
                "HƯỚNG DẪN NHẬP PHỤ TÙNG / SPARE PART IMPORT GUIDE",
                "",
                "TIẾNG VIỆT:",
                "1. Điền thông tin vào sheet \"Spare Part Import Template\" (từ dòng 2).",
                "2. Cột có dấu (*) là bắt buộc: Code và Name.",
                "3. Cột STT là số thứ tự — không cần nhập.",
                "4. Cột có dropdown hãy click mũi tên để chọn — KHÔNG gõ tay.",
                "5. Chọn Category, Group, Unit, Supplier và Location từ dropdown nếu có.",
                "",
                "ENGLISH:",
                "1. Fill spare part info in \"Spare Part Import Template\" sheet (from row 2).",
                "2. Columns marked (*) are required: Code and Name.",
                "3. The STT column is a row number — no need to enter.",
                "4. For dropdown columns, click the arrow to select — do NOT type manually.",
                "5. Select Category, Group, Unit, Supplier and Location from dropdowns when available.",
            };
            for (var i = 0; i < guideLines.Length; i++)
            {
                guide.Cells[i + 1, 1].Value = guideLines[i];
                if (i == 0) { guide.Cells[i + 1, 1].Style.Font.Bold = true; guide.Cells[i + 1, 1].Style.Font.Size = 14; }
                else if (guideLines[i] == "TIẾNG VIỆT:" || guideLines[i] == "ENGLISH:") { guide.Cells[i + 1, 1].Style.Font.Bold = true; guide.Cells[i + 1, 1].Style.Font.Size = 12; }
            }
            guide.Column(1).Width = 110;

            var lookupWs = package.Workbook.Worksheets.Add("_LookupData");
            lookupWs.Hidden = eWorkSheetHidden.Hidden;
            var lookupColumn = 1;

            // Helper: write localized items to the hidden sheet and expose them as a
            // workbook name (same approach as the Asset template).
            string? WriteLookupList(IEnumerable<EAMLookupItem> items, string listName)
            {
                var values = items.Select(Loc).Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (values.Count == 0) return null;
                for (var r = 0; r < values.Count; r++) lookupWs.Cells[r + 1, lookupColumn].Value = values[r];
                var lookupRange = lookupWs.Cells[1, lookupColumn, values.Count, lookupColumn];
                package.Workbook.Names.Add(listName, lookupRange);
                lookupColumn++;
                return listName;
            }

            // Column indices shifted +1 because of the leading STT column.
            var categoryRef = WriteLookupList(lookups.Category, "SparePartCategoryList");
            var groupRef = WriteLookupList(lookups.Group, "SparePartGroupList");
            var unitRef = WriteLookupList(lookups.Unit, "SparePartUnitList");
            var supplierRef = WriteLookupList(lookups.Supplier, "SparePartSupplierList");
            var locationRef = WriteLookupList(lookups.Location, "SparePartLocationList");

            void AddDropdown(int col, string? listRef)
            {
                if (listRef == null) return;
                var range = ws.Cells[2, col, 1000, col];
                var dv = range.DataValidation.AddListDataValidation();
                dv.Formula.ExcelFormula = listRef;
                dv.AllowBlank = true;
                dv.ShowErrorMessage = true;
                dv.ErrorTitle = "Invalid Value";
                dv.Error = "Please select from the dropdown list.";
            }

            AddDropdown(4, categoryRef);    // Category
            AddDropdown(6, groupRef);       // Group
            AddDropdown(9, unitRef);        // Unit
            AddDropdown(10, supplierRef);   // Supplier
            AddDropdown(13, locationRef);   // Location

            ws.View.FreezePanes(2, 1);
            return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EAM_SparePart_Import_Template.xlsx");
        }

        [HttpPost]
        [Route("UploadExcelSpareParts")]
        [RequestSizeLimit(100 * 1024 * 1024)]
        public async Task<IActionResult> UploadExcelSpareParts()
        {
            if (Request.Form.Files.Count == 0) return BadRequest(new { success = false, message = "No file uploaded." });
            var file = Request.Form.Files[0];
            if (file.Length == 0 || file.Length > 100 * 1024 * 1024 || !Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)) return BadRequest(new { success = false, message = "Only non-empty .xlsx files up to 100 MB are supported." });
            var lookups = LoadImportLookups();
            var imported = 0;
            var errors = new List<string>();

            // Resolve the acting user from the client payload so imported rows get the
            // same audit stamp as manual saves (Create/Update By, Code, ID, Date).
            var importUserName = Request.Form["userName"].ToString();
            Membership importUser = null;
            if (!string.IsNullOrWhiteSpace(importUserName))
            {
                importUser = _erpContext.Membership.AsNoTracking()
                    .FirstOrDefault(m => m.UserName == importUserName || m.Name == importUserName);
            }

            using var stream = new MemoryStream(); await file.CopyToAsync(stream); stream.Position = 0;
            using var package = new ExcelPackage(stream);

            // Find the data sheet by name (skip the hidden _LookupData sheet), mirroring
            // the Asset import. Fall back to the first visible non-underscore sheet.
            var ws = package.Workbook.Worksheets["Spare Part Import Template"];
            if (ws == null)
            {
                foreach (var s in package.Workbook.Worksheets)
                {
                    if (s.Hidden == eWorkSheetHidden.Visible && !s.Name.StartsWith("_")) { ws = s; break; }
                }
            }
            if (ws?.Dimension == null) return BadRequest(new { success = false, message = "Worksheet is empty." });
            string Cell(int row, int col) => ws.Cells[row, col].Text?.Trim() ?? "";

            // Columns (1-based) after the leading STT column:
            // 2 Code, 3 Name, 4 Category, 5 Stamp Code, 6 Group, 7 Technical Specs,
            // 8 Model, 9 Unit, 10 Supplier, 11 Min Stock, 12 Max Stock, 13 Location.
            var seenCodesInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pending = new List<(EAMSparePart model, bool isUpdate, int row)>();

            // ── Phase A: validate every row, collect errors, do NOT write anything ──
            for (var row = 2; row <= ws.Dimension.End.Row; row++)
            {
                try
                {
                    var code = Cell(row, 2); var name = Cell(row, 3);
                    if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(name)) continue;
                    if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Code and Name are required.");

                    // Reject duplicate codes within the same file (2nd row would silently
                    // overwrite the 1st).
                    if (!seenCodesInFile.Add(code)) throw new InvalidOperationException($"Duplicate code '{code}' already exists in this file.");

                    var category = ResolveLookup(lookups.Category, Cell(row, 4));
                    var group = ResolveLookup(lookups.Group, Cell(row, 6));
                    var unit = ResolveLookup(lookups.Unit, Cell(row, 9));
                    var supplier = ResolveLookup(lookups.Supplier, Cell(row, 10));
                    var location = ResolveLookup(lookups.Location, Cell(row, 13));
                    if (!string.IsNullOrWhiteSpace(Cell(row, 4)) && category == null) throw new InvalidOperationException($"Unknown Category '{Cell(row, 4)}'.");
                    if (!string.IsNullOrWhiteSpace(Cell(row, 6)) && group == null) throw new InvalidOperationException($"Unknown Group '{Cell(row, 6)}'.");
                    if (!string.IsNullOrWhiteSpace(Cell(row, 9)) && unit == null) throw new InvalidOperationException($"Unknown Unit '{Cell(row, 9)}'.");
                    if (!string.IsNullOrWhiteSpace(Cell(row, 10)) && supplier == null) throw new InvalidOperationException($"Unknown Supplier '{Cell(row, 10)}'.");
                    if (!string.IsNullOrWhiteSpace(Cell(row, 13)) && location == null) throw new InvalidOperationException($"Unknown Location '{Cell(row, 13)}'.");

                    // Replicate the service's field validations (we intentionally bypass
                    // SaveAsync so the whole file can be written in one transaction).
                    ValidateCode(code);
                    var stampCode = NormalizeStampCode(Cell(row, 5));

                    var existing = _erpContext.EAMSparePart.FirstOrDefault(x => x.Code == code && x.Active == true);
                    var model = existing ?? new EAMSparePart { Code = code, Active = true };
                    model.Name = name;
                    model.Category = category?.Code ?? Cell(row, 4);
                    model.StampCode = stampCode;
                    model.GroupID = group?.ID;
                    model.TechnicalSpecs = Cell(row, 7);
                    model.Model = Cell(row, 8);
                    model.Unit = unit?.Code ?? Cell(row, 9);
                    model.Supplier = supplier?.ID.ToString() ?? Cell(row, 10);
                    model.MinStock = ParseInt(Cell(row, 11), "Min Stock");
                    model.MaxStock = ParseInt(Cell(row, 12), "Max Stock");
                    if (model.MinStock > model.MaxStock) throw new InvalidOperationException("Min Stock cannot exceed Max Stock.");
                    model.LocationID = location?.ID;
                    model.LocationName = location?.Name;

                    if (existing == null)
                    {
                        model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
                        model.CreateDate = DateTime.Now;
                        if (importUser != null)
                        {
                            model.CreateUserID = importUser.ID;
                            model.CreateUserCode = importUser.UserName;
                            model.CreateUserName = string.IsNullOrEmpty(importUser.Name) ? importUser.UserName : importUser.Name;
                        }
                        else if (!string.IsNullOrWhiteSpace(importUserName))
                        {
                            model.CreateUserName = importUserName;
                        }
                        model.UpdateDate = model.CreateDate;
                        model.UpdateUserID = model.CreateUserID;
                        model.UpdateUserCode = model.CreateUserCode;
                        model.UpdateUserName = model.CreateUserName;
                        _erpContext.EAMSparePart.Add(model);
                    }
                    else
                    {
                        model.UpdateDate = DateTime.Now;
                        if (importUser != null)
                        {
                            model.UpdateUserID = importUser.ID;
                            model.UpdateUserCode = importUser.UserName;
                            model.UpdateUserName = string.IsNullOrEmpty(importUser.Name) ? importUser.UserName : importUser.Name;
                        }
                        else if (!string.IsNullOrWhiteSpace(importUserName))
                        {
                            model.UpdateUserName = importUserName;
                        }
                    }

                    pending.Add((model, existing != null, row));
                }
                catch (Exception ex) { errors.Add($"Row {row}: {ex.Message}"); }
            }

            // ── Phase B: write only when EVERY row is valid (all-or-nothing) ──
            if (errors.Count > 0)
            {
                _erpContext.ChangeTracker.Clear();
                return BadRequest(new
                {
                    success = false,
                    message = $"File có {errors.Count} lỗi. Vui lòng sửa và upload lại — chưa có dữ liệu nào được lưu.",
                    imported = 0,
                    skipped = 0,
                    errors = errors.Take(50).ToList()
                });
            }

            if (pending.Count == 0) return Ok(new { success = true, message = "Không có dòng dữ liệu nào để nhập.", imported = 0, skipped = 0, errors });

            using var dbTx = await _erpContext.Database.BeginTransactionAsync();
            try
            {
                await _erpContext.SaveChangesAsync();
                imported = pending.Count;
                await dbTx.CommitAsync();
            }
            catch
            {
                await dbTx.RollbackAsync();
                throw;
            }

            return Ok(new { success = true, message = $"Imported {imported} spare parts.", imported, skipped = 0, errors });
        }

        // Code must be letters/numbers/dash/underscore/dot (matches service validation).
        private static void ValidateCode(string code)
        {
            if (!string.IsNullOrEmpty(code) && !Regex.IsMatch(code, @"^[a-zA-Z0-9\-_\.]+$"))
                throw new InvalidOperationException("Code can only contain letters, numbers, dash, underscore and dot.");
        }

        // Strip HTML tags and enforce the same length/charset rules as the service.
        private static string NormalizeStampCode(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            var stamp = Regex.Replace(raw.Trim(), "<[^>]*>", string.Empty);
            if (stamp.Length > 100 || !Regex.IsMatch(stamp, @"^[a-zA-Z0-9\-_\./ ]+$"))
                throw new InvalidOperationException("Stamp Code contains invalid characters or is too long.");
            return stamp;
        }

        private (List<EAMLookupItem> Category, List<EAMLookupItem> Group, List<EAMLookupItem> Unit, List<EAMLookupItem> Supplier, List<EAMLookupItem> Location) LoadImportLookups()
        {
            var all = _erpContext.EAMLookupItem.Where(x => x.Active == true).ToList();
            return (all.Where(x => x.Category == "spare_part_category").ToList(), all.Where(x => string.Equals(x.Category, "SPARE_PART_GROUP", StringComparison.OrdinalIgnoreCase)).ToList(), all.Where(x => x.Category == "unit").ToList(), all.Where(x => x.Category == "supplier").ToList(), all.Where(x => x.Category == "location").ToList());
        }

        private static EAMLookupItem? ResolveLookup(IEnumerable<EAMLookupItem> items, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return items.FirstOrDefault(x => x.ID.ToString() == value || string.Equals(x.Code, value, StringComparison.OrdinalIgnoreCase) || string.Equals(x.Name, value, StringComparison.OrdinalIgnoreCase) || string.Equals(x.NameEn, value, StringComparison.OrdinalIgnoreCase) || string.Equals(x.NameKr, value, StringComparison.OrdinalIgnoreCase));
        }

        private static int ParseInt(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;
            if (int.TryParse(value, out var result) && result >= 0) return result;
            throw new InvalidOperationException($"{field} must be a non-negative integer.");
        }

        [HttpPost]
        [Route("GetNextCode")]
        public virtual IActionResult GetNextCode([FromBody] string prefix)
        {
            try
            {
                var code = _EAMSparePartService.GetNextCode(prefix ?? "SP-XXX-");
                return Ok(new { code });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { code = "SP-XXX-001", message = ex.Message });
            }
        }
    }
}
