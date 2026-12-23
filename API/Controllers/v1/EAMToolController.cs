using System.Text.RegularExpressions;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Data.Model;
using Service.Interface;
using Service.Model;
using Newtonsoft.Json;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMToolController : BaseController<EAMTool, IEAMToolService>
    {
        private readonly IEAMToolService _EAMToolService;
        private readonly Context.Context.Context _erpContext;

        public EAMToolController(
            IEAMToolService EAMToolService,
            Context.Context.Context erpContext,
            IWebHostEnvironment WebHostEnvironment) : base(EAMToolService, WebHostEnvironment)
        {
            _EAMToolService = EAMToolService;
            _erpContext = erpContext;
        }

        /// <summary>Lọc nâng cao: filter JSON nằm trong BaseParameter.SearchStringFilter.</summary>
        [HttpPost]
        [Route("GetFiltered")]
        public virtual async Task<BaseResult<EAMTool>> GetFiltered()
        {
            var result = new BaseResult<EAMTool>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<EAMTool>>(Request.Form["BaseParameter"])
                                    ?? new BaseParameter<EAMTool>();
                result = await _EAMToolService.GetFilteredToListAsync(BaseParameter);
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                // F5: tra 200 + danh sach rong (kem message) thay vi 500 de UI hien thi thay vi "bang rong" kho hieu.
                result.StatusCode = 200;
                result.Message = "GetFiltered warning: " + ex.Message;
            }
            return result;
        }

        /// <summary>Danh sách nhà cung cấp (đọc từ MES TSCODE) cho dropdown filter.</summary>
        [HttpPost]
        [Route("GetSupplierList")]
        public virtual async Task<IActionResult> GetSupplierList()
        {
            try
            {
                var list = await _EAMToolService.GetSupplierListAsync();
                return Ok(new { Success = true, Data = list });
            }
            catch (Exception ex)
            {
                return Ok(new { Success = false, Error = ex.Message, Data = new List<string>() });
            }
        }

        /// <summary>Đồng bộ tool từ MES legacy (TTOOLMASTER + ttoolmaster2) vào ERP.EAMTool.</summary>
        [HttpPost]
        [Route("SyncFromMes")]
        public virtual async Task<BaseResult<EAMTool>> SyncFromMes()
        {
            var result = new BaseResult<EAMTool>();
            try
            {
                result = await _EAMToolService.SyncFromMesAsync();
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>Đồng bộ một khuôn/SEQ sang MES; credentials và connection string chỉ nằm server-side.</summary>
        [HttpPost]
        [Route("SyncToMes")]
        public virtual async Task<BaseResult<EAMTool>> SyncToMes()
        {
            var result = new BaseResult<EAMTool>();
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<EAMTool>>(Request.Form["BaseParameter"]);
                result = await _EAMToolService.SyncToMesAsync(parameter?.BaseModel);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>Xóa vật lý Tool MES khi không còn SEQ hoặc dữ liệu tham chiếu.</summary>
        [HttpPost]
        [Route("DeletePhysicalFromMes")]
        public virtual async Task<BaseResult<EAMTool>> DeletePhysicalFromMes()
        {
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<EAMTool>>(Request.Form["BaseParameter"]);
                var sourceToolIdxText = Request.Form["sourceToolIdx"].ToString();
                var companyIdText = Request.Form["companyId"].ToString();
                int? sourceToolIdx = int.TryParse(sourceToolIdxText, out var parsedToolIdx) ? parsedToolIdx : null;
                long? companyId = long.TryParse(companyIdText, out var parsedCompanyId) && parsedCompanyId > 0 ? parsedCompanyId : null;
                return await _EAMToolService.DeletePhysicalFromMesAsync(parameter?.ID ?? parameter?.BaseModel?.ID ?? 0, sourceToolIdx, companyId);
            }
            catch (Exception ex)
            {
                return new BaseResult<EAMTool> { StatusCode = 500, Message = ex.Message };
            }
        }

        /// <summary>Lịch sử kiểm tra/bảo trì khuôn từ MES TTOOLCHECK theo Applicator.</summary>
        [HttpPost]
        [Route("GetMaintenanceHistory")]
        public virtual async Task<BaseResult<EAMToolCheckHistory>> GetMaintenanceHistory()
        {
            var result = new BaseResult<EAMToolCheckHistory>();
            try
            {
                var applicator = Request.Form["Applicator"].ToString();
                var seq = Request.Form["Seq"].ToString();
                int? sourceToolIdx = int.TryParse(Request.Form["sourceToolIdx"].ToString(), out var toolIdx) ? toolIdx : null;
                int? sourceToolMasterIdx = int.TryParse(Request.Form["sourceToolMasterIdx"].ToString(), out var toolMasterIdx) ? toolMasterIdx : null;
                result = await _EAMToolService.GetMaintenanceHistoryAsync(applicator, seq, sourceToolIdx, sourceToolMasterIdx);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>Chi tiết một phiếu kiểm tra TTOOLCHECK.</summary>
        [HttpPost]
        [Route("GetMaintenanceDetail")]
        public virtual async Task<BaseResult<EAMToolCheckDetail>> GetMaintenanceDetail()
        {
            var result = new BaseResult<EAMToolCheckDetail>();
            try
            {
                long.TryParse(Request.Form["checkId"], out var checkId);
                result = await _EAMToolService.GetMaintenanceDetailAsync(checkId);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        // ── Excel import ────────────────────────────────────────────────────────
        // Khuôn/Applicator trước đây không có đường vào nào ngoài sync MES. Hai
        // endpoint dưới bổ sung luồng import Excel cho màn Tools, dùng đúng pattern
        // 2 pha (validate hết rồi mới ghi) của EAMSparePartController.

        /// <summary>Template Excel để nhập khuôn/Applicator (kèm sheet Guide + dropdown).</summary>
        [HttpGet]
        [Route("DownloadTemplate")]
        public IActionResult DownloadTemplate([FromQuery] string lang = "vi")
        {
            lang = (lang ?? "vi").Trim().ToLowerInvariant();
            if (lang != "en" && lang != "ko") lang = "vi";

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Tool Import Template");

            var headers = new[]
            {
                "STT", "Code *", "Applicator *", "Name", "NameEn", "Seq", "Type",
                "Gauge", "Supplier", "Status", "WkCnt", "MaxCnt", "SppNo",
                "SerialNumber", "Unit", "Quantity", "Amount",
                "Invoice No", "Declaration No", "Purchase Date", "Price USD",
                "Location", "Note", "Company"
            };

            for (var i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cells[1, i + 1];
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(47, 84, 150));
                cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.WrapText = true;
                ws.Column(i + 1).Width = Math.Max(14, headers[i].Length + 3);
            }
            // Cột bắt buộc: Code và Applicator.
            foreach (var reqCol in new[] { 2, 3 })
                ws.Cells[1, reqCol].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(192, 0, 0));

            var guide = package.Workbook.Worksheets.Add("Guide");
            var guideLines = new[]
            {
                "HƯỚNG DẪN NHẬP KHUÔN / APPLICATOR — TOOL IMPORT GUIDE",
                "",
                "TIẾNG VIỆT:",
                "1. Điền thông tin vào sheet \"Tool Import Template\" (từ dòng 2).",
                "2. Cột có dấu (*) là bắt buộc: Code và Applicator.",
                "3. Cột STT là số thứ tự — không cần nhập.",
                "4. Chọn Status từ dropdown — KHÔNG gõ tay.",
                "5. Trùng Code (Applicator + Seq): dòng nhập tay/import cũ được",
                "   CẬP NHẬT (replace); dòng đồng bộ từ MES thì BỎ QUA — không ghi đè.",
                "6. WkCnt / MaxCnt để 0 — số liệu hao mòn lấy từ MES.",
                "7. Các cột định danh/nhập kho (từ file PKI ASSET): NameEn, SerialNumber,",
                "   Unit, Quantity, Amount, Invoice No, Declaration No, Purchase Date,",
                "   Price USD.",
                "8. Cột Company = mã ĐƠN VỊ SỞ HỮU khuôn (vd DJG, DJM) — chọn từ dropdown.",
                "",
                "ENGLISH:",
                "1. Fill tool info in \"Tool Import Template\" sheet (from row 2).",
                "2. Columns marked (*) are required: Code and Applicator.",
                "3. The STT column is a row number — no need to enter.",
                "4. Pick Status from the dropdown — do NOT type manually.",
                "5. Duplicate Code (Applicator + Seq): manual/import rows are",
                "   UPDATED (replaced); rows synced from MES are SKIPPED — never overwritten.",
                "6. Leave WkCnt / MaxCnt at 0 — wear counters come from MES.",
                "7. Identity / intake columns (from PKI ASSET file): NameEn, SerialNumber,",
                "   Unit, Quantity, Amount, Invoice No, Declaration No, Purchase Date,",
                "   Price USD.",
                "8. Company column = OWNING company code (e.g. DJG, DJM) — pick from dropdown.",
            };
            for (var i = 0; i < guideLines.Length; i++)
            {
                guide.Cells[i + 1, 1].Value = guideLines[i];
                if (i == 0) { guide.Cells[i + 1, 1].Style.Font.Bold = true; guide.Cells[i + 1, 1].Style.Font.Size = 14; }
                else if (guideLines[i] == "TIẾNG VIỆT:" || guideLines[i] == "ENGLISH:")
                { guide.Cells[i + 1, 1].Style.Font.Bold = true; guide.Cells[i + 1, 1].Style.Font.Size = 12; }
            }
            guide.Column(1).Width = 110;

            var lookupWs = package.Workbook.Worksheets.Add("_LookupData");
            lookupWs.Hidden = eWorkSheetHidden.Hidden;
            var lookupColumn = 1;

            string WriteLookupList(IEnumerable<string> items, string listName)
            {
                var values = items.Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (values.Count == 0) return null;
                for (var r = 0; r < values.Count; r++) lookupWs.Cells[r + 1, lookupColumn].Value = values[r];
                var lookupRange = lookupWs.Cells[1, lookupColumn, values.Count, lookupColumn];
                package.Workbook.Names.Add(listName, lookupRange);
                lookupColumn++;
                return listName;
            }

            var statusRef = WriteLookupList(new[] { "Working", "Available" }, "ToolStatusList");
            // Danh sách đơn vị (Company) cho dropdown cột "Company".
            var companyRef = WriteLookupList(
                _erpContext.Company.Where(x => x.Active == true && x.Code != null && x.Code != "")
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Code).Select(x => x.Code).ToList(),
                "ToolCompanyList");

            void AddDropdown(int col, string listRef)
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

            AddDropdown(10, statusRef);    // Status
            AddDropdown(24, companyRef);   // Company (đơn vị sở hữu — không bắt buộc)

            ws.View.FreezePanes(2, 1);
            return File(package.GetAsByteArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "EAM_Tool_Import_Template.xlsx");
        }

        /// <summary>
        /// Nhập khuôn/Applicator từ Excel. Toàn bộ file phải hợp lệ mới ghi (all-or-nothing).
        /// Mã đã tồn tại thì bỏ qua, KHÔNG cập nhật — để không ghi đè dữ liệu từ MES.
        /// </summary>
        [HttpPost]
        [Route("UploadExcelTools")]
        [RequestSizeLimit(100 * 1024 * 1024)]
        public async Task<IActionResult> UploadExcelTools()
        {
            if (Request.Form.Files.Count == 0)
                return BadRequest(new { success = false, message = "No file uploaded." });

            var file = Request.Form.Files[0];
            if (file.Length == 0 || file.Length > 100 * 1024 * 1024 ||
                !Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { success = false, message = "Only non-empty .xlsx files up to 100 MB are supported." });

            var imported = 0;
            var updated = 0;
            var errors = new List<string>();

            // Gắn audit giống lúc lưu tay: Create/Update By, Code, ID, Date.
            var importUserName = Request.Form["userName"].ToString();
            Membership importUser = null;
            if (!string.IsNullOrWhiteSpace(importUserName))
            {
                importUser = _erpContext.Membership.AsNoTracking()
                    .FirstOrDefault(m => m.UserName == importUserName || m.Name == importUserName);
            }

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;
            using var package = new ExcelPackage(stream);

            var ws = package.Workbook.Worksheets["Tool Import Template"];
            if (ws == null)
            {
                foreach (var s in package.Workbook.Worksheets)
                {
                    if (s.Hidden == eWorkSheetHidden.Visible && !s.Name.StartsWith("_")) { ws = s; break; }
                }
            }
            if (ws?.Dimension == null)
                return BadRequest(new { success = false, message = "Worksheet is empty." });

            string Cell(int row, int col) => ws.Cells[row, col].Text?.Trim() ?? "";

            // Cột (1-based) BẢN MỚI (khớp DownloadTemplate): 2 Code, 3 Applicator,
            // 4 Name, 5 NameEn, 6 Seq, 7 Type, 8 Gauge, 9 Supplier,
            // 10 Status, 11 WkCnt, 12 MaxCnt, 13 SppNo, 14 SerialNumber, 15 Unit,
            // 16 Quantity, 17 Amount, 18 Invoice No, 19 Declaration No,
            // 20 Purchase Date, 21 Price USD, 22 Location, 23 Note, 24 Company.
            // Cột 24 = Company (mã ĐƠN VỊ SỞ HỮU khuôn, vd DJG/DJM) — CHỈ đọc khi
            // header cột 24 đúng là "Company"; file cũ không có cột này thì bỏ qua.
            var col22Header = ws.Cells[1, 22].Text?.Trim() ?? "";
            var hasCompanyCol = string.Equals(
                ws.Cells[1, 24].Text?.Trim(), "Company", StringComparison.OrdinalIgnoreCase);
            // File dùng TEMPLATE CŨ (còn cột "Department"/"Signer"/"Source File" ở các
            // cột 22/23/25) sẽ map SAI sang template mới → từ chối rõ ràng thay vì âm
            // thầm nhập sai.
            if (string.Equals(col22Header, "Department", StringComparison.OrdinalIgnoreCase)
                || string.Equals(ws.Cells[1, 25].Text?.Trim(), "Source File", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new
                {
                    success = false,
                    message = "Template không đúng phiên bản (còn cột 'Department'/'Signer'/'Source File'). " +
                              "Vui lòng tải lại template mới rồi nhập lại."
                });
            var companyByCode = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            var codeById = new Dictionary<long, string>();
            if (hasCompanyCol)
            {
                var companies = _erpContext.Company.Where(x => x.Active == true)
                    .Select(x => new { x.ID, x.Code, x.Name }).ToList();
                foreach (var cmp in companies)
                {
                    if (!string.IsNullOrEmpty(cmp.Code)) { companyByCode[cmp.Code] = cmp.ID; codeById[cmp.ID] = cmp.Code; }
                    if (!string.IsNullOrEmpty(cmp.Name)) companyByCode[cmp.Name] = cmp.ID;
                }
            }
            long defaultCompanyId = GlobalHelper.CompanyID ?? 0;
            // Mã đơn vị mặc định (để ghi CompanyName khi file thiếu cột Company).
            if (!codeById.ContainsKey(defaultCompanyId))
            {
                var defCode = _erpContext.Company.Where(x => x.ID == defaultCompanyId)
                    .Select(x => x.Code).FirstOrDefault();
                if (!string.IsNullOrEmpty(defCode)) codeById[defaultCompanyId] = defCode;
            }

            var seenCodesInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pending = new List<(EAMTool model, int row)>();
            var toUpdate = new List<(EAMTool entity, EAMTool src, int row)>();
            var skipped = 0;
            var skippedCodes = new List<string>();
            var skippedMesCodes = new List<string>();

            // ── Pha A: validate từng dòng, KHÔNG ghi gì ──
            for (var row = 2; row <= ws.Dimension.End.Row; row++)
            {
                try
                {
                    var code = Cell(row, 2);
                    var applicator = Cell(row, 3);
                    if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(applicator)) continue;

                    if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(applicator))
                        throw new InvalidOperationException("Code and Applicator are required.");

                    ValidateCode(code);

                    if (!seenCodesInFile.Add(code))
                        throw new InvalidOperationException($"Duplicate code '{code}' already exists in this file.");

                    // Tra bản ghi đã tồn tại theo Code (track để có thể cập nhật).
                    var existing = _erpContext.EAMTool
                        .FirstOrDefault(x => x.Active == true && x.Code == code);

                    // Dòng đồng bộ từ MES (có SourceToolIdx/SourceToolMasterIdx) —
                    // tuyệt đối KHÔNG ghi đè, chỉ bỏ qua để bảo toàn dữ liệu MES.
                    var isFromMes = existing != null &&
                        (existing.SourceToolIdx != null || existing.SourceToolMasterIdx != null);
                    if (isFromMes)
                    {
                        skipped++;
                        if (skippedCodes.Count < 50) skippedCodes.Add(code);
                        if (skippedMesCodes.Count < 50) skippedMesCodes.Add(code);
                        continue;
                    }

                    // Whitelist Status giống EAMToolService.SaveAsync.
                    string status = null;
                    var statusVal = Cell(row, 10);
                    if (!string.IsNullOrWhiteSpace(statusVal))
                    {
                        if (!statusVal.Equals("Working", StringComparison.OrdinalIgnoreCase) &&
                            !statusVal.Equals("Available", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("Status must be 'Working', 'Available' or empty.");
                        status = statusVal.Equals("Working", StringComparison.OrdinalIgnoreCase) ? "Working" : "Available";
                    }

                    // Giới hạn độ dài đúng theo service để không lưu dữ liệu vượt cột.
                    var name = Cell(row, 4);
                    var nameEn = Cell(row, 5);
                    var seq = Cell(row, 6);
                    var type = Cell(row, 7);
                    var gauge = Cell(row, 8);
                    var supplier = Cell(row, 9);
                    var sppNo = Cell(row, 13);
                    var serial = Cell(row, 14);
                    var unit = Cell(row, 15);
                    var invoice = Cell(row, 18);
                    var declNo = Cell(row, 19);
                    var note = Cell(row, 23);
                    if (name.Length > 200) throw new InvalidOperationException("Name is too long (max 200).");
                    if (nameEn.Length > 200) throw new InvalidOperationException("NameEn is too long (max 200).");
                    if (applicator.Length > 100) throw new InvalidOperationException("Applicator is too long (max 100).");
                    if (seq.Length > 50) throw new InvalidOperationException("Seq is too long (max 50).");
                    if (type.Length > 50) throw new InvalidOperationException("Type is too long (max 50).");
                    if (gauge.Length > 50) throw new InvalidOperationException("Gauge is too long (max 50).");
                    if (supplier.Length > 200) throw new InvalidOperationException("Supplier is too long (max 200).");
                    if (sppNo.Length > 100) throw new InvalidOperationException("SppNo is too long (max 100).");
                    if (serial.Length > 100) throw new InvalidOperationException("SerialNumber is too long (max 100).");
                    if (unit.Length > 50) throw new InvalidOperationException("Unit is too long (max 50).");
                    if (invoice.Length > 100) throw new InvalidOperationException("InvoiceNumber is too long (max 100).");
                    if (declNo.Length > 100) throw new InvalidOperationException("DeclarationNumber is too long (max 100).");
                    if (note.Length > 2000) throw new InvalidOperationException("Note is too long (max 2000).");

                    var wkCnt = ParseLong(Cell(row, 11), "WkCnt");
                    var maxCnt = ParseLong(Cell(row, 12), "MaxCnt");
                    var quantity = ParseDecimal(Cell(row, 16), "Quantity");
                    var amount = ParseDecimal(Cell(row, 17), "Amount");
                    var priceUsd = ParseDecimal(Cell(row, 21), "Price USD");
                    var purchaseDate = ParseDate(Cell(row, 20), "Purchase Date");

                    // Cột 26 = Company (mã ĐƠN VỊ SỞ HỮU khuôn, vd DJG/DJM). Trống ->
                    // đơn vị mặc định (đang đăng nhập); có giá trị không khớp -> báo lỗi.
                    // EAMTool.CompanyName ghi lại chính mã đơn vị này (dùng tách báo cáo).
                    long rowCompanyId = defaultCompanyId;
                    string rowCompanyName = null;
                    if (hasCompanyCol)
                    {
                        var companyVal = Cell(row, 24);
                        if (!string.IsNullOrWhiteSpace(companyVal))
                        {
                            if (companyByCode.TryGetValue(companyVal, out var cidRow))
                                rowCompanyId = cidRow;
                            else
                                throw new InvalidOperationException($"Unknown Company '{companyVal}'.");
                            rowCompanyName = companyVal;
                        }
                    }
                    // Fallback: file không có/không điền cột Company → lấy mã đơn vị mặc định.
                    if (string.IsNullOrEmpty(rowCompanyName) && rowCompanyId > 0)
                        codeById.TryGetValue(rowCompanyId, out rowCompanyName);

                    var model = new EAMTool
                    {
                        Code = code,
                        Applicator = applicator,
                        Name = string.IsNullOrWhiteSpace(name) ? applicator : name,
                        NameEn = nameEn,
                        SerialNumber = serial,
                        Unit = unit,
                        Quantity = quantity,
                        Amount = amount,
                        InvoiceNumber = invoice,
                        DeclarationNumber = declNo,
                        PurchaseDate = purchaseDate,
                        PriceUSD = priceUsd,
                        Seq = seq,
                        Type = type,
                        Gauge = gauge,
                        Supplier = supplier,
                        Status = status,
                        WkCnt = wkCnt,
                        MaxCnt = maxCnt,
                        TotWkCnt = 0,
                        SppNo = sppNo,
                        Note = note,
                        // Nguồn gốc: bản ghi nhập từ Excel (không có cột Source File nữa).
                        Description = "Imported from Excel",
                        // Null = bản ghi nhập tay/import, phân biệt với dữ liệu MES.
                        SourceToolIdx = null,
                        SourceToolMasterIdx = null,
                        Active = true,
                        // Đơn vị sở hữu: mã từ cột "Company" (nếu file có), ngược lại mặc định.
                        CompanyID = rowCompanyId,
                        // Đơn vị sở hữu — cùng mã với cột "Company" (dùng tách báo cáo).
                        CompanyName = rowCompanyName,
                        CreateDate = DateTime.Now,
                        UpdateDate = DateTime.Now,
                    };
                    if (importUser != null)
                    {
                        model.CreateUserID = importUser.ID;
                        model.CreateUserCode = importUser.UserName;
                        model.CreateUserName = string.IsNullOrEmpty(importUser.Name) ? importUser.UserName : importUser.Name;
                        model.UpdateUserID = model.CreateUserID;
                        model.UpdateUserCode = model.CreateUserCode;
                        model.UpdateUserName = model.CreateUserName;
                    }
                    else if (!string.IsNullOrWhiteSpace(importUserName))
                    {
                        model.CreateUserName = importUserName;
                        model.UpdateUserName = importUserName;
                    }

                    if (existing != null)
                    {
                        // Code đã tồn tại và KHÔNG phải dòng MES → REPLACE (update)
                        // các field nhập từ file. KHÔNG đụng field đồng bộ MES
                        // (WkCnt/MaxCnt/TotWkCnt/Status) và giữ audit Create gốc.
                        var upd = new EAMTool
                        {
                            Code = code,
                            Applicator = applicator,
                            Name = string.IsNullOrWhiteSpace(name) ? applicator : name,
                            NameEn = nameEn,
                            SerialNumber = serial,
                            Unit = unit,
                            Quantity = quantity,
                            Amount = amount,
                            InvoiceNumber = invoice,
                            DeclarationNumber = declNo,
                            PurchaseDate = purchaseDate,
                            PriceUSD = priceUsd,
                            Seq = seq,
                            Type = type,
                            Gauge = gauge,
                            Supplier = supplier,
                            SppNo = sppNo,
                            Note = note,
                            Description = "Imported from Excel",
                            // Đơn vị sở hữu: mã từ cột "Company" (nếu file có).
                            CompanyName = hasCompanyCol ? rowCompanyName : null,
                            CompanyID = hasCompanyCol ? rowCompanyId : (long?)null,
                            UpdateDate = DateTime.Now,
                        };
                        if (importUser != null)
                        {
                            upd.UpdateUserID = importUser.ID;
                            upd.UpdateUserCode = importUser.UserName;
                            upd.UpdateUserName = string.IsNullOrEmpty(importUser.Name) ? importUser.UserName : importUser.Name;
                        }
                        else if (!string.IsNullOrWhiteSpace(importUserName))
                        {
                            upd.UpdateUserName = importUserName;
                        }
                        toUpdate.Add((existing, upd, row));
                    }
                    else
                    {
                        pending.Add((model, row));
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Row {row}: {ex.Message}");
                }
            }

            // ── Pha B: chỉ ghi khi MỌI dòng hợp lệ ──
            if (errors.Count > 0)
            {
                _erpContext.ChangeTracker.Clear();
                return BadRequest(new
                {
                    success = false,
                    message = $"File có {errors.Count} lỗi. Vui lòng sửa và upload lại — chưa có dữ liệu nào được lưu.",
                    imported = 0,
                    updated = 0,
                    skipped = 0,
                    errors = errors.Take(50).ToList()
                });
            }

            if (pending.Count == 0 && toUpdate.Count == 0)
                return Ok(new
                {
                    success = true,
                    message = skipped > 0
                        ? $"Không có dòng nào để nhập. Đã bỏ qua {skipped} mã đồng bộ từ MES."
                        : "Không có dòng dữ liệu nào để nhập.",
                    imported = 0,
                    updated = 0,
                    skipped,
                    skippedCodes,
                    skippedMesCodes,
                    errors
                });

            // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho
            // phép tự mở transaction thủ công — phải bọc trong CreateExecutionStrategy()
            // để cả khối là một đơn vị retry được, nếu không sẽ ném
            // "does not support user-initiated transactions".
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                using var dbTx = await _erpContext.Database.BeginTransactionAsync();
                try
                {
                    foreach (var (model, _) in pending) _erpContext.EAMTool.Add(model);

                    // REPLACE: chỉ ghi các field nhập từ file, KHÔNG đụng
                    // WkCnt/MaxCnt/TotWkCnt/Status (dữ liệu đồng bộ từ MES).
                    foreach (var (entity, src, _) in toUpdate)
                    {
                        entity.Code = src.Code;
                        entity.Applicator = src.Applicator;
                        entity.Name = src.Name;
                        entity.NameEn = src.NameEn;
                        entity.SerialNumber = src.SerialNumber;
                        entity.Unit = src.Unit;
                        entity.Quantity = src.Quantity;
                        entity.Amount = src.Amount;
                        entity.InvoiceNumber = src.InvoiceNumber;
                        entity.DeclarationNumber = src.DeclarationNumber;
                        entity.PurchaseDate = src.PurchaseDate;
                        entity.PriceUSD = src.PriceUSD;
                        entity.Seq = src.Seq;
                        entity.Type = src.Type;
                        entity.Gauge = src.Gauge;
                        entity.Supplier = src.Supplier;
                        entity.SppNo = src.SppNo;
                        entity.Note = src.Note;
                        entity.Description = src.Description;
                        entity.CompanyName = src.CompanyName;
                        // Chỉ cập nhật CompanyID khi file CÓ cột Company (tránh xoá đơn vị cũ
                        // của file 20 cột legacy).
                        if (src.CompanyID.HasValue) entity.CompanyID = src.CompanyID;
                        entity.UpdateDate = src.UpdateDate;
                        entity.UpdateUserID = src.UpdateUserID;
                        entity.UpdateUserCode = src.UpdateUserCode;
                        entity.UpdateUserName = src.UpdateUserName;
                    }

                    await _erpContext.SaveChangesAsync();
                    imported = pending.Count;
                    updated = toUpdate.Count;
                    await dbTx.CommitAsync();
                }
                catch
                {
                    await dbTx.RollbackAsync();
                    throw;
                }
            });

            var msg = $"Đã nhập {imported} khuôn/Applicator mới.";
            if (updated > 0) msg += $" Cập nhật (replace) {updated} khuôn đã tồn tại.";
            if (skipped > 0) msg += $" Bỏ qua {skipped} mã đồng bộ từ MES (không ghi đè).";
            return Ok(new { success = true, message = msg, imported, updated, skipped, skippedCodes, skippedMesCodes, errors });
        }

        // Charset giống ValidateCode / kiểm tra trùng Code của EAMToolService.SaveAsync.
        private static void ValidateCode(string code)
        {
            if (!string.IsNullOrEmpty(code) && !Regex.IsMatch(code, @"^[a-zA-Z0-9\-_\. ]+$"))
                throw new InvalidOperationException("Code can only contain letters, numbers, space, dash, underscore and dot.");
        }

        private static long ParseLong(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;
            if (long.TryParse(value, out var result) && result >= 0) return result;
            throw new InvalidOperationException($"{field} must be a non-negative integer.");
        }

        /// <summary>Đọc số thập phân không âm (Quantity/Amount/PriceUSD). Trống → null.</summary>
        private static decimal? ParseDecimal(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            // Chấp nhận cả dấu phân cách nghìn/phân cách thập phân phổ biến.
            var cleaned = value.Replace(",", "").Replace("$", "").Trim();
            if (decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var result) && result >= 0)
                return result;
            throw new InvalidOperationException($"{field} must be a non-negative number.");
        }

        /// <summary>Đọc ngày (Purchase Date). Trống → null.</summary>
        private static DateTime? ParseDate(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            if (DateTime.TryParse(value, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var result))
                return result;
            // Thử định dạng ngày/tháng/năm (vi-VN) khi parse invariant thất bại.
            if (DateTime.TryParse(value, System.Globalization.CultureInfo.GetCultureInfo("vi-VN"),
                    System.Globalization.DateTimeStyles.None, out result))
                return result;
            throw new InvalidOperationException($"{field} must be a valid date.");
        }
    }
}
