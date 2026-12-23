using OfficeOpenXml;

namespace Service.Implement
{
    public class BOMCuttingListConvertCuttingService : BaseService<BOMCuttingListConvertCutting, IBOMCuttingListConvertCuttingRepository>
    , IBOMCuttingListConvertCuttingService
    {
        private readonly IBOMCuttingListConvertCuttingRepository _BOMCuttingListConvertCuttingRepository;
        private readonly IBOMCuttingListConvertL1Repository _BOMCuttingListConvertL1Repository;
        private readonly IBOMCuttingListConvertCuttingL1DetailRepository _BOMCuttingListConvertCuttingL1DetailRepository;
        private readonly IBOMCuttingListConvertDirectionRepository _BOMCuttingListConvertDirectionRepository;
        private readonly IBOMCuttingListConvertWireLengthChangeRepository _BOMCuttingListConvertWireLengthChangeRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertCuttingService(
            IBOMCuttingListConvertCuttingRepository BOMCuttingListConvertCuttingRepository,
            IBOMCuttingListConvertL1Repository BOMCuttingListConvertL1Repository,
            IBOMCuttingListConvertCuttingL1DetailRepository BOMCuttingListConvertCuttingL1DetailRepository,
            IBOMCuttingListConvertDirectionRepository BOMCuttingListConvertDirectionRepository,
            IBOMCuttingListConvertWireLengthChangeRepository BOMCuttingListConvertWireLengthChangeRepository,
            IWebHostEnvironment webHostEnvironment) : base(BOMCuttingListConvertCuttingRepository)
        {
            _BOMCuttingListConvertCuttingRepository = BOMCuttingListConvertCuttingRepository;
            _BOMCuttingListConvertL1Repository = BOMCuttingListConvertL1Repository;
            _BOMCuttingListConvertCuttingL1DetailRepository = BOMCuttingListConvertCuttingL1DetailRepository;
            _BOMCuttingListConvertDirectionRepository = BOMCuttingListConvertDirectionRepository;
            _BOMCuttingListConvertWireLengthChangeRepository = BOMCuttingListConvertWireLengthChangeRepository;
            _WebHostEnvironment = webHostEnvironment;
        }

        // Trả về từng dòng tham chiếu để giữ riêng các suffix có metadata khác nhau.
        public virtual async Task<List<BOMCuttingListCompareSuffixOption>> GetDistinctSuffixByParentIDToListAsync(long carModelID)
        {
            if (carModelID <= 0)
            {
                return new List<BOMCuttingListCompareSuffixOption>();
            }

            var CuttingList = await _BOMCuttingListConvertCuttingRepository
                .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.ID)
                .ToListAsync();

            return CuttingList
                .Select(o =>
                {
                    string LeadNo = o.LeadNo ?? string.Empty;
                    int DotIndex = LeadNo.IndexOf('.');
                    string Suffix = DotIndex >= 0 ? LeadNo.Substring(DotIndex) : string.Empty;
                    return new { Cutting = o, Suffix };
                })
                .Where(o => !string.IsNullOrWhiteSpace(o.Suffix))
                .GroupBy(o => new
                {
                    Suffix = o.Suffix.ToUpperInvariant(),
                    Project = (o.Cutting.Project ?? string.Empty).Trim().ToUpperInvariant(),
                    Item = (o.Cutting.Item ?? string.Empty).Trim().ToUpperInvariant(),
                    Group = (o.Cutting.Group ?? string.Empty).Trim().ToUpperInvariant()
                })
                .Select(o =>
                {
                    var Reference = o.First();
                    return new BOMCuttingListCompareSuffixOption
                    {
                        ID = Reference.Cutting.ID,
                        Suffix = Reference.Suffix,
                        Project = Reference.Cutting.Project,
                        Item = Reference.Cutting.Item,
                        Group = Reference.Cutting.Group,
                        DisplayLabel = $"{Reference.Suffix} ({Reference.Cutting.Project ?? string.Empty}, {Reference.Cutting.Item ?? string.Empty}, {Reference.Cutting.Group ?? string.Empty})"
                    };
                })
                .ToList();
        }

        // Bóc tách lại toàn bộ dữ liệu từ file Data Source cho một Car Model.
        public virtual async Task<int> SyncFromExcelStreamAsync(Stream stream, long fileID, long carModelID, string carModelName, long? membershipID)
        {
            // Xóa toàn bộ dữ liệu Cutting cũ của Car Model trước khi nạp lại từ file mới.
            var existingList = await _BOMCuttingListConvertCuttingRepository.GetByCondition(o => o.ParentID == carModelID).ToListAsync();
            if (existingList.Count > 0)
            {
                await _BOMCuttingListConvertCuttingRepository.RemoveRangeAsync(existingList);
            }

            var listToInsert = new List<BOMCuttingListConvertCutting>();
            // Danh sách tạm lưu row index trong Excel và đối tượng Cutting mới để map CuttingID sau khi Insert
            var pendingExcelRows = new List<(int RowIndex, BOMCuttingListConvertCutting RowData)>();
            var signatureToCuttingIdMap = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null || worksheet.Dimension == null)
                {
                    return 0;
                }

                // =========================================================================
                // Giai đoạn 1: Quét Dòng 1 từ Cột 44 (AR) trở đi - Validate trùng lặp mã thành phẩm L1
                // =========================================================================
                int totalColumns = worksheet.Dimension.End.Column;
                var l1CodeSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var l1CodeList = new List<string>();

                for (int col = 44; col <= totalColumns; col++)
                {
                    string? partNo = ReadCellString(worksheet, 1, col);
                    if (string.IsNullOrWhiteSpace(partNo))
                    {
                        continue;
                    }

                    partNo = partNo.Trim();

                    // Kiểm tra trùng lặp
                    if (l1CodeSet.Contains(partNo))
                    {
                        string colName = ExcelCellAddress.GetColumnLetter(col);
                        throw new Exception($"File không hợp lệ: Phát hiện mã thành phẩm (L1) bị trùng lặp trên dòng tiêu đề: '{partNo}' (tại cột {colName}). Vui lòng kiểm tra lại file!");
                    }

                    l1CodeSet.Add(partNo);
                    l1CodeList.Add(partNo);
                }

                // Đồng bộ danh mục L1 theo Code để giữ nguyên ID đã được các file khác tham chiếu.
                var existingL1List = await _BOMCuttingListConvertL1Repository
                    .GetByCondition(o => o.ParentID == carModelID)
                    .ToListAsync();
                var existingL1ByCode = existingL1List
                    .Where(o => !string.IsNullOrWhiteSpace(o.Code))
                    .GroupBy(o => o.Code!.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
                var newL1CodeSet = new HashSet<string>(l1CodeList, StringComparer.OrdinalIgnoreCase);

                // Map thứ tự xuất hiện thực tế của mã L1 trên file Excel với bước nhảy +10 (10, 20, 30...)
                var l1SortOrderMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < l1CodeList.Count; i++)
                {
                    l1SortOrderMap[l1CodeList[i]] = (i + 1) * 10;
                }

                DateTime synchronizationDate = DateTime.Now;
                var l1ListToUpdate = new List<BOMCuttingListConvertL1>();
                var l1ListToInsert = new List<BOMCuttingListConvertL1>();

                foreach (var existingL1 in existingL1List)
                {
                    string existingCode = existingL1.Code?.Trim() ?? string.Empty;
                    bool shouldBeActive = !string.IsNullOrEmpty(existingCode) && newL1CodeSet.Contains(existingCode);

                    existingL1.Active = shouldBeActive;
                    existingL1.ParentName = carModelName;
                    existingL1.UpdateDate = synchronizationDate;
                    existingL1.UpdateUserID = (int?)membershipID;

                    // Chỉ cập nhật SortOrder cho các mã ĐANG ACTIVE trong file mới theo đúng thứ tự cột thực tế
                    // Với các mã không có trong file mới (Active = false): giữ nguyên SortOrder cũ
                    if (shouldBeActive && l1SortOrderMap.TryGetValue(existingCode, out int sortOrder))
                    {
                        existingL1.SortOrder = sortOrder;
                    }

                    l1ListToUpdate.Add(existingL1);
                }

                foreach (var code in l1CodeList)
                {
                    string normalizedCode = code.Trim();
                    if (existingL1ByCode.ContainsKey(normalizedCode))
                    {
                        continue;
                    }

                    int newSortOrder = l1SortOrderMap.TryGetValue(normalizedCode, out int orderVal) ? orderVal : 10;

                    l1ListToInsert.Add(new BOMCuttingListConvertL1
                    {
                        ParentID = carModelID,
                        ParentName = carModelName,
                        Code = normalizedCode,
                        Active = true,
                        SortOrder = newSortOrder,
                        CreateDate = synchronizationDate,
                        UpdateDate = synchronizationDate,
                        CreateUserID = (int?)membershipID,
                        UpdateUserID = (int?)membershipID
                    });
                }

                if (l1ListToUpdate.Count > 0)
                {
                    await _BOMCuttingListConvertL1Repository.UpdateRangeAsync(l1ListToUpdate);
                }

                if (l1ListToInsert.Count > 0)
                {
                    await _BOMCuttingListConvertL1Repository.AddRangeAsync(l1ListToInsert);
                }

                // =========================================================================
                // Giai đoạn 2: Bóc tách 43 cột kỹ thuật chuẩn từ dòng 2 vào BOMCuttingListConvertCutting
                // =========================================================================
                int totalRows = worksheet.Dimension.End.Row;
                string? currentStep1 = null;

                for (int row = 2; row <= totalRows; row++)
                {
                    // 1. Đọc các cột định danh chính từ Excel để kiểm tra dòng trống TRƯỚC khi forward-fill
                    string? project = ReadCellString(worksheet, row, 1);
                    string? itemCode = ReadCellString(worksheet, row, 2);
                    string? originalStep1 = ReadCellString(worksheet, row, 4);
                    string? leadNo = ReadCellString(worksheet, row, 10);

                    // Nếu bản thân dòng trong Excel hoàn toàn không có dữ liệu (dòng trống ở cuối file) -> Bỏ qua ngay
                    if (string.IsNullOrEmpty(project) && string.IsNullOrEmpty(itemCode) && string.IsNullOrEmpty(leadNo) && string.IsNullOrEmpty(originalStep1))
                    {
                        continue;
                    }

                    // 2. Chỉ khi dòng có dữ liệu mới xử lý Forward-Fill cho Step1 (kế thừa mã bó cha cho các sợi con)
                    string? step1 = originalStep1;
                    if (!string.IsNullOrWhiteSpace(step1))
                    {
                        currentStep1 = step1.Trim();
                        step1 = currentStep1;
                    }
                    else
                    {
                        step1 = currentStep1;
                    }

                    var newRow = new BOMCuttingListConvertCutting
                    {
                        ParentID = carModelID,
                        ParentName = carModelName,
                        BOMCuttingListConvertFileID = fileID,
                        Active = true,
                        CreateDate = DateTime.Now,
                        UpdateDate = DateTime.Now,
                        CreateUserID = membershipID,
                        UpdateUserID = membershipID,

                        // 43 cột kỹ thuật chuẩn (từ A -> AQ) - Đã được làm sạch khoảng trắng và ép về null nếu rỗng
                        Project = project,
                        Item = itemCode,
                        Group = ReadCellString(worksheet, row, 3),
                        Step1 = step1,
                        Step2 = ReadCellString(worksheet, row, 5),
                        Step3 = ReadCellString(worksheet, row, 6),
                        Step4 = ReadCellString(worksheet, row, 7),
                        Quantity = ReadCellDecimal(worksheet, row, 8),
                        BundleSize = ReadCellInt(worksheet, row, 9),
                        LeadNo = leadNo,
                        CombinationLeadNo = ReadCellString(worksheet, row, 11),
                        T1Dir = ReadCellString(worksheet, row, 12),
                        T1No = ReadCellString(worksheet, row, 13),
                        T1Auto = ReadCellString(worksheet, row, 14),
                        T2Dir = ReadCellString(worksheet, row, 15),
                        T2No = ReadCellString(worksheet, row, 16),
                        T2Auto = ReadCellString(worksheet, row, 17),
                        WLink = ReadCellString(worksheet, row, 18),
                        Term1 = ReadCellString(worksheet, row, 19),
                        REF1 = ReadCellString(worksheet, row, 20),
                        CCH1 = ReadCellDecimal(worksheet, row, 21),
                        CCW1 = ReadCellDecimal(worksheet, row, 22),
                        ICH1 = ReadCellDecimal(worksheet, row, 23),
                        ICW1 = ReadCellDecimal(worksheet, row, 24),
                        SS1 = ReadCellString(worksheet, row, 25),
                        Tube1 = ReadCellString(worksheet, row, 26),
                        Strip1 = ReadCellDecimal(worksheet, row, 27),
                        WPartNo = ReadCellString(worksheet, row, 28),
                        WRNo = ReadCellString(worksheet, row, 29),
                        Wire = ReadCellString(worksheet, row, 30),
                        Diameter = ReadCellDecimal(worksheet, row, 31),
                        Color = ReadCellString(worksheet, row, 32),
                        Length = ReadCellDecimal(worksheet, row, 33),
                        Term2 = ReadCellString(worksheet, row, 34),
                        REF2 = ReadCellString(worksheet, row, 35),
                        CCH2 = ReadCellDecimal(worksheet, row, 36),
                        CCW2 = ReadCellDecimal(worksheet, row, 37),
                        ICH2 = ReadCellDecimal(worksheet, row, 38),
                        ICW2 = ReadCellDecimal(worksheet, row, 39),
                        SS2 = ReadCellString(worksheet, row, 40),
                        Tube2 = ReadCellString(worksheet, row, 41),
                        Tape = ReadCellString(worksheet, row, 42),
                        Strip2 = ReadCellDecimal(worksheet, row, 43)
                    };

                    // Gán thứ tự mới theo đúng thứ tự các dòng hợp lệ trong file Excel.
                    newRow.SortOrder = listToInsert.Count * 10 + 10;
                    listToInsert.Add(newRow);
                    pendingExcelRows.Add((row, newRow));
                }

                // =========================================================================
                // Giai đoạn 3: Lưu các dòng Cutting mới & Bóc tách ma trận L1 Detail
                // =========================================================================
                if (listToInsert.Count > 0)
                {
                    await _BOMCuttingListConvertCuttingRepository.AddRangeAsync(listToInsert);
                    // Sau khi AddRangeAsync, các đối tượng trong listToInsert đã có ID tự sinh từ DB
                    foreach (var (rIndex, insertedRow) in pendingExcelRows)
                    {
                        string sig = BuildRowSignature(insertedRow);
                        if (insertedRow.ID > 0)
                        {
                            signatureToCuttingIdMap[sig] = insertedRow.ID;
                        }
                    }
                }

                // 1. Lấy toàn bộ từ điển L1 theo CarModelID: Code -> BOMCuttingListConvertL1
                var allL1List = await _BOMCuttingListConvertL1Repository
                    .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                    .ToListAsync();
                var l1CodeToEntityMap = allL1List
                    .Where(o => !string.IsNullOrEmpty(o.Code))
                    .ToDictionary(o => o.Code!.Trim(), o => o, StringComparer.OrdinalIgnoreCase);

                // 2. Map cột index trong Excel (từ 44 trở đi) -> BOMCuttingListConvertL1
                var colToL1Map = new Dictionary<int, BOMCuttingListConvertL1>();
                for (int col = 44; col <= totalColumns; col++)
                {
                    string? partNo = ReadCellString(worksheet, 1, col);
                    if (!string.IsNullOrWhiteSpace(partNo))
                    {
                        string cleanCode = partNo.Trim();
                        if (l1CodeToEntityMap.TryGetValue(cleanCode, out var l1Entity))
                        {
                            colToL1Map[col] = l1Entity;
                        }
                    }
                }

                // 3. Quét lại từng dòng Excel để tạo danh sách BOMCuttingListConvertCuttingL1Detail
                var listDetailToInsert = new List<BOMCuttingListConvertCuttingL1Detail>();
                currentStep1 = null;

                for (int row = 2; row <= totalRows; row++)
                {
                    string? project = ReadCellString(worksheet, row, 1);
                    string? itemCode = ReadCellString(worksheet, row, 2);
                    string? originalStep1 = ReadCellString(worksheet, row, 4);
                    string? leadNo = ReadCellString(worksheet, row, 10);

                    if (string.IsNullOrEmpty(project) && string.IsNullOrEmpty(itemCode) && string.IsNullOrEmpty(leadNo) && string.IsNullOrEmpty(originalStep1))
                    {
                        continue;
                    }

                    string? step1 = originalStep1;
                    if (!string.IsNullOrWhiteSpace(step1))
                    {
                        currentStep1 = step1.Trim();
                        step1 = currentStep1;
                    }
                    else
                    {
                        step1 = currentStep1;
                    }

                    // Tái tạo signature của dòng Excel hiện tại để lấy CuttingID
                    var currentRowObj = new BOMCuttingListConvertCutting
                    {
                        Project = project,
                        Item = itemCode,
                        Group = ReadCellString(worksheet, row, 3),
                        Step1 = step1,
                        Step2 = ReadCellString(worksheet, row, 5),
                        Step3 = ReadCellString(worksheet, row, 6),
                        Step4 = ReadCellString(worksheet, row, 7),
                        Quantity = ReadCellDecimal(worksheet, row, 8),
                        BundleSize = ReadCellInt(worksheet, row, 9),
                        LeadNo = leadNo,
                        CombinationLeadNo = ReadCellString(worksheet, row, 11),
                        T1Dir = ReadCellString(worksheet, row, 12),
                        T1No = ReadCellString(worksheet, row, 13),
                        T1Auto = ReadCellString(worksheet, row, 14),
                        T2Dir = ReadCellString(worksheet, row, 15),
                        T2No = ReadCellString(worksheet, row, 16),
                        T2Auto = ReadCellString(worksheet, row, 17),
                        WLink = ReadCellString(worksheet, row, 18),
                        Term1 = ReadCellString(worksheet, row, 19),
                        REF1 = ReadCellString(worksheet, row, 20),
                        CCH1 = ReadCellDecimal(worksheet, row, 21),
                        CCW1 = ReadCellDecimal(worksheet, row, 22),
                        ICH1 = ReadCellDecimal(worksheet, row, 23),
                        ICW1 = ReadCellDecimal(worksheet, row, 24),
                        SS1 = ReadCellString(worksheet, row, 25),
                        Tube1 = ReadCellString(worksheet, row, 26),
                        Strip1 = ReadCellDecimal(worksheet, row, 27),
                        WPartNo = ReadCellString(worksheet, row, 28),
                        WRNo = ReadCellString(worksheet, row, 29),
                        Wire = ReadCellString(worksheet, row, 30),
                        Diameter = ReadCellDecimal(worksheet, row, 31),
                        Color = ReadCellString(worksheet, row, 32),
                        Length = ReadCellDecimal(worksheet, row, 33),
                        Term2 = ReadCellString(worksheet, row, 34),
                        REF2 = ReadCellString(worksheet, row, 35),
                        CCH2 = ReadCellDecimal(worksheet, row, 36),
                        CCW2 = ReadCellDecimal(worksheet, row, 37),
                        ICH2 = ReadCellDecimal(worksheet, row, 38),
                        ICW2 = ReadCellDecimal(worksheet, row, 39),
                        SS2 = ReadCellString(worksheet, row, 40),
                        Tube2 = ReadCellString(worksheet, row, 41),
                        Tape = ReadCellString(worksheet, row, 42),
                        Strip2 = ReadCellDecimal(worksheet, row, 43)
                    };

                    string currentSig = BuildRowSignature(currentRowObj);
                    if (!signatureToCuttingIdMap.TryGetValue(currentSig, out long matchedCuttingId) || matchedCuttingId <= 0)
                    {
                        continue;
                    }

                    // Duyệt qua các cột L1 từ 44 trở đi: nếu có bất kỳ ký tự nào -> tạo bản ghi Detail
                    foreach (var kvp in colToL1Map)
                    {
                        int cIndex = kvp.Key;
                        var l1Entity = kvp.Value;
                        string? cellVal = ReadCellString(worksheet, row, cIndex);
                        if (!string.IsNullOrWhiteSpace(cellVal))
                        {
                            listDetailToInsert.Add(new BOMCuttingListConvertCuttingL1Detail
                            {
                                ParentID = carModelID,
                                ParentName = carModelName,
                                BOMCuttingListConvertCuttingID = matchedCuttingId,
                                BOMCuttingListConvertL1ID = l1Entity.ID,
                                L1Code = l1Entity.Code,
                                Active = true,
                                CreateDate = DateTime.Now,
                                UpdateDate = DateTime.Now,
                                CreateUserID = (int?)membershipID,
                                UpdateUserID = (int?)membershipID
                            });
                        }
                    }
                }

                // 4. Xóa sạch ma trận Detail cũ của CarModelID và Insert ma trận mới
                var existingDetails = await _BOMCuttingListConvertCuttingL1DetailRepository
                    .GetByCondition(o => o.ParentID == carModelID)
                    .ToListAsync();
                if (existingDetails.Count > 0)
                {
                    await _BOMCuttingListConvertCuttingL1DetailRepository.RemoveRangeAsync(existingDetails);
                }

                if (listDetailToInsert.Count > 0)
                {
                    await _BOMCuttingListConvertCuttingL1DetailRepository.AddRangeAsync(listDetailToInsert);
                }
            }

            return listToInsert.Count;
        }

        // Tạo chữ ký định danh chuẩn hóa từ 43 cột cho cả dữ liệu DB và Excel
        private static string BuildRowSignature(BOMCuttingListConvertCutting item)
        {
            return string.Join("|", new string[]
            {
                NormalizeString(item.Project),
                NormalizeString(item.Item),
                NormalizeString(item.Group),
                NormalizeString(item.Step1),
                NormalizeString(item.Step2),
                NormalizeString(item.Step3),
                NormalizeString(item.Step4),
                NormalizeDecimal(item.Quantity),
                NormalizeInt(item.BundleSize),
                NormalizeString(item.LeadNo),
                NormalizeString(item.CombinationLeadNo),
                NormalizeString(item.T1Dir),
                NormalizeString(item.T1No),
                NormalizeString(item.T1Auto),
                NormalizeString(item.T2Dir),
                NormalizeString(item.T2No),
                NormalizeString(item.T2Auto),
                NormalizeString(item.WLink),
                NormalizeString(item.Term1),
                NormalizeString(item.REF1),
                NormalizeDecimal(item.CCH1),
                NormalizeDecimal(item.CCW1),
                NormalizeDecimal(item.ICH1),
                NormalizeDecimal(item.ICW1),
                NormalizeString(item.SS1),
                NormalizeString(item.Tube1),
                NormalizeDecimal(item.Strip1),
                NormalizeString(item.WPartNo),
                NormalizeString(item.WRNo),
                NormalizeString(item.Wire),
                NormalizeDecimal(item.Diameter),
                NormalizeString(item.Color),
                NormalizeDecimal(item.Length),
                NormalizeString(item.Term2),
                NormalizeString(item.REF2),
                NormalizeDecimal(item.CCH2),
                NormalizeDecimal(item.CCW2),
                NormalizeDecimal(item.ICH2),
                NormalizeDecimal(item.ICW2),
                NormalizeString(item.SS2),
                NormalizeString(item.Tube2),
                NormalizeString(item.Tape),
                NormalizeDecimal(item.Strip2)
            });
        }

        // Chuẩn hóa chuỗi: null hoặc toàn khoảng trắng đều trở về chuỗi rỗng ""
        private static string NormalizeString(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }
            return value.Trim();
        }

        // Chuẩn hóa số thập phân: làm tròn 2 chữ số thập phân khớp chuẩn Excel, loại bỏ số 0 thừa ở đuôi (ví dụ: 1.2500 -> "1.25", 2.0 -> "2")
        private static string NormalizeDecimal(decimal? value)
        {
            if (!value.HasValue)
            {
                return string.Empty;
            }
            decimal rounded = Math.Round(value.Value, 2, MidpointRounding.AwayFromZero);
            return rounded.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        }

        // Chuẩn hóa số nguyên
        private static string NormalizeInt(int? value)
        {
            if (!value.HasValue)
            {
                return string.Empty;
            }
            return value.Value.ToString();
        }

        // Đọc chuỗi từ Excel: nếu rỗng hoặc toàn khoảng trắng thì trả về null
        private static string? ReadCellString(ExcelWorksheet worksheet, int row, int col)
        {
            var val = worksheet.Cells[row, col].Value;
            if (val == null) return null;
            string str = val.ToString()?.Trim() ?? string.Empty;
            return str.Length == 0 ? null : str;
        }

        // Đọc số thập phân từ Excel: parse chuẩn InvariantCulture và làm tròn 2 chữ số thập phân tương thích với Excel
        private static decimal? ReadCellDecimal(ExcelWorksheet worksheet, int row, int col)
        {
            var val = worksheet.Cells[row, col].Value;
            if (val == null) return null;

            string str = val.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(str)) return null;

            if (decimal.TryParse(str, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal d))
            {
                return Math.Round(d, 2, MidpointRounding.AwayFromZero);
            }
            if (decimal.TryParse(str, out decimal dLocal))
            {
                return Math.Round(dLocal, 2, MidpointRounding.AwayFromZero);
            }
            return null;
        }

        // Đọc số nguyên từ Excel: nếu rỗng trả về null
        private static int? ReadCellInt(ExcelWorksheet worksheet, int row, int col)
        {
            var val = worksheet.Cells[row, col].Value;
            if (val == null) return null;

            string str = val.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(str)) return null;

            if (int.TryParse(str, out int i))
            {
                return i;
            }
            if (decimal.TryParse(str, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal d))
            {
                return (int)Math.Round(d);
            }
            return null;
        }

        // Helper ghi ô số thập phân: nếu null hoặc = 0 thì để rỗng ô, ngược lại định dạng theo format (ví dụ "0.0" hoặc "0.00")
        private static void SetCellDecimal(ExcelWorksheet worksheet, int row, int col, decimal? value, string numberFormat)
        {
            if (value.HasValue && value.Value != 0)
            {
                var cell = worksheet.Cells[row, col];
                cell.Value = value.Value;
                cell.Style.Numberformat.Format = numberFormat;
            }
        }

        // Helper ghi ô số nguyên (nhận decimal? hoặc int?): nếu null hoặc = 0 thì để rỗng ô, ngược lại ghi số nguyên
        private static void SetCellInt(ExcelWorksheet worksheet, int row, int col, decimal? value)
        {
            if (value.HasValue && value.Value != 0)
            {
                worksheet.Cells[row, col].Value = (long)Math.Round(value.Value);
            }
        }

        private static void SetCellInt(ExcelWorksheet worksheet, int row, int col, int? value)
        {
            if (value.HasValue && value.Value != 0)
            {
                worksheet.Cells[row, col].Value = value.Value;
            }
        }

        // Helper ghi ô số dạng chuỗi (ví dụ T1Auto, T2Auto): nếu null, rỗng hoặc = "0" thì để rỗng ô
        private static void SetCellIntString(ExcelWorksheet worksheet, int row, int col, string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;

            string trimmed = value.Trim();
            if (decimal.TryParse(trimmed, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal d))
            {
                if (d != 0)
                {
                    worksheet.Cells[row, col].Value = (long)Math.Round(d);
                }
            }
            else
            {
                worksheet.Cells[row, col].Value = trimmed;
            }
        }

        // =========================================================================
        // Xuất file Data Source Excel trực tiếp vào MemoryStream theo CarModelID
        // Tên file chuẩn format: BOMLead_{CarModelName}_{yyyyMMddHHmmss}.xlsx
        // =========================================================================
        public virtual async Task<(byte[] FileBytes, string FileName)> ExportDataSourceToExcelStreamAsync(long carModelID)
        {
            if (carModelID <= 0)
            {
                throw new Exception("Vui lòng chọn Car Model hợp lệ để xuất file!");
            }

            // 1. Lấy danh sách các cột L1 theo CarModelID (sắp xếp theo SortOrder, ID)
            var l1List = await _BOMCuttingListConvertL1Repository
                .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.ID)
                .ToListAsync();

            // 2. Lấy toàn bộ các dòng dây Cutting theo CarModelID (sắp xếp theo SortOrder, ID)
            var cuttingList = await _BOMCuttingListConvertCuttingRepository
                .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.ID)
                .ToListAsync();

            // 3. Lấy toàn bộ ma trận quan hệ L1 Detail theo CarModelID để tra cứu nhanh: (CuttingID, L1ID) -> Có liên kết
            var detailList = await _BOMCuttingListConvertCuttingL1DetailRepository
                .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                .ToListAsync();

            var detailLookup = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var detail in detailList)
            {
                if (detail.BOMCuttingListConvertCuttingID > 0 && detail.BOMCuttingListConvertL1ID > 0)
                {
                    detailLookup.Add($"{detail.BOMCuttingListConvertCuttingID}_{detail.BOMCuttingListConvertL1ID}");
                }
            }

            // 4. Xác định tên Car Model để đặt tên file
            string rawCarModelName = cuttingList.FirstOrDefault()?.ParentName 
                ?? l1List.FirstOrDefault()?.ParentName 
                ?? $"Model_{carModelID}";
            
            // Làm sạch ký tự không hợp lệ trong tên file
            string safeCarModelName = string.Join("_", rawCarModelName.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
            string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string fileName = $"BOMLead_{safeCarModelName}_{timeStamp}.xlsx";

            // 5. Dựng Excel qua EPPlus trong MemoryStream
            using (var memoryStream = new MemoryStream())
            {
                using (var package = new ExcelPackage(memoryStream))
                {
                    // Tên sheet đặt theo tên Car Model (cắt tối đa 31 ký tự theo chuẩn Excel)
                    string sheetName = safeCarModelName;
                    if (sheetName.Length > 31)
                    {
                        sheetName = sheetName.Substring(0, 31);
                    }
                    var worksheet = package.Workbook.Worksheets.Add(sheetName);

                    // 5.1 Ghi Header (Dòng 1)
                    // 43 cột kỹ thuật chuẩn
                    string[] baseHeaders = new string[]
                    {
                        "Project", "Item", "Group", "1st_Step", "2nd_Step", "3rd_Step", "4th_Step",
                        "Quantity", "BundleSize", "LeadNo", "CombinationLeadNo",
                        "T1Dir", "T1No", "T1Auto", "T2Dir", "T2No", "T2Auto",
                        "WLink", "Term1", "REF1", "CCH1", "CCW1", "ICH1", "ICW1",
                        "SS1", "Tube1", "Strip1", "WPartNo", "WRNo", "Wire", "Diameter",
                        "Color", "Length", "Term2", "REF2", "CCH2", "CCW2", "ICH2", "ICW2",
                        "SS2", "Tube2", "Tape", "Strip2"
                    };

                    for (int i = 0; i < baseHeaders.Length; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = baseHeaders[i];
                    }

                    // Các cột mã L1 từ cột 44 trở đi
                    for (int j = 0; j < l1List.Count; j++)
                    {
                        worksheet.Cells[1, 44 + j].Value = l1List[j].Code ?? string.Empty;
                    }

                    // Style nhẹ cho Header (In đậm, nền xám nhạt, căn giữa ngang & dọc)
                    int totalColumns = 43 + l1List.Count;
                    using (var range = worksheet.Cells[1, 1, 1, Math.Max(totalColumns, 1)])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(242, 242, 242));
                        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    }

                    // 5.2 Ghi dữ liệu từng dòng (Từ dòng 2 trở đi)
                    for (int r = 0; r < cuttingList.Count; r++)
                    {
                        var rowItem = cuttingList[r];
                        int rowIndex = r + 2;

                        worksheet.Cells[rowIndex, 1].Value = rowItem.Project;
                        worksheet.Cells[rowIndex, 2].Value = rowItem.Item;
                        worksheet.Cells[rowIndex, 3].Value = rowItem.Group;
                        worksheet.Cells[rowIndex, 4].Value = rowItem.Step1;
                        worksheet.Cells[rowIndex, 5].Value = rowItem.Step2;
                        worksheet.Cells[rowIndex, 6].Value = rowItem.Step3;
                        worksheet.Cells[rowIndex, 7].Value = rowItem.Step4;
                        SetCellInt(worksheet, rowIndex, 8, rowItem.Quantity);
                        SetCellInt(worksheet, rowIndex, 9, rowItem.BundleSize);
                        worksheet.Cells[rowIndex, 10].Value = rowItem.LeadNo;
                        worksheet.Cells[rowIndex, 11].Value = rowItem.CombinationLeadNo;
                        worksheet.Cells[rowIndex, 12].Value = rowItem.T1Dir;
                        worksheet.Cells[rowIndex, 13].Value = rowItem.T1No;
                        SetCellIntString(worksheet, rowIndex, 14, rowItem.T1Auto);
                        worksheet.Cells[rowIndex, 15].Value = rowItem.T2Dir;
                        worksheet.Cells[rowIndex, 16].Value = rowItem.T2No;
                        SetCellIntString(worksheet, rowIndex, 17, rowItem.T2Auto);
                        worksheet.Cells[rowIndex, 18].Value = rowItem.WLink;
                        worksheet.Cells[rowIndex, 19].Value = rowItem.Term1;
                        worksheet.Cells[rowIndex, 20].Value = rowItem.REF1;
                        SetCellDecimal(worksheet, rowIndex, 21, rowItem.CCH1, "0.00");
                        SetCellDecimal(worksheet, rowIndex, 22, rowItem.CCW1, "0.00");
                        SetCellDecimal(worksheet, rowIndex, 23, rowItem.ICH1, "0.00");
                        SetCellDecimal(worksheet, rowIndex, 24, rowItem.ICW1, "0.00");
                        worksheet.Cells[rowIndex, 25].Value = rowItem.SS1;
                        worksheet.Cells[rowIndex, 26].Value = rowItem.Tube1;
                        SetCellDecimal(worksheet, rowIndex, 27, rowItem.Strip1, "0.0");
                        worksheet.Cells[rowIndex, 28].Value = rowItem.WPartNo;
                        worksheet.Cells[rowIndex, 29].Value = rowItem.WRNo;
                        worksheet.Cells[rowIndex, 30].Value = rowItem.Wire;
                        SetCellDecimal(worksheet, rowIndex, 31, rowItem.Diameter, "0.00");
                        worksheet.Cells[rowIndex, 32].Value = rowItem.Color;
                        SetCellInt(worksheet, rowIndex, 33, rowItem.Length);
                        worksheet.Cells[rowIndex, 34].Value = rowItem.Term2;
                        worksheet.Cells[rowIndex, 35].Value = rowItem.REF2;
                        SetCellDecimal(worksheet, rowIndex, 36, rowItem.CCH2, "0.00");
                        SetCellDecimal(worksheet, rowIndex, 37, rowItem.CCW2, "0.00");
                        SetCellDecimal(worksheet, rowIndex, 38, rowItem.ICH2, "0.00");
                        SetCellDecimal(worksheet, rowIndex, 39, rowItem.ICW2, "0.00");
                        worksheet.Cells[rowIndex, 40].Value = rowItem.SS2;
                        worksheet.Cells[rowIndex, 41].Value = rowItem.Tube2;
                        worksheet.Cells[rowIndex, 42].Value = rowItem.Tape;
                        SetCellDecimal(worksheet, rowIndex, 43, rowItem.Strip2, "0.0");

                        // Điền các cột L1 từ cột 44 trở đi: đánh số 1 nếu có mapping
                        for (int c = 0; c < l1List.Count; c++)
                        {
                            var l1Item = l1List[c];
                            string key = $"{rowItem.ID}_{l1Item.ID}";
                            if (detailLookup.Contains(key))
                            {
                                worksheet.Cells[rowIndex, 44 + c].Value = 1;
                            }
                        }

                        // Trả lại hình thái ban đầu của SP/ST khi xuất file: nếu có cả 1st_Step và 2nd_Step thì ô 1st_Step để trống
                        if (!string.IsNullOrWhiteSpace(rowItem.Step1) && !string.IsNullOrWhiteSpace(rowItem.Step2))
                        {
                            worksheet.Cells[rowIndex, 4].Value = null;
                        }

                        // Dòng header của bộ SP/ST (Step1 có prefix SP/ST, Step2 rỗng) không có Bundle Size trong file gốc
                        if (IsBundleHeaderRow(rowItem))
                        {
                            worksheet.Cells[rowIndex, 9].Value = null;
                        }
                    }

                    // 5.3 Tự động căn chỉnh độ rộng cột theo nội dung (Phương án 1)
                    if (worksheet.Dimension != null)
                    {
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns(10, 35);
                    }

                    package.Save();
                }

                return (memoryStream.ToArray(), fileName);
            }
        }

        public virtual async Task<(byte[] FileBytes, string FileName)> ExportConvertTabResultToExcelStreamAsync(
            long carModelID,
            string l1Code,
            List<Dictionary<string, object?>>? resultData)
        {
            if (carModelID <= 0)
            {
                throw new Exception("Vui lòng chọn Car Model hợp lệ để xuất file!");
            }

            if (resultData == null || resultData.Count == 0)
            {
                return await ExportDataSourceToExcelStreamAsync(carModelID);
            }

            string[] BaseHeaders = new string[]
            {
                "Project", "Item", "Group", "1st_Step", "2nd_Step", "3rd_Step", "4th_Step",
                "Quantity", "BundleSize", "LeadNo", "CombinationLeadNo",
                "T1Dir", "T1No", "T1Auto", "T2Dir", "T2No", "T2Auto",
                "WLink", "Term1", "REF1", "CCH1", "CCW1", "ICH1", "ICW1",
                "SS1", "Tube1", "Strip1", "WPartNo", "WRNo", "Wire", "Diameter",
                "Color", "Length", "Term2", "REF2", "CCH2", "CCW2", "ICH2", "ICW2",
                "SS2", "Tube2", "Tape", "Strip2"
            };

            string L1Header = string.IsNullOrWhiteSpace(l1Code) ? "L1" : l1Code.Trim();
            string TimeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string FileName = $"BOMLead_Convert_{carModelID}_{TimeStamp}.xlsx";

            using (var MemoryStream = new MemoryStream())
            {
                using (var Package = new ExcelPackage(MemoryStream))
                {
                    var WorkSheet = Package.Workbook.Worksheets.Add("Convert");

                    for (int HeaderIndex = 0; HeaderIndex < BaseHeaders.Length; HeaderIndex++)
                    {
                        WorkSheet.Cells[1, HeaderIndex + 1].Value = BaseHeaders[HeaderIndex];
                    }
                    WorkSheet.Cells[1, BaseHeaders.Length + 1].Value = L1Header;

                    int TotalColumns = BaseHeaders.Length + 1;
                    using (var HeaderRange = WorkSheet.Cells[1, 1, 1, TotalColumns])
                    {
                        HeaderRange.Style.Font.Bold = true;
                        HeaderRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        HeaderRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(242, 242, 242));
                        HeaderRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        HeaderRange.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    }

                    for (int DataIndex = 0; DataIndex < resultData.Count; DataIndex++)
                    {
                        int ExcelRowIndex = DataIndex + 2;
                        var DataRow = resultData[DataIndex];

                        for (int ColumnIndex = 0; ColumnIndex < BaseHeaders.Length; ColumnIndex++)
                        {
                            if (DataRow.TryGetValue(BaseHeaders[ColumnIndex], out object? CellValue))
                            {
                                WorkSheet.Cells[ExcelRowIndex, ColumnIndex + 1].Value = CellValue;
                            }
                        }

                        if (DataRow.TryGetValue("L1", out object? L1Value))
                        {
                            WorkSheet.Cells[ExcelRowIndex, TotalColumns].Value = L1Value;
                        }
                    }

                    if (WorkSheet.Dimension != null)
                    {
                        WorkSheet.Cells[WorkSheet.Dimension.Address].AutoFitColumns(10, 35);
                    }

                    Package.Save();
                }

                return (MemoryStream.ToArray(), FileName);
            }
        }

        public virtual async Task<(byte[] FileBytes, string FileName)> ExportCompareResultToExcelStreamAsync(long carModelID, string newFilePartNo, List<long> cuttingIDs, List<Dictionary<string, object?>>? newCreatedWires = null)
        {
            if (carModelID <= 0)
            {
                throw new Exception("Vui lòng chọn Car Model hợp lệ để xuất kết quả!");
            }

            if (string.IsNullOrWhiteSpace(newFilePartNo))
            {
                return await ExportDataSourceToExcelStreamAsync(carModelID);
            }

            var existingL1List = await _BOMCuttingListConvertL1Repository
                .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                .ToListAsync();

            var normalizedNewPartNo = newFilePartNo.Trim();
            var l1AlreadyExists = existingL1List.Any(o =>
                string.Equals(o.Code?.Trim(), normalizedNewPartNo, StringComparison.OrdinalIgnoreCase));

            var (currentFileBytes, currentFileName) = await ExportDataSourceToExcelStreamAsync(carModelID);
            if (l1AlreadyExists)
            {
                return (currentFileBytes, currentFileName);
            }

            var cuttingIDSet = new HashSet<long>(cuttingIDs ?? new List<long>());
            var cuttingList = await _BOMCuttingListConvertCuttingRepository
                .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.ID)
                .ToListAsync();

            using var inputStream = new MemoryStream(currentFileBytes);
            using var package = new ExcelPackage(inputStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();
            if (worksheet == null)
            {
                throw new Exception("Không tìm thấy worksheet để bổ sung mã L1 mới!");
            }

            var newColumnIndex = (worksheet.Dimension?.End.Column ?? 43) + 1;
            worksheet.Cells[1, newColumnIndex].Value = normalizedNewPartNo;

            using (var headerCell = worksheet.Cells[1, newColumnIndex])
            {
                headerCell.Style.Font.Bold = true;
                headerCell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(198, 239, 206));
                headerCell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                headerCell.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            }

            for (int rowIndex = 0; rowIndex < cuttingList.Count; rowIndex++)
            {
                if (cuttingIDSet.Contains(cuttingList[rowIndex].ID))
                {
                    worksheet.Cells[rowIndex + 2, newColumnIndex].Value = 1;
                }
            }

            // Nối các dòng dây thực sự mới vào cuối bảng; dòng đã có ID được giữ lại ở vị trí cũ.
            if (newCreatedWires != null && newCreatedWires.Count > 0)
            {
                int nextRowIndex = (worksheet.Dimension?.End.Row ?? 1) + 1;
                foreach (var newWire in newCreatedWires)
                {
                    WriteNewCreatedWireRow(worksheet, nextRowIndex, newWire, newColumnIndex);
                    nextRowIndex++;
                }
            }

            if (worksheet.Dimension != null)
            {
                // Tô màu nền xanh lá nhạt (#C6EFCE) cho toàn bộ cột L1 mới từ dòng tiêu đề đến dòng dữ liệu cuối cùng (kể cả ô trống)
                using var newL1ColumnRange = worksheet.Cells[1, newColumnIndex, worksheet.Dimension.End.Row, newColumnIndex];
                newL1ColumnRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                newL1ColumnRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(198, 239, 206));

                worksheet.Column(newColumnIndex).AutoFit();
            }

            using var outputStream = new MemoryStream();
            package.SaveAs(outputStream);

            return (outputStream.ToArray(), currentFileName);
        }

        private static void WriteNewCreatedWireRow(ExcelWorksheet worksheet, int rowIndex, Dictionary<string, object?> newWire, int newL1ColumnIndex)
        {
            string[] columnKeys =
            {
                "Project", "Item", "Group", "1st_Step", "2nd_Step", "3rd_Step", "4th_Step",
                "Quantity", "BundleSize", "LeadNo", "CombinationLeadNo", "T1Dir", "T1No", "T1Auto",
                "T2Dir", "T2No", "T2Auto", "WLink", "Term1", "REF1", "CCH1", "CCW1", "ICH1", "ICW1",
                "SS1", "Tube1", "Strip1", "WPartNo", "WRNo", "Wire", "Diameter", "Color", "Length",
                "Term2", "REF2", "CCH2", "CCW2", "ICH2", "ICW2", "SS2", "Tube2", "Tape", "Strip2"
            };

            for (int columnIndex = 0; columnIndex < columnKeys.Length; columnIndex++)
            {
                if (newWire.TryGetValue(columnKeys[columnIndex], out var value) && value != null)
                {
                    worksheet.Cells[rowIndex, columnIndex + 1].Value = value;
                }
            }

            // Trả lại hình thái ban đầu của SP/ST khi xuất file: nếu có cả 1st_Step và 2nd_Step thì ô 1st_Step để trống
            var step1Val = worksheet.Cells[rowIndex, 4].Value?.ToString()?.Trim();
            var step2Val = worksheet.Cells[rowIndex, 5].Value?.ToString()?.Trim();
            if (!string.IsNullOrEmpty(step1Val) && !string.IsNullOrEmpty(step2Val))
            {
                worksheet.Cells[rowIndex, 4].Value = null;
            }

            worksheet.Cells[rowIndex, newL1ColumnIndex].Value = 1;

            // Tô màu nền xanh lá nhạt (#C6EFCE) cho toàn bộ các ô từ cột Project đến cột L1 mới của dòng dây mới tạo
            using var newWireRowRange = worksheet.Cells[rowIndex, 1, rowIndex, newL1ColumnIndex];
            newWireRowRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            newWireRowRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(198, 239, 206));
        }

        // Xây dựng dữ liệu cho Bảng Kết Quả (ResultData): 43 cột kỹ thuật chuẩn + 2 cột L1 động
        public virtual async Task<List<Dictionary<string, object?>>> BuildResultDataAsync(long? carModelID, long? l1ID, string? newFilePartNo, string? selectedL1Code, List<Dictionary<string, object>>? referenceFileData = null, HashSet<long>? solutionCuttingIdSet = null, List<Dictionary<string, object>>? newFileErrorRows = null)
        {
            var resultRows = new List<Dictionary<string, object?>>();

            if (!carModelID.HasValue || carModelID.Value <= 0 || !l1ID.HasValue || l1ID.Value <= 0)
            {
                return resultRows;
            }

            // A. Lấy danh sách CuttingID thuộc Mã L1 đã chọn từ bảng Detail
            var selectedL1CuttingIds = await _BOMCuttingListConvertCuttingL1DetailRepository
                .GetByCondition(o => o.ParentID == carModelID.Value && o.BOMCuttingListConvertL1ID == l1ID.Value)
                .Select(o => o.BOMCuttingListConvertCuttingID)
                .ToListAsync();

            var selectedL1CuttingIdSet = new HashSet<long>(selectedL1CuttingIds);

            // Hợp nhất danh sách ID cần hiển thị: gồm các dây thuộc L1 tham khảo CỘNG THÊM các dây giải pháp (kể cả dây mới chưa thuộc L1 cũ)
            var allDisplayCuttingIdSet = new HashSet<long>(selectedL1CuttingIds);
            if (solutionCuttingIdSet != null && solutionCuttingIdSet.Count > 0)
            {
                allDisplayCuttingIdSet.UnionWith(solutionCuttingIdSet);
            }

            if (allDisplayCuttingIdSet.Count == 0)
            {
                return resultRows;
            }

            // B. Truy vấn toàn bộ các dòng Cutting cần hiển thị theo đúng SortOrder
            var cuttingList = await _BOMCuttingListConvertCuttingRepository
                .GetByCondition(o => o.ParentID == carModelID.Value && allDisplayCuttingIdSet.Contains(o.ID))
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.ID)
                .ToListAsync();

            if (cuttingList.Count == 0)
            {
                return resultRows;
            }

            // C. Trích xuất danh sách các mã cir_no của File Cũ tham khảo bị False hoặc NA
            var invalidCirNoSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (referenceFileData != null && referenceFileData.Count > 0)
            {
                foreach (var refRow in referenceFileData)
                {
                    string checkStatus = refRow.TryGetValue("CHECK", out var checkVal) ? (checkVal?.ToString() ?? string.Empty).Trim().ToUpperInvariant() : string.Empty;
                    if (checkStatus == "FALSE" || checkStatus == "NA")
                    {
                        string cirNo = refRow.TryGetValue("cir_no", out var cirVal) ? (cirVal?.ToString() ?? string.Empty).Trim() : string.Empty;
                        if (!string.IsNullOrEmpty(cirNo))
                        {
                            invalidCirNoSet.Add(cirNo);
                        }
                    }
                }
            }

            // Bổ sung mã mạch File Mới thuộc danh sách cần xử lý để bỏ số 1 của dây/bundle Data Source cũ tương ứng.
            if (newFileErrorRows != null)
            {
                foreach (var errorRow in newFileErrorRows)
                {
                    bool isGroupHeader = errorRow.TryGetValue("IsGroupHeader", out var headerValue)
                        && headerValue is bool isHeader
                        && isHeader;
                    if (isGroupHeader)
                    {
                        continue;
                    }

                    string circuitNo = errorRow.TryGetValue("cir_no", out var circuitValue)
                        ? (circuitValue?.ToString() ?? string.Empty).Trim()
                        : string.Empty;
                    if (!string.IsNullOrEmpty(circuitNo))
                    {
                        invalidCirNoSet.Add(circuitNo);
                    }
                }
            }

            // C1. Nhận diện các nhóm Step1 (bộ SP/ST) có chứa ít nhất 1 sợi con bị False hoặc NA
            // Khi 1 sợi trong bộ bị hỏng/loại bỏ thì toàn bộ nhóm Step1 đó (cả dòng cha lẫn các dòng con) đều phải bị bỏ số 1
            var invalidBundleStep1Set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (invalidCirNoSet.Count > 0)
            {
                foreach (var item in cuttingList)
                {
                    string step1 = (item.Step1 ?? string.Empty).Trim();
                    string step2 = (item.Step2 ?? string.Empty).Trim();
                    bool isBundleChild = !string.IsNullOrEmpty(step1)
                        && !string.IsNullOrEmpty(step2)
                        && (step1.StartsWith("SP", StringComparison.OrdinalIgnoreCase)
                            || step1.StartsWith("ST", StringComparison.OrdinalIgnoreCase));

                    if (isBundleChild)
                    {
                        // Chỉ dùng dòng con đã chuẩn hóa trong DB để tìm mã mạch lỗi thuộc bộ.
                        if (IsRowMatchingInvalidCirNo(item, invalidCirNoSet))
                        {
                            invalidBundleStep1Set.Add(step1);
                        }
                    }
                }
            }

            // D. Map từng dòng Cutting thành Dictionary 43 cột + 2 cột L1
            string colL1SelectedName = !string.IsNullOrEmpty(selectedL1Code) ? selectedL1Code : "L1_Selected";
            string colL1NewFileName = !string.IsNullOrEmpty(newFilePartNo) ? newFilePartNo : "L1_NewFile";

            foreach (var item in cuttingList)
            {
                var row = new Dictionary<string, object?>
                {
                    ["ID"] = item.ID,
                    ["Project"] = item.Project,
                    ["Item"] = item.Item,
                    ["Group"] = item.Group,
                    ["1st_Step"] = item.Step1,
                    ["2nd_Step"] = item.Step2,
                    ["3rd_Step"] = item.Step3,
                    ["4th_Step"] = item.Step4,
                    ["Quantity"] = item.Quantity,
                    ["BundleSize"] = item.BundleSize,
                    ["LeadNo"] = item.LeadNo,
                    ["CombinationLeadNo"] = item.CombinationLeadNo,
                    ["T1Dir"] = item.T1Dir,
                    ["T1No"] = item.T1No,
                    ["T1Auto"] = item.T1Auto,
                    ["T2Dir"] = item.T2Dir,
                    ["T2No"] = item.T2No,
                    ["T2Auto"] = item.T2Auto,
                    ["WLink"] = item.WLink,
                    ["Term1"] = item.Term1,
                    ["REF1"] = item.REF1,
                    ["CCH1"] = item.CCH1,
                    ["CCW1"] = item.CCW1,
                    ["ICH1"] = item.ICH1,
                    ["ICW1"] = item.ICW1,
                    ["SS1"] = item.SS1,
                    ["Tube1"] = item.Tube1,
                    ["Strip1"] = item.Strip1,
                    ["WPartNo"] = item.WPartNo,
                    ["WRNo"] = item.WRNo,
                    ["Wire"] = item.Wire,
                    ["Diameter"] = item.Diameter,
                    ["Color"] = item.Color,
                    ["Length"] = item.Length,
                    ["Term2"] = item.Term2,
                    ["REF2"] = item.REF2,
                    ["CCH2"] = item.CCH2,
                    ["CCW2"] = item.CCW2,
                    ["ICH2"] = item.ICH2,
                    ["ICW2"] = item.ICW2,
                    ["SS2"] = item.SS2,
                    ["Tube2"] = item.Tube2,
                    ["Tape"] = item.Tape,
                    ["Strip2"] = item.Strip2
                };

                // Cột L1 (1): Mã L1 chọn ở dropdown -> Chỉ điền 1 nếu dây thực sự thuộc L1 tham khảo, dây giải pháp mới thêm vào thì để null
                bool isBelongToSelectedL1 = selectedL1CuttingIdSet.Contains(item.ID);
                object? l1SelectedValue = isBelongToSelectedL1 ? 1 : null;
                row[colL1SelectedName] = l1SelectedValue;
                row["L1_Selected"] = l1SelectedValue;

                // Cột L1 (2): Mã PartNo từ File mới
                // Mặc định fill 1 giống L1 tham khảo; 
                // Nếu là dây đơn bị lỗi HOẶC thuộc nhóm Step1 (bộ SP/ST) có ít nhất 1 sợi bị lỗi -> Xóa số 1 (để null)
                string currentStep1 = (item.Step1 ?? string.Empty).Trim();
                string currentStep2 = (item.Step2 ?? string.Empty).Trim();
                bool isPartOfInvalidBundle = !string.IsNullOrEmpty(currentStep1) && invalidBundleStep1Set.Contains(currentStep1);
                bool isBundleStep = currentStep1.StartsWith("SP", StringComparison.OrdinalIgnoreCase)
                    || currentStep1.StartsWith("ST", StringComparison.OrdinalIgnoreCase);
                bool isSingleWire = !string.IsNullOrEmpty(currentStep1)
                    && string.IsNullOrEmpty(currentStep2)
                    && !isBundleStep;
                bool isSingleInvalid = isSingleWire && IsRowMatchingInvalidCirNo(item, invalidCirNoSet);
                bool isInvalid = isPartOfInvalidBundle || isSingleInvalid;

                bool isSolution = solutionCuttingIdSet != null && solutionCuttingIdSet.Contains(item.ID);
                object? l1NewFileValue;

                if (isSolution)
                {
                    // Dây đã có phương án xử lý thay thế -> Luôn đánh số 1 vào cột L1 mới và đánh dấu cờ IsSolution để tô màu xanh
                    l1NewFileValue = 1;
                    row["IsSolution"] = true;
                }
                else
                {
                    l1NewFileValue = isInvalid ? null : (isBelongToSelectedL1 ? 1 : null);
                    row["IsSolution"] = false;
                }

                row[colL1NewFileName] = l1NewFileValue;
                row["L1_NewFile"] = l1NewFileValue;

                resultRows.Add(row);
            }

            return resultRows;
        }

        // Kiểm tra mã mạch lỗi trong LeadNo và các Step đã chuẩn hóa từ Data Source trong DB.
        private static bool IsRowMatchingInvalidCirNo(BOMCuttingListConvertCutting item, HashSet<string> invalidCirNoSet)
        {
            if (invalidCirNoSet.Count == 0)
            {
                return false;
            }

            string?[] candidates = new[] { item.LeadNo, item.Step2, item.Step1, item.Step3, item.Step4 };
            foreach (var candidate in candidates)
            {
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                string prefix = ExtractPrefixBeforeDot(candidate);
                if (string.IsNullOrEmpty(prefix))
                {
                    continue;
                }

                if (invalidCirNoSet.Contains(prefix))
                {
                    return true;
                }

                int dashIndex = prefix.IndexOf('-');
                if (dashIndex > 0)
                {
                    string rootPrefix = prefix.Substring(0, dashIndex).Trim();
                    if (invalidCirNoSet.Contains(rootPrefix))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Trích xuất ký tự trước dấu chấm đầu tiên (ví dụ: 'LB63.OU100.ENG' -> 'LB63')
        private static string ExtractPrefixBeforeDot(string? stepValue)
        {
            if (string.IsNullOrWhiteSpace(stepValue))
            {
                return string.Empty;
            }

            string text = stepValue.Trim();
            int dotIndex = text.IndexOf('.');
            if (dotIndex >= 0)
            {
                return text.Substring(0, dotIndex).Trim();
            }

            return text;
        }

        // Xây dựng dữ liệu cho Bảng Phương Án Xử Lý (SolutionData): 12 cột kỹ thuật Data Source
        // Số dòng luôn bằng 100% số dòng của bảng dây lỗi bên trái (1-1 matching)
        // Điều kiện so khớp 5 tiêu chí: ftml = Term1, ttml = Term2, sq = Diameter, color = Color, dim = Length
        // Trả về dữ liệu phương án, tập ID đã khớp, lựa chọn suffix và mã mạch dùng làm ví dụ.
        public virtual async Task<(List<Dictionary<string, object?>> SolutionRows, HashSet<long> MatchedCuttingIdSet, List<BOMCuttingListCompareSuffixOption> DistinctSuffixes, string? SampleCircuitNo)> BuildSolutionDataAsync(long? carModelID, List<Dictionary<string, object>>? newFileErrorRows, string? selectedSuffix = null, long? selectedSuffixDataSourceID = null, string? selectedProject = null, string? selectedItem = null, string? selectedGroup = null)
        {
            var solutionRows = new List<Dictionary<string, object?>>();
            var matchedCuttingIdSet = new HashSet<long>();
            var distinctSuffixes = new List<BOMCuttingListCompareSuffixOption>();

            if (newFileErrorRows == null || newFileErrorRows.Count == 0)
            {
                return (solutionRows, matchedCuttingIdSet, distinctSuffixes, null);
            }

            // Nếu không có carModelID hợp lệ: trả về danh sách các dòng rỗng tương ứng để bảo toàn số lượng dòng đối xứng
            if (!carModelID.HasValue || carModelID.Value <= 0)
            {
                if (selectedSuffixDataSourceID.HasValue || selectedSuffix != null || selectedProject != null || selectedItem != null || selectedGroup != null)
                {
                    throw new InvalidOperationException("Vui lòng chọn Car Model hợp lệ trước khi chọn thông tin suffix.");
                }
                foreach (var _ in newFileErrorRows)
                {
                    solutionRows.Add(CreateEmptySolutionRow());
                }
                return (solutionRows, matchedCuttingIdSet, distinctSuffixes, null);
            }

            // Lấy toàn bộ danh sách dây trong Data Source của Car Model đã chọn
            var cuttingList = await _BOMCuttingListConvertCuttingRepository
                .GetByCondition(o => o.ParentID == carModelID.Value && o.Active == true)
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.ID)
                .ToListAsync();
            var wireLengthChangeRecords = await _BOMCuttingListConvertWireLengthChangeRepository
                .GetByCondition(o => o.Active == true)
                .ToListAsync();
            var wireLengthChanges = wireLengthChangeRecords
                .Select(change => (
                    CirNo: (string?)change.Cir_no,
                    OriginalLength: change.OriginalLength,
                    ChangedLength: change.ChangedLength))
                .ToList();

            // Giữ lựa chọn đầu tiên theo SortOrder/ID ổn định sau khi gom các metadata tương đương.
            distinctSuffixes = cuttingList
                .Select(cutting =>
                {
                    string LeadNo = cutting.LeadNo ?? string.Empty;
                    int DotIndex = LeadNo.IndexOf('.');
                    string Suffix = DotIndex >= 0 ? LeadNo.Substring(DotIndex) : string.Empty;
                    return new { Cutting = cutting, Suffix };
                })
                .Where(o => !string.IsNullOrWhiteSpace(o.Suffix))
                .GroupBy(o => new
                {
                    Suffix = o.Suffix.ToUpperInvariant(),
                    Project = (o.Cutting.Project ?? string.Empty).Trim().ToUpperInvariant(),
                    Item = (o.Cutting.Item ?? string.Empty).Trim().ToUpperInvariant(),
                    Group = (o.Cutting.Group ?? string.Empty).Trim().ToUpperInvariant()
                })
                .OrderBy(o => o.Min(item => item.Cutting.SortOrder))
                .ThenBy(o => o.Min(item => item.Cutting.ID))
                .Select(o =>
                {
                    var Reference = o.First();
                    return new BOMCuttingListCompareSuffixOption
                    {
                        ID = Reference.Cutting.ID,
                        Suffix = Reference.Suffix,
                        Project = Reference.Cutting.Project,
                        Item = Reference.Cutting.Item,
                        Group = Reference.Cutting.Group,
                        DisplayLabel = $"{Reference.Suffix} ({Reference.Cutting.Project ?? string.Empty}, {Reference.Cutting.Item ?? string.Empty}, {Reference.Cutting.Group ?? string.Empty})"
                    };
                })
                .ToList();

            string? selectedProjectMetadata = selectedProject;
            string? selectedItemMetadata = selectedItem;
            string? selectedGroupMetadata = selectedGroup;
            bool hasCustomSuffixPayload = selectedSuffix != null || selectedProject != null || selectedItem != null || selectedGroup != null;
            if (selectedSuffixDataSourceID.HasValue && hasCustomSuffixPayload)
            {
                throw new InvalidOperationException("Gửi một lựa chọn suffix: dòng Data Source hoặc thông tin nhập khác.");
            }
            if (!selectedSuffixDataSourceID.HasValue && hasCustomSuffixPayload
                && (string.IsNullOrWhiteSpace(selectedSuffix) || string.IsNullOrWhiteSpace(selectedProject) || string.IsNullOrWhiteSpace(selectedItem)))
            {
                throw new InvalidOperationException("Project, Item và Suffix là bắt buộc khi nhập suffix khác.");
            }
            if (selectedSuffixDataSourceID.HasValue && selectedSuffixDataSourceID.Value <= 0)
            {
                throw new InvalidOperationException("Dòng suffix đã chọn không hợp lệ.");
            }
            if (selectedSuffixDataSourceID.HasValue)
            {
                var selectedReference = cuttingList.FirstOrDefault(o => o.ID == selectedSuffixDataSourceID.Value);
                if (selectedReference == null)
                {
                    throw new InvalidOperationException("Dòng suffix đã chọn không thuộc Data Source Active của Car Model hiện tại.");
                }

                string LeadNo = selectedReference.LeadNo ?? string.Empty;
                int DotIndex = LeadNo.IndexOf('.');
                selectedSuffix = DotIndex >= 0 ? LeadNo.Substring(DotIndex) : string.Empty;
                if (string.IsNullOrWhiteSpace(selectedSuffix))
                {
                    throw new InvalidOperationException("Dòng Data Source đã chọn không có suffix hợp lệ.");
                }
                selectedProjectMetadata = selectedReference.Project?.Trim();
                selectedItemMetadata = selectedReference.Item?.Trim();
                selectedGroupMetadata = selectedReference.Group?.Trim();
                if (string.IsNullOrWhiteSpace(selectedProjectMetadata) || string.IsNullOrWhiteSpace(selectedItemMetadata))
                {
                    throw new InvalidOperationException("Dòng Data Source đã chọn thiếu Project hoặc Item.");
                }
            }
            else if (hasCustomSuffixPayload)
            {
                selectedProjectMetadata = selectedProject!.Trim();
                selectedItemMetadata = selectedItem!.Trim();
                selectedGroupMetadata = selectedGroup?.Trim();
                selectedSuffix = selectedSuffix!.Trim();
                while (selectedSuffix.StartsWith("..", StringComparison.Ordinal))
                {
                    selectedSuffix = selectedSuffix.Substring(1);
                }
                if (!selectedSuffix.StartsWith('.'))
                {
                    selectedSuffix = $".{selectedSuffix}";
                }
            }

            // Xây dựng danh sách Bundle SP/ST từ Data Source để phục vụ so khớp cả bộ
            var dataSourceBundles = BuildDataSourceBundles(cuttingList);
            var matchedBundleStep1Set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Theo dõi số thứ tự Bundle lớn nhất đã được cấp phát trong lần Compare hiện tại (tách riêng cho SP và ST)
            var latestGeneratedBundleNumberByPrefix = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            int rowIndex = 0;
            int totalErrorRows = newFileErrorRows.Count;

            while (rowIndex < totalErrorRows)
            {
                var currentRow = newFileErrorRows[rowIndex];

                // KIỂM TRA 1: NẾU LÀ ĐẦU MỘT CỤM BỘ SP HOẶC ST (Bắt đầu bằng dòng IsGroupHeader = true)
                bool isGroupHeader = false;
                if (currentRow.TryGetValue("IsGroupHeader", out var ighVal) && ighVal is bool bHeader)
                {
                    isGroupHeader = bHeader;
                }

                if (isGroupHeader)
                {
                    string groupKey = GetRowStringValue(currentRow, "GroupKey");

                    // Thu thập toàn bộ các dòng con thuộc cùng groupKey ngay sau dòng header này
                    var bundleChildRows = new List<Dictionary<string, object>>();
                    int lookAhead = rowIndex + 1;
                    while (lookAhead < totalErrorRows)
                    {
                        var nextRow = newFileErrorRows[lookAhead];
                        bool nextIsHeader = nextRow.TryGetValue("IsGroupHeader", out var nihVal) && nihVal is bool nbHeader && nbHeader;
                        if (nextIsHeader)
                        {
                            break;
                        }

                        string nextGroupKey = GetRowStringValue(nextRow, "GroupKey");
                        if (!string.IsNullOrEmpty(groupKey) && string.Equals(nextGroupKey, groupKey, StringComparison.OrdinalIgnoreCase))
                        {
                            bundleChildRows.Add(nextRow);
                            lookAhead++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    // Tiến hành so khớp cụm File Mới này với các Bundle trong Data Source
                    var matchedBundleCandidates = FindMatchingBundleCandidates(bundleChildRows, dataSourceBundles, matchedBundleStep1Set);

                    // 3. Đổ kết quả cho Header và các dòng con của cụm SP/ST này
                    if (matchedBundleCandidates.Count > 0)
                    {
                        MatchedBundleCandidate selectedBundleCandidate = matchedBundleCandidates[0];
                        DataSourceBundle matchedBundle = selectedBundleCandidate.Bundle;
                        List<BOMCuttingListConvertCutting> matchedBundleChildOrder = selectedBundleCandidate.MatchedChildOrder;
                        matchedBundleStep1Set.Add(matchedBundle.Step1Key);
                        matchedCuttingIdSet.Add(matchedBundle.ParentRow.ID);

                        // Dòng Header nhận thông tin Dòng Cha đại diện của Bundle
                        var matchedBundleHeader = MapCuttingToSolutionRow(matchedBundle.ParentRow, isGroupHeader: true, isOriginalError: false);
                        AddBundleCandidateMetadata(matchedBundleHeader, matchedBundleCandidates);
                        solutionRows.Add(matchedBundleHeader);

                        // Các dòng con nhận thông tin các sợi con tương ứng 1-1
                        for (int i = 0; i < bundleChildRows.Count; i++)
                        {
                            var matchedChild = matchedBundleChildOrder[i];
                            matchedCuttingIdSet.Add(matchedChild.ID);

                            var originalChildRow = bundleChildRows[i];
                            bool childIsOrigError = originalChildRow.TryGetValue("IsOriginalError", out var cioe) && cioe is bool cVal && cVal;

                            solutionRows.Add(MapCuttingToSolutionRow(matchedChild, isGroupHeader: false, isOriginalError: childIsOrigError));
                        }
                    }
                    else
                    {
                        // Chỉ sau khi đã vét hết Bundle có sẵn mới chuyển sang luồng tạo phương án mới.
                        var newBundleRows = BuildNewBundleSolutionRows(groupKey, bundleChildRows, cuttingList, dataSourceBundles, latestGeneratedBundleNumberByPrefix, selectedSuffix, selectedProjectMetadata, selectedItemMetadata, selectedGroupMetadata, wireLengthChanges);

                        if (newBundleRows != null)
                        {
                            solutionRows.AddRange(newBundleRows);
                        }
                        else
                        {
                            var emptyHeader = CreateEmptySolutionRow();
                            emptyHeader["IsGroupHeader"] = true;
                            emptyHeader["IsOriginalError"] = false;
                            solutionRows.Add(emptyHeader);

                            for (int i = 0; i < bundleChildRows.Count; i++)
                            {
                                var originalChildRow = bundleChildRows[i];
                                bool childIsOrigError = originalChildRow.TryGetValue("IsOriginalError", out var cioe) && cioe is bool cVal && cVal;

                                var emptyChild = CreateEmptySolutionRow();
                                emptyChild["IsGroupHeader"] = false;
                                emptyChild["IsOriginalError"] = childIsOrigError;
                                solutionRows.Add(emptyChild);
                            }
                        }
                    }

                    // Cập nhật bước nhảy của rowIndex (bỏ qua header và các dòng con đã xử lý theo cụm)
                    rowIndex = lookAhead;
                    continue;
                }

                // KIỂM TRA 2: NẾU LÀ DÂY ĐƠN (Không thuộc cụm SP/ST nào)
                bool singleIsOriginalError = true;
                if (currentRow.TryGetValue("IsOriginalError", out var sioeVal) && sioeVal is bool sbVal)
                {
                    singleIsOriginalError = sbVal;
                }

                var matchedSingleCandidates = FindMatchingSingleWireCandidates(currentRow, cuttingList);

                if (matchedSingleCandidates.Count > 0)
                {
                    BOMCuttingListConvertCutting matchedSingleCutting = matchedSingleCandidates[0];
                    matchedCuttingIdSet.Add(matchedSingleCutting.ID);
                    var matchedSingleRow = MapCuttingToSolutionRow(matchedSingleCutting, isGroupHeader: false, isOriginalError: singleIsOriginalError);
                    AddSingleCandidateMetadata(matchedSingleRow, matchedSingleCandidates);
                    solutionRows.Add(matchedSingleRow);
                }
                else
                {
                    var (newSingleRow, _) = BuildNewSingleSolutionRow(currentRow, cuttingList, selectedSuffix, selectedProjectMetadata, selectedItemMetadata, selectedGroupMetadata, wireLengthChanges);
                    if (newSingleRow != null)
                    {
                        solutionRows.Add(newSingleRow);
                    }
                    else
                    {
                        var emptyRow = CreateEmptySolutionRow();
                        emptyRow["IsGroupHeader"] = false;
                        emptyRow["IsOriginalError"] = singleIsOriginalError;
                        solutionRows.Add(emptyRow);
                    }
                }

                rowIndex++;
            }

            string? sampleCircuitNo = null;
            int comparableRowCount = Math.Min(solutionRows.Count, newFileErrorRows.Count);
            for (int index = 0; index < comparableRowCount; index++)
            {
                if (solutionRows[index].TryGetValue("IsNewSolution", out var isNewSolution)
                    && isNewSolution is bool isNew
                    && isNew
                    && !(newFileErrorRows[index].TryGetValue("IsGroupHeader", out var isGroupHeader)
                        && isGroupHeader is bool isHeader
                        && isHeader))
                {
                    sampleCircuitNo = NormalizeCircuitNo(GetRowStringValue(newFileErrorRows[index], "cir_no"));
                    if (!string.IsNullOrWhiteSpace(sampleCircuitNo))
                    {
                        break;
                    }
                }
            }

            return (solutionRows, matchedCuttingIdSet, distinctSuffixes, sampleCircuitNo);
        }

        // Xây dựng dữ liệu xem trước Convert kết hợp Data Source:
        // - Với SP/ST: tìm Bundle có sẵn khớp 5 tiêu chí; nếu không khớp thì tạo mới SP/ST nối tiếp số lớn nhất.
        // - Với Dây đơn: tìm dây đơn có sẵn khớp tiêu chí; nếu không khớp thì tạo mới LeadNo theo Project/Item.
        // - Đánh dấu IsNewSolution = true cho dòng mới tạo để hiển thị màu xanh trên giao diện.
        public virtual async Task<List<Dictionary<string, object?>>> BuildConvertDataAsync(
            long carModelID,
            string project,
            string item,
            List<Dictionary<string, object>> fileRows)
        {
            var convertRows = new List<Dictionary<string, object?>>();
            if (fileRows == null || fileRows.Count == 0)
            {
                return convertRows;
            }

            string cleanProject = (project ?? string.Empty).Trim();
            string cleanItem = (item ?? string.Empty).Trim();
            string defaultSuffix = (!string.IsNullOrEmpty(cleanItem) || !string.IsNullOrEmpty(cleanProject))
                ? $".{cleanItem}.{cleanProject}"
                : string.Empty;

            var cuttingList = new List<BOMCuttingListConvertCutting>();
            if (carModelID > 0)
            {
                cuttingList = await _BOMCuttingListConvertCuttingRepository
                    .GetByCondition(o => o.ParentID == carModelID && o.Active == true)
                    .OrderBy(o => o.SortOrder)
                    .ThenBy(o => o.ID)
                    .ToListAsync();
            }

            var dataSourceBundles = BuildDataSourceBundles(cuttingList);
            var matchedBundleStep1Set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var latestGeneratedBundleNumberByPrefix = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Bảng đếm số nhánh đã cấp phát cho từng circuitNo trong suốt đợt Convert
            var generatedBranchByCircuitNo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Nạp bảng tra cứu Direction (Code -> Name) phục vụ giải mã hướng cho bộ SP
            var directionList = await _BOMCuttingListConvertDirectionRepository
                .GetByCondition(o => o.Active == true)
                .ToListAsync();
            var directionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var dirItem in directionList)
            {
                if (!string.IsNullOrWhiteSpace(dirItem.Code))
                {
                    directionMap[dirItem.Code.Trim()] = (dirItem.Name ?? string.Empty).Trim();
                }
            }

            int totalRows = fileRows.Count;
            int rowIndex = 0;

            while (rowIndex < totalRows)
            {
                var currentRow = fileRows[rowIndex];
                bool isGroupHeader = currentRow.TryGetValue("IsGroupHeader", out var isHdrVal)
                    && isHdrVal is bool bHeader && bHeader;

                if (isGroupHeader)
                {
                    string groupKey = GetRowStringValue(currentRow, "GroupKey");
                    var bundleChildRows = new List<Dictionary<string, object>>();
                    int lookAhead = rowIndex + 1;

                    while (lookAhead < totalRows)
                    {
                        var nextRow = fileRows[lookAhead];
                        bool nextIsHeader = nextRow.TryGetValue("IsGroupHeader", out var nihVal)
                            && nihVal is bool nbHeader && nbHeader;
                        if (nextIsHeader)
                        {
                            break;
                        }

                        string nextGroupKey = GetRowStringValue(nextRow, "GroupKey");
                        if (!string.IsNullOrEmpty(groupKey) && string.Equals(nextGroupKey, groupKey, StringComparison.OrdinalIgnoreCase))
                        {
                            bundleChildRows.Add(nextRow);
                            lookAhead++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    // 1. Thử so khớp với Bundle có sẵn trong Data Source
                    var matchedBundleCandidates = FindMatchingBundleCandidates(bundleChildRows, dataSourceBundles, matchedBundleStep1Set);

                    if (matchedBundleCandidates.Count > 0)
                    {
                        MatchedBundleCandidate selectedBundleCandidate = matchedBundleCandidates[0];
                        DataSourceBundle matchedBundle = selectedBundleCandidate.Bundle;
                        List<BOMCuttingListConvertCutting> matchedBundleChildOrder = selectedBundleCandidate.MatchedChildOrder;
                        matchedBundleStep1Set.Add(matchedBundle.Step1Key);

                        var matchedBundleHeader = MapCuttingToSolutionRow(matchedBundle.ParentRow, isGroupHeader: true, isOriginalError: false);
                        matchedBundleHeader["L1"] = 1;
                        matchedBundleHeader["IsNewSolution"] = false;
                        matchedBundleHeader["GroupKey"] = groupKey;
                        convertRows.Add(matchedBundleHeader);

                        // Lưu hướng gần nhất trong phạm vi cụm SP (A hoặc B)
                        string lastKnownDirection = string.Empty;

                        for (int i = 0; i < bundleChildRows.Count; i++)
                        {
                            var matchedChild = matchedBundleChildOrder[i];
                            var matchedChildRow = MapCuttingToSolutionRow(matchedChild, isGroupHeader: false, isOriginalError: false);

                            // Nếu là bộ SP: cập nhật lại T1Dir và T2Dir theo file mới
                            if (groupKey.StartsWith("SP", StringComparison.OrdinalIgnoreCase))
                            {
                                var childSourceRow = bundleChildRows[i];
                                string jSym1 = GetRowStringValue(childSourceRow, "j_sym1");
                                string jSym2 = GetRowStringValue(childSourceRow, "j_sym2");
                                var (t1Dir, t2Dir) = ResolveSpRowDirections(jSym1, jSym2, directionMap, ref lastKnownDirection);
                                matchedChildRow["T1Dir"] = t1Dir;
                                matchedChildRow["T2Dir"] = t2Dir;
                            }

                            matchedChildRow["L1"] = 1;
                            matchedChildRow["IsNewSolution"] = false;
                            matchedChildRow["GroupKey"] = groupKey;
                            convertRows.Add(matchedChildRow);
                        }
                    }
                    else
                    {
                        // 2. Không khớp hoặc chưa có Data Source: Tạo mới Bundle SP/ST
                        string bundlePrefix = groupKey.StartsWith("ST", StringComparison.OrdinalIgnoreCase) ? "ST" : "SP";

                        int maxExistingBundleNumber = dataSourceBundles
                            .Where(bundle => bundle.Step1Key.StartsWith(bundlePrefix, StringComparison.OrdinalIgnoreCase))
                            .Select(bundle => ExtractBundleNumber(bundle.Step1Key))
                            .DefaultIfEmpty(0)
                            .Max();

                        int latestBundleNumber = maxExistingBundleNumber;
                        if (latestGeneratedBundleNumberByPrefix.TryGetValue(bundlePrefix, out int latestGenerated))
                        {
                            latestBundleNumber = Math.Max(latestBundleNumber, latestGenerated);
                        }

                        int newBundleNumber = latestBundleNumber + 1;
                        latestGeneratedBundleNumberByPrefix[bundlePrefix] = newBundleNumber;

                        // Xác định suffix cho Bundle mới: ưu tiên từ Data Source nếu có, fallback về defaultSuffix
                        string bundleSuffix = defaultSuffix;
                        var sampleBundle = dataSourceBundles
                            .FirstOrDefault(b => b.Step1Key.StartsWith(bundlePrefix, StringComparison.OrdinalIgnoreCase));
                        if (sampleBundle != null && TryExtractBundleSuffix(sampleBundle.Step1Key, out string dsBundleSuffix))
                        {
                            bundleSuffix = dsBundleSuffix;
                        }

                        string newBundleName = $"{bundlePrefix}{newBundleNumber}{bundleSuffix}";
                        List<(string? Term1, string? Term2, bool HasJoint, bool IsSwapped)>? spJointTerminalLayout = null;
                        List<(string? T1Dir, string? T2Dir)>? spJointDirections = null;
                        if (bundlePrefix == "SP")
                        {
                            spJointTerminalLayout = ResolveSpJointTerminalLayout(bundleChildRows);
                            spJointDirections = ResolveSpJointDirections(bundleChildRows, spJointTerminalLayout);
                        }

                        var newHeaderRow = CreateEmptyConvertPreviewRowInternal();
                        newHeaderRow["IsGroupHeader"] = true;
                        newHeaderRow["IsNewSolution"] = true;
                        newHeaderRow["1st_Step"] = newBundleName;
                        newHeaderRow["Project"] = cleanProject;
                        newHeaderRow["Item"] = cleanItem;
                        newHeaderRow["L1"] = 1;
                        newHeaderRow["GroupKey"] = groupKey;
                        convertRows.Add(newHeaderRow);

                        for (int childRowIndex = 0; childRowIndex < bundleChildRows.Count; childRowIndex++)
                        {
                            var childRow = bundleChildRows[childRowIndex];
                            string circuitNo = NormalizeCircuitNo(GetRowStringValue(childRow, "cir_no"));
                            int branchNumber = ResolveNextBranchNumber(circuitNo, cuttingList, generatedBranchByCircuitNo);

                            string branchSuffix = branchNumber == 0
                                ? string.Empty
                                : (branchNumber < 100 ? $"-{branchNumber:00}" : $"-{branchNumber}");
                            string leadNo = $"{circuitNo}{branchSuffix}{defaultSuffix}";

                            var newChildSolution = BuildNewWireSolutionRow(childRow, cuttingList, newBundleName, defaultSuffix, branchNumber);
                            if (newChildSolution == null)
                            {
                                newChildSolution = CreateEmptyConvertPreviewRowInternal();
                                newChildSolution["1st_Step"] = newBundleName;
                                newChildSolution["2nd_Step"] = leadNo;
                                newChildSolution["LeadNo"] = leadNo;
                            }

                            // Mã hoàn toàn mới (chưa có trong Data Source) thì Bundle Size mặc định = 100.
                            // Mã đã có prefix rồi chỉ tăng số nhánh thì giữ nguyên giá trị kế thừa từ dây gốc.
                            if (!HasExistingWireForCircuitNo(circuitNo, cuttingList))
                            {
                                newChildSolution["BundleSize"] = 100;
                            }

                            if (spJointDirections != null)
                            {
                                newChildSolution["T1Dir"] = spJointDirections[childRowIndex].T1Dir;
                                newChildSolution["T2Dir"] = spJointDirections[childRowIndex].T2Dir;
                            }

                            if (spJointTerminalLayout != null)
                            {
                                ApplySpJointTerminalLayout(newChildSolution, spJointTerminalLayout[childRowIndex]);
                            }

                            newChildSolution["IsGroupHeader"] = false;
                            newChildSolution["IsNewSolution"] = true;
                            newChildSolution["Project"] = cleanProject;
                            newChildSolution["Item"] = cleanItem;
                            newChildSolution["L1"] = 1;
                            newChildSolution["GroupKey"] = groupKey;
                            convertRows.Add(newChildSolution);
                        }
                    }

                    rowIndex = lookAhead;
                    continue;
                }

                // 3. XỬ LÝ DÂY ĐƠN
                var matchedSingleCandidates = FindMatchingSingleWireCandidates(currentRow, cuttingList);

                if (matchedSingleCandidates.Count > 0)
                {
                    var matchedCutting = matchedSingleCandidates[0];
                    var matchedRow = MapCuttingToSolutionRow(matchedCutting, isGroupHeader: false, isOriginalError: false);
                    matchedRow["L1"] = 1;
                    matchedRow["IsNewSolution"] = false;
                    convertRows.Add(matchedRow);
                }
                else
                {
                    string circuitNo = NormalizeCircuitNo(GetRowStringValue(currentRow, "cir_no"));
                    int branchNumber = ResolveNextBranchNumber(circuitNo, cuttingList, generatedBranchByCircuitNo);

                    string branchSuffix = branchNumber == 0
                        ? string.Empty
                        : (branchNumber < 100 ? $"-{branchNumber:00}" : $"-{branchNumber}");
                    string leadNo = $"{circuitNo}{branchSuffix}{defaultSuffix}";

                    var newSingleSolution = BuildNewWireSolutionRow(currentRow, cuttingList, string.Empty, defaultSuffix, branchNumber);
                    if (newSingleSolution == null)
                    {
                        newSingleSolution = CreateEmptyConvertPreviewRowInternal();
                        newSingleSolution["1st_Step"] = leadNo;
                        newSingleSolution["LeadNo"] = leadNo;
                    }

                    // Mã hoàn toàn mới (chưa có trong Data Source) thì Bundle Size mặc định = 100.
                    // Mã đã có prefix rồi chỉ tăng số nhánh thì giữ nguyên giá trị kế thừa từ dây gốc.
                    if (!HasExistingWireForCircuitNo(circuitNo, cuttingList))
                    {
                        newSingleSolution["BundleSize"] = 100;
                    }

                    newSingleSolution["IsGroupHeader"] = false;
                    newSingleSolution["IsNewSolution"] = true;
                    newSingleSolution["Project"] = cleanProject;
                    newSingleSolution["Item"] = cleanItem;
                    newSingleSolution["L1"] = 1;
                    convertRows.Add(newSingleSolution);
                }

                rowIndex++;
            }

            return convertRows;
        }

        // Tính số nhánh tiếp theo cho 1 mã circuitNo (kết hợp cả Data Source và các dây mới sinh trong phiên Convert)
        private static int ResolveNextBranchNumber(
            string circuitNo,
            List<BOMCuttingListConvertCutting> cuttingList,
            Dictionary<string, int> generatedBranchByCircuitNo)
        {
            if (string.IsNullOrWhiteSpace(circuitNo))
            {
                return 0;
            }

            int branch;
            if (generatedBranchByCircuitNo.TryGetValue(circuitNo, out int currentMaxGenerated))
            {
                branch = currentMaxGenerated + 1;
                generatedBranchByCircuitNo[circuitNo] = branch;
                return branch;
            }

            var nearestRows = cuttingList
                .Where(cutting => string.Equals(ExtractCircuitNoFromSteps(cutting), circuitNo, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(cutting => ExtractBranchNumber(cutting.LeadNo ?? cutting.Step2 ?? cutting.Step1, circuitNo))
                .ToList();

            if (nearestRows.Count > 0)
            {
                int maxExisting = ExtractBranchNumber(nearestRows[0].LeadNo ?? nearestRows[0].Step2 ?? nearestRows[0].Step1, circuitNo);
                branch = maxExisting >= 0 ? maxExisting + 1 : 1;
            }
            else
            {
                branch = 0;
            }

            generatedBranchByCircuitNo[circuitNo] = branch;
            return branch;
        }

        // Kiểm tra mã mạch đã tồn tại trong Data Source hay chưa.
        // Dùng để phân biệt "mã tạo mới hoàn toàn" (chưa có trong DB) với "mã đã có prefix, chỉ tăng số nhánh".
        private static bool HasExistingWireForCircuitNo(
            string circuitNo,
            List<BOMCuttingListConvertCutting> cuttingList)
        {
            if (string.IsNullOrWhiteSpace(circuitNo))
            {
                return false;
            }

            return cuttingList.Any(cutting =>
                string.Equals(ExtractCircuitNoFromSteps(cutting), circuitNo, StringComparison.OrdinalIgnoreCase));
        }

        private static Dictionary<string, object?> CreateEmptyConvertPreviewRowInternal()
        {
            return new Dictionary<string, object?>
            {
                ["ID"] = null,
                ["IsGroupHeader"] = false,
                ["IsOriginalError"] = false,
                ["IsNewSolution"] = false,
                ["Project"] = string.Empty,
                ["Item"] = string.Empty,
                ["Group"] = string.Empty,
                ["1st_Step"] = string.Empty,
                ["2nd_Step"] = string.Empty,
                ["3rd_Step"] = string.Empty,
                ["4th_Step"] = string.Empty,
                ["Quantity"] = string.Empty,
                ["BundleSize"] = string.Empty,
                ["LeadNo"] = string.Empty,
                ["CombinationLeadNo"] = string.Empty,
                ["T1Dir"] = string.Empty,
                ["T1No"] = string.Empty,
                ["T1Auto"] = string.Empty,
                ["T2Dir"] = string.Empty,
                ["T2No"] = string.Empty,
                ["T2Auto"] = string.Empty,
                ["WLink"] = string.Empty,
                ["Term1"] = string.Empty,
                ["REF1"] = string.Empty,
                ["CCH1"] = string.Empty,
                ["CCW1"] = string.Empty,
                ["ICH1"] = string.Empty,
                ["ICW1"] = string.Empty,
                ["SS1"] = string.Empty,
                ["Tube1"] = string.Empty,
                ["Strip1"] = string.Empty,
                ["WPartNo"] = string.Empty,
                ["WRNo"] = string.Empty,
                ["Wire"] = string.Empty,
                ["Diameter"] = string.Empty,
                ["Color"] = string.Empty,
                ["Length"] = string.Empty,
                ["Term2"] = string.Empty,
                ["REF2"] = string.Empty,
                ["CCH2"] = string.Empty,
                ["CCW2"] = string.Empty,
                ["ICH2"] = string.Empty,
                ["ICW2"] = string.Empty,
                ["SS2"] = string.Empty,
                ["Tube2"] = string.Empty,
                ["Tape"] = string.Empty,
                ["Strip2"] = string.Empty,
                ["L1"] = 1
            };
        }

        // Helper map 1 dòng cutting sang đối tượng Dictionary hiển thị trên Bảng Phương Án Xử Lý
        private static Dictionary<string, object?> MapCuttingToSolutionRow(BOMCuttingListConvertCutting cutting, bool isGroupHeader, bool isOriginalError)
        {
            return new Dictionary<string, object?>
            {
                ["ID"] = cutting.ID,
                ["IsGroupHeader"] = isGroupHeader,
                ["IsOriginalError"] = isOriginalError,
                ["IsNewSolution"] = false,
                ["Project"] = cutting.Project,
                ["Item"] = cutting.Item,
                ["Group"] = cutting.Group,
                ["1st_Step"] = cutting.Step1,
                ["2nd_Step"] = cutting.Step2,
                ["3rd_Step"] = cutting.Step3,
                ["4th_Step"] = cutting.Step4,
                ["Quantity"] = cutting.Quantity,
                ["BundleSize"] = cutting.BundleSize,
                ["LeadNo"] = cutting.LeadNo,
                ["CombinationLeadNo"] = cutting.CombinationLeadNo,
                ["T1Dir"] = cutting.T1Dir,
                ["T1No"] = cutting.T1No,
                ["T1Auto"] = cutting.T1Auto,
                ["T2Dir"] = cutting.T2Dir,
                ["T2No"] = cutting.T2No,
                ["T2Auto"] = cutting.T2Auto,
                ["WLink"] = cutting.WLink,
                ["Term1"] = cutting.Term1,
                ["REF1"] = cutting.REF1,
                ["CCH1"] = cutting.CCH1,
                ["CCW1"] = cutting.CCW1,
                ["ICH1"] = cutting.ICH1,
                ["ICW1"] = cutting.ICW1,
                ["SS1"] = cutting.SS1,
                ["Tube1"] = cutting.Tube1,
                ["Strip1"] = cutting.Strip1,
                ["WPartNo"] = cutting.WPartNo,
                ["WRNo"] = cutting.WRNo,
                ["Wire"] = cutting.Wire,
                ["Diameter"] = cutting.Diameter,
                ["Color"] = cutting.Color,
                ["Length"] = cutting.Length,
                ["Term2"] = cutting.Term2,
                ["REF2"] = cutting.REF2,
                ["CCH2"] = cutting.CCH2,
                ["CCW2"] = cutting.CCW2,
                ["ICH2"] = cutting.ICH2,
                ["ICW2"] = cutting.ICW2,
                ["SS2"] = cutting.SS2,
                ["Tube2"] = cutting.Tube2,
                ["Tape"] = cutting.Tape,
                ["Strip2"] = cutting.Strip2
            };
        }

        // Gắn toàn bộ ứng viên Data Source vào dòng header của bundle đang được chọn mặc định.
        private static void AddBundleCandidateMetadata(
            Dictionary<string, object?> solutionHeader,
            List<MatchedBundleCandidate> matchedBundleCandidates)
        {
            solutionHeader["CandidateCount"] = matchedBundleCandidates.Count;
            solutionHeader["HasAlternativeSolutions"] = matchedBundleCandidates.Count > 1;
            solutionHeader["SelectedCandidateKey"] = matchedBundleCandidates[0].Bundle.Step1Key;

            if (matchedBundleCandidates.Count <= 1)
            {
                return;
            }

            solutionHeader["Candidates"] = matchedBundleCandidates
                .Select(candidate => new Dictionary<string, object?>
                {
                    ["CandidateKey"] = candidate.Bundle.Step1Key,
                    ["CandidateType"] = "Bundle",
                    ["CuttingIds"] = new[]
                    {
                        candidate.Bundle.ParentRow.ID
                    }
                    .Concat(candidate.MatchedChildOrder.Select(child => child.ID))
                    .ToList(),
                    ["Rows"] = new[]
                    {
                        MapCuttingToSolutionRow(candidate.Bundle.ParentRow, isGroupHeader: true, isOriginalError: false)
                    }
                    .Concat(candidate.MatchedChildOrder.Select(child =>
                        MapCuttingToSolutionRow(child, isGroupHeader: false, isOriginalError: false)))
                    .ToList()
                })
                .ToList();
        }

        // Gắn toàn bộ ứng viên Data Source vào dòng dây đơn đang được chọn mặc định.
        private static void AddSingleCandidateMetadata(
            Dictionary<string, object?> solutionRow,
            List<BOMCuttingListConvertCutting> matchedSingleCandidates)
        {
            solutionRow["CandidateCount"] = matchedSingleCandidates.Count;
            solutionRow["HasAlternativeSolutions"] = matchedSingleCandidates.Count > 1;
            solutionRow["SelectedCandidateKey"] = matchedSingleCandidates[0].ID.ToString();

            if (matchedSingleCandidates.Count <= 1)
            {
                return;
            }

            solutionRow["Candidates"] = matchedSingleCandidates
                .Select(candidate => new Dictionary<string, object?>
                {
                    ["CandidateKey"] = candidate.ID.ToString(),
                    ["CandidateType"] = "Single",
                    ["CuttingIds"] = new[] { candidate.ID },
                    ["Rows"] = new[]
                    {
                        MapCuttingToSolutionRow(candidate, isGroupHeader: false, isOriginalError: false)
                    }
                })
                .ToList();
        }

        // Tạo Bundle mới ở bước hiển thị; không ghi đối tượng mới vào Data Source.
        private static List<Dictionary<string, object?>>? BuildNewBundleSolutionRows(
            string groupKey,
            List<Dictionary<string, object>> newChildRows,
            List<BOMCuttingListConvertCutting> cuttingList,
            List<DataSourceBundle> dataSourceBundles,
            Dictionary<string, int> latestGeneratedBundleNumberByPrefix,
            string? preferredTechnicalSuffix,
            string? selectedProject,
            string? selectedItem,
            string? selectedGroup,
            IEnumerable<(string? CirNo, decimal OriginalLength, decimal ChangedLength)> wireLengthChanges)
        {
            string bundlePrefix = groupKey.StartsWith("ST", StringComparison.OrdinalIgnoreCase) ? "ST" : "SP";
            var maxBundle = dataSourceBundles
                .Where(bundle => bundle.Step1Key.StartsWith(bundlePrefix, StringComparison.OrdinalIgnoreCase))
                .Where(bundle => ExtractBundleNumber(bundle.Step1Key) >= 0)
                .OrderByDescending(bundle => ExtractBundleNumber(bundle.Step1Key))
                .FirstOrDefault();

            if (maxBundle == null || !TryExtractBundleSuffix(maxBundle.Step1Key, out string suffix))
            {
                return null;
            }

            int maxExistingBundleNumber = ExtractBundleNumber(maxBundle.Step1Key);
            if (maxExistingBundleNumber < 0)
            {
                return null;
            }

            int latestBundleNumber = maxExistingBundleNumber;
            if (latestGeneratedBundleNumberByPrefix.TryGetValue(bundlePrefix, out int latestGeneratedBundleNumber))
            {
                latestBundleNumber = Math.Max(latestBundleNumber, latestGeneratedBundleNumber);
            }

            int newBundleNumber = latestBundleNumber + 1;
            if (!string.IsNullOrWhiteSpace(preferredTechnicalSuffix))
            {
                suffix = preferredTechnicalSuffix.Trim();
            }
            string newBundleName = $"{bundlePrefix}{newBundleNumber}{suffix}";

            var selectedRows = new List<(Dictionary<string, object> NewRow, BOMCuttingListConvertCutting? ExistingRow)>();
            DataSourceBundle? sameBundle = null;

            foreach (var bundle in dataSourceBundles.Where(bundle => bundle.Step1Key.StartsWith(bundlePrefix, StringComparison.OrdinalIgnoreCase)))
            {
                var usedChildren = new HashSet<long>();
                var candidateRows = new List<(Dictionary<string, object> NewRow, BOMCuttingListConvertCutting ExistingRow)>();
                bool allMatched = true;

                foreach (var newRow in newChildRows)
                {
                    var matchedChild = bundle.ChildRows.FirstOrDefault(child =>
                        !usedChildren.Contains(child.ID) && IsCompleteTechnicalMatch(newRow, child));
                    if (matchedChild == null)
                    {
                        allMatched = false;
                        break;
                    }

                    usedChildren.Add(matchedChild.ID);
                    candidateRows.Add((newRow, matchedChild));
                }

                if (allMatched)
                {
                    sameBundle = bundle;
                    selectedRows = candidateRows.Select(item => (item.NewRow, (BOMCuttingListConvertCutting?)item.ExistingRow)).ToList();
                    break;
                }
            }

            if (sameBundle == null)
            {
                foreach (var newRow in newChildRows)
                {
                    var existingRow = cuttingList
                        .Where(cutting => IsBundleChild(cutting) && IsCompleteTechnicalMatch(newRow, cutting))
                        .OrderBy(cutting => cutting.ID)
                        .FirstOrDefault();
                    selectedRows.Add((newRow, existingRow));
                }
            }

            List<(string? Term1, string? Term2, bool HasJoint, bool IsSwapped)>? spJointTerminalLayout = null;
            if (bundlePrefix == "SP")
            {
                spJointTerminalLayout = ResolveSpJointTerminalLayout(newChildRows);
            }

            var result = new List<Dictionary<string, object?>>();
            var header = MapCuttingToSolutionRow(maxBundle.ParentRow, isGroupHeader: true, isOriginalError: false);
            header["1st_Step"] = newBundleName;
            header["2nd_Step"] = null;
            header["3rd_Step"] = null;
            header["4th_Step"] = null;
            header["LeadNo"] = null;
            header["Project"] = selectedProject;
            header["Item"] = selectedItem;
            header["Group"] = selectedGroup;
            header["IsNewSolution"] = true;
            result.Add(header);

            for (int rowIndex = 0; rowIndex < selectedRows.Count; rowIndex++)
            {
                var selectedRow = selectedRows[rowIndex];
                Dictionary<string, object?> solutionRow;
                if (selectedRow.ExistingRow != null)
                {
                    solutionRow = MapCuttingToSolutionRow(selectedRow.ExistingRow, false, IsOriginalError(selectedRow.NewRow));
                    solutionRow["1st_Step"] = newBundleName;
                    solutionRow["Project"] = selectedProject;
                    solutionRow["Item"] = selectedItem;
                    solutionRow["Group"] = selectedGroup;
                }
                else
                {
                    solutionRow = BuildNewWireSolutionRow(selectedRow.NewRow, cuttingList, newBundleName, suffix, preferredTechnicalSuffix: preferredTechnicalSuffix, selectedProject: selectedProject, selectedItem: selectedItem, selectedGroup: selectedGroup, wireLengthChanges: wireLengthChanges);
                    if (solutionRow == null)
                    {
                        return null;
                    }
                }

                if (spJointTerminalLayout != null)
                {
                    ApplySpJointTerminalLayout(solutionRow, spJointTerminalLayout[rowIndex]);
                }

                solutionRow["IsNewSolution"] = true;
                result.Add(solutionRow);
            }

            latestGeneratedBundleNumberByPrefix[bundlePrefix] = newBundleNumber;
            return result;
        }

        // Tạo phương án mới cho dây đơn sau khi đã tìm hết dây đơn có sẵn.
        private static (Dictionary<string, object?>? SolutionRow, string FailureReason) BuildNewSingleSolutionRow(
            Dictionary<string, object> newRow,
            List<BOMCuttingListConvertCutting> cuttingList,
            string? preferredTechnicalSuffix,
            string? selectedProject,
            string? selectedItem,
            string? selectedGroup,
            IEnumerable<(string? CirNo, decimal OriginalLength, decimal ChangedLength)> wireLengthChanges)
        {
            string rawCircuitNo = GetRowStringValue(newRow, "cir_no");
            string circuitNo = NormalizeCircuitNo(rawCircuitNo);

            if (string.IsNullOrWhiteSpace(circuitNo))
            {
                return (null, $"cir_no rỗng hoặc không hợp lệ (giá trị gốc='{rawCircuitNo}')");
            }

            var matchingCircuitRows = cuttingList
                .Where(cutting => string.Equals(ExtractCircuitNoFromSteps(cutting), circuitNo, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matchingCircuitRows.Count == 0)
            {
                return (null, $"không tìm thấy bất kỳ dây mẫu nào trong Data Source có cir_no='{circuitNo}' để kế thừa Suffix");
            }

            var maxExisting = matchingCircuitRows
                .OrderByDescending(cutting => ExtractBranchNumber(cutting.LeadNo ?? cutting.Step2 ?? cutting.Step1, circuitNo))
                .FirstOrDefault();

            if (maxExisting == null || !TryExtractSuffixFromCutting(maxExisting, out string suffix))
            {
                string candidateSample = maxExisting != null ? (maxExisting.LeadNo ?? maxExisting.Step2 ?? maxExisting.Step1 ?? "null") : "null";
                return (null, $"không trích xuất được Suffix hợp lệ (dấu '.') từ sợi mẫu '{candidateSample}'");
            }

            int maxBranch = ExtractBranchNumber(maxExisting.LeadNo ?? maxExisting.Step2 ?? maxExisting.Step1, circuitNo);
            if (maxBranch < 0)
            {
                string candidateSample = maxExisting.LeadNo ?? maxExisting.Step2 ?? maxExisting.Step1 ?? "null";
                return (null, $"không đọc được số nhánh lớn nhất từ sợi mẫu '{candidateSample}' theo định dạng '{circuitNo}-XX'");
            }

            if (!string.IsNullOrWhiteSpace(preferredTechnicalSuffix))
            {
                suffix = preferredTechnicalSuffix.Trim();
            }

            var solutionRow = BuildNewWireSolutionRow(newRow, cuttingList, string.Empty, suffix, maxBranch + 1, preferredTechnicalSuffix, selectedProject, selectedItem, selectedGroup, wireLengthChanges);
            if (solutionRow == null)
            {
                return (null, "không xây dựng được dòng dây mới trong BuildNewWireSolutionRow");
            }

            return (solutionRow, string.Empty);
        }

        // Đặt tên theo nhánh lớn nhất, nhưng kế thừa kỹ thuật từ mẫu cùng mã ít lệch nhất.
        private static Dictionary<string, object?>? BuildNewWireSolutionRow(
            Dictionary<string, object> newRow,
            List<BOMCuttingListConvertCutting> cuttingList,
            string newBundleName,
            string suffix,
            int? requestedBranchNumber = null,
            string? preferredTechnicalSuffix = null,
            string? selectedProject = null,
            string? selectedItem = null,
            string? selectedGroup = null,
            IEnumerable<(string? CirNo, decimal OriginalLength, decimal ChangedLength)>? wireLengthChanges = null)
        {
            string circuitNo = NormalizeCircuitNo(GetRowStringValue(newRow, "cir_no"));
            var existingCircuitRowsByBranch = cuttingList
                .Where(cutting => string.Equals(ExtractCircuitNoFromSteps(cutting), circuitNo, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(cutting => ExtractBranchNumber(cutting.LeadNo ?? cutting.Step2 ?? cutting.Step1, circuitNo))
                .ToList();

            int branchNumber = requestedBranchNumber ?? (existingCircuitRowsByBranch.Count > 0
                ? ExtractBranchNumber(existingCircuitRowsByBranch[0].LeadNo ?? existingCircuitRowsByBranch[0].Step2 ?? existingCircuitRowsByBranch[0].Step1, circuitNo) + 1
                : 0);
            if (branchNumber < 0)
            {
                return null;
            }

            string branchSuffix = branchNumber == 0
                ? string.Empty
                : (branchNumber < 100 ? $"-{branchNumber:00}" : $"-{branchNumber}");
            string leadNo = $"{circuitNo}{branchSuffix}{suffix}";
            var technicalSample = FindClosestTechnicalSample(newRow, cuttingList, newBundleName, preferredTechnicalSuffix);
            var row = CreateEmptySolutionRow();
            bool isBundleChild = !string.IsNullOrEmpty(newBundleName);
            row["1st_Step"] = isBundleChild ? newBundleName : leadNo;
            row["2nd_Step"] = isBundleChild ? leadNo : null;
            row["LeadNo"] = leadNo;
            row["Project"] = selectedProject;
            row["Item"] = selectedItem;
            row["Group"] = selectedGroup;
            row["Term1"] = GetRowStringValue(newRow, "ftml");
            row["SS1"] = GetRowStringValue(newRow, "fpc");
            row["Tube1"] = GetRowStringValue(newRow, "fpc1");
            row["Wire"] = GetRowStringValue(newRow, "w_name");
            row["Diameter"] = GetRowDoubleValue(newRow, "sq");
            row["Color"] = GetRowStringValue(newRow, "color");
            row["WPartNo"] = GetRowStringValue(newRow, "w_code");
            row["Term2"] = GetRowStringValue(newRow, "ttml");
            row["SS2"] = GetRowStringValue(newRow, "tpc");
            row["Tube2"] = GetRowStringValue(newRow, "tpc1");
            row["IsGroupHeader"] = false;
            row["IsOriginalError"] = IsOriginalError(newRow);
            row["IsNewSolution"] = true;

            // Compare chỉ lấy Length từ bảng đổi chiều dài hoặc File mới; Convert giữ cách lấy mẫu cũ.
            double? fileLength = GetRowDoubleValue(newRow, "dim");
            if (wireLengthChanges != null)
            {
                row["Length"] = ResolveCompareWireLength(circuitNo, fileLength, wireLengthChanges);
            }
            else
            {
                row["Length"] = technicalSample?.Length;
                CopyMissingValue(row, "Length", fileLength);
            }
            row["Strip1"] = technicalSample?.Strip1;
            row["Strip2"] = technicalSample?.Strip2;
            CopyMissingValue(row, "Strip1", GetRowDoubleValue(newRow, "fstrip"));
            CopyMissingValue(row, "Strip2", GetRowDoubleValue(newRow, "tstrip"));

            if (technicalSample != null)
            {
                CopyMissingValue(row, "Quantity", technicalSample.Quantity);
                CopyMissingValue(row, "BundleSize", technicalSample.BundleSize);
                CopyMissingValue(row, "T1Dir", technicalSample.T1Dir);
                CopyMissingValue(row, "T2Dir", technicalSample.T2Dir);
                CopyMissingValue(row, "T1No", technicalSample.T1No);
                CopyMissingValue(row, "T2No", technicalSample.T2No);
                CopyMissingValue(row, "CCH1", technicalSample.CCH1);
                CopyMissingValue(row, "CCW1", technicalSample.CCW1);
                CopyMissingValue(row, "ICH1", technicalSample.ICH1);
                CopyMissingValue(row, "ICW1", technicalSample.ICW1);
                CopyMissingValue(row, "CCH2", technicalSample.CCH2);
                CopyMissingValue(row, "CCW2", technicalSample.CCW2);
                CopyMissingValue(row, "ICH2", technicalSample.ICH2);
                CopyMissingValue(row, "ICW2", technicalSample.ICW2);
                CopyMissingValue(row, "Tape", technicalSample.Tape);
            }

            return row;
        }

        // Chọn Length theo Cir_no và OriginalLength; nếu không khớp thì giữ chiều dài File mới.
        private static double? ResolveCompareWireLength(
            string circuitNo,
            double? fileLength,
            IEnumerable<(string? CirNo, decimal OriginalLength, decimal ChangedLength)>? wireLengthChanges)
        {
            if (string.IsNullOrWhiteSpace(circuitNo) || !fileLength.HasValue)
            {
                return fileLength;
            }

            decimal parsedFileLength = Convert.ToDecimal(fileLength.Value, System.Globalization.CultureInfo.InvariantCulture);
            var circuitChanges = (wireLengthChanges ?? Enumerable.Empty<(string? CirNo, decimal OriginalLength, decimal ChangedLength)>())
                .Where(change => string.Equals(change.CirNo?.Trim(), circuitNo, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (circuitChanges.Count == 0)
            {
                return fileLength;
            }

            var matchedLengthChange = circuitChanges.FirstOrDefault(change =>
                change.OriginalLength == parsedFileLength);

            if (circuitChanges.Any(change => change.OriginalLength == parsedFileLength))
            {
                Console.WriteLine($"[Wire Length Change] cir_no='{circuitNo}', File Length={parsedFileLength}, OriginalLength={matchedLengthChange.OriginalLength}, dùng ChangedLength={matchedLengthChange.ChangedLength}.");
                return (double)matchedLengthChange.ChangedLength;
            }

            Console.WriteLine($"[Wire Length Change] cir_no='{circuitNo}' khớp nhưng OriginalLength không khớp File Length={parsedFileLength}; các OriginalLength trong DB=[{string.Join(", ", circuitChanges.Select(change => change.OriginalLength))}], dùng chiều dài File mới.");
            return fileLength;
        }

        // Chọn mẫu kỹ thuật độc lập với nhánh lớn nhất dùng để đặt tên dây mới.
        private static BOMCuttingListConvertCutting? FindClosestTechnicalSample(
            Dictionary<string, object> newRow,
            List<BOMCuttingListConvertCutting> cuttingList,
            string newBundleName,
            string? preferredTechnicalSuffix = null)
        {
            string circuitNo = NormalizeCircuitNo(GetRowStringValue(newRow, "cir_no"));
            if (string.IsNullOrWhiteSpace(circuitNo))
            {
                return null;
            }

            var circuitCandidates = cuttingList
                .Where(cutting => !IsBundleHeaderRow(cutting))
                .Where(cutting => string.Equals(ExtractCircuitNoFromSteps(cutting), circuitNo, StringComparison.OrdinalIgnoreCase))
                .ToList();

            string preferredSuffix = (preferredTechnicalSuffix ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(preferredSuffix))
            {
                var sameSuffixCandidates = circuitCandidates
                    .Where(cutting => TryExtractSuffixFromCutting(cutting, out string sampleSuffix)
                        && string.Equals(sampleSuffix, preferredSuffix, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                // Ưu tiên suffix trước điểm; chỉ fallback khi không có mẫu cùng mã đúng suffix.
                if (sameSuffixCandidates.Count > 0)
                {
                    circuitCandidates = sameSuffixCandidates;
                }
            }

            var candidates = circuitCandidates
                .Select(cutting => new
                {
                    Cutting = cutting,
                    DifferenceScore = GetTechnicalSampleDifferenceScore(newRow, cutting)
                })
                .ToList();

            if (candidates.Count == 0)
            {
                return null;
            }

            int minimumDifferenceScore = candidates.Min(candidate => candidate.DifferenceScore);
            var closestCandidates = candidates
                .Where(candidate => candidate.DifferenceScore == minimumDifferenceScore)
                .ToList();

            string targetWireType = GetTechnicalSampleWireType(newBundleName);
            var sameTypeCandidates = closestCandidates
                .Where(candidate => GetTechnicalSampleWireType(candidate.Cutting.Step1) == targetWireType)
                .ToList();

            // Chỉ ưu tiên cùng dạng dây sau khi đã chọn điểm thấp nhất.
            if (sameTypeCandidates.Count > 0)
            {
                closestCandidates = sameTypeCandidates;
            }

            var orderedCandidates = closestCandidates
                .OrderBy(candidate => candidate.Cutting.SortOrder)
                .ThenBy(candidate => candidate.Cutting.ID)
                .ToList();
            var selectedSample = orderedCandidates[0].Cutting;

            if (orderedCandidates.Count > 1)
            {
                string tiedIds = string.Join(", ", orderedCandidates.Select(candidate => candidate.Cutting.ID));
                Console.WriteLine($"[Chọn mẫu kỹ thuật] cir_no='{circuitNo}', dạng='{targetWireType}', điểm lệch={minimumDifferenceScore}, các ID đồng hạng=[{tiedIds}], chọn ID={selectedSample.ID} theo SortOrder rồi ID.");
            }

            return selectedSample;
        }

        // So đúng từng đầu trên 12 trường; thông số ép không tham gia chấm điểm.
        private static int GetTechnicalSampleDifferenceScore(
            Dictionary<string, object> newRow,
            BOMCuttingListConvertCutting sample)
        {
            var stringFields = new (string SourceColumn, string? SampleValue)[]
            {
                ("ftml", sample.Term1),
                ("ttml", sample.Term2),
                ("fpc", sample.SS1),
                ("tpc", sample.SS2),
                ("fpc1", sample.Tube1),
                ("tpc1", sample.Tube2),
                ("w_name", sample.Wire),
                ("color", sample.Color)
            };

            int differenceScore = 0;
            foreach (var field in stringFields)
            {
                string sourceValue = GetRowStringValue(newRow, field.SourceColumn);
                string sampleValue = (field.SampleValue ?? string.Empty).Trim();
                if (!string.Equals(sourceValue, sampleValue, StringComparison.OrdinalIgnoreCase))
                {
                    differenceScore++;
                }
            }

            if (!AreEqual(GetRowDoubleValue(newRow, "sq"), sample.Diameter))
            {
                differenceScore++;
            }

            if (!AreEqual(GetRowDoubleValue(newRow, "dim"), sample.Length))
            {
                differenceScore++;
            }

            if (!AreEqual(GetRowDoubleValue(newRow, "fstrip"), sample.Strip1))
            {
                differenceScore++;
            }

            if (!AreEqual(GetRowDoubleValue(newRow, "tstrip"), sample.Strip2))
            {
                differenceScore++;
            }

            return differenceScore;
        }

        private static string GetTechnicalSampleWireType(string? step1)
        {
            string normalizedStep1 = (step1 ?? string.Empty).Trim();
            if (normalizedStep1.StartsWith("SP", StringComparison.OrdinalIgnoreCase))
            {
                return "SP";
            }

            if (normalizedStep1.StartsWith("ST", StringComparison.OrdinalIgnoreCase))
            {
                return "ST";
            }

            return "Single";
        }

        private static bool IsCompleteTechnicalMatch(Dictionary<string, object> newRow, BOMCuttingListConvertCutting cutting)
        {
            return string.Equals(NormalizeCircuitNo(GetRowStringValue(newRow, "cir_no")), ExtractCircuitNoFromSteps(cutting), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "ftml"), cutting.Term1?.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "fpc"), cutting.SS1?.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "fpc1"), cutting.Tube1?.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "w_name"), cutting.Wire?.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "color"), cutting.Color?.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "ttml"), cutting.Term2?.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "tpc"), cutting.SS2?.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(GetRowStringValue(newRow, "tpc1"), cutting.Tube2?.Trim(), StringComparison.OrdinalIgnoreCase)
                && AreEqual(GetRowDoubleValue(newRow, "sq"), cutting.Diameter)
                && AreEqual(GetRowDoubleValue(newRow, "dim"), cutting.Length);
        }

        private static bool IsBundleChild(BOMCuttingListConvertCutting cutting)
        {
            return !string.IsNullOrWhiteSpace(cutting.Step1)
                && (cutting.Step1.StartsWith("SP", StringComparison.OrdinalIgnoreCase)
                    || cutting.Step1.StartsWith("ST", StringComparison.OrdinalIgnoreCase))
                && !string.IsNullOrWhiteSpace(cutting.Step2);
        }

        // Nhận diện dòng header của bộ SP/ST: Step1 có prefix SP/ST và Step2 rỗng (dòng cha đại diện của Bundle)
        private static bool IsBundleHeaderRow(BOMCuttingListConvertCutting cutting)
        {
            string step1 = (cutting.Step1 ?? string.Empty).Trim();
            string step2 = (cutting.Step2 ?? string.Empty).Trim();
            return (step1.StartsWith("SP", StringComparison.OrdinalIgnoreCase)
                    || step1.StartsWith("ST", StringComparison.OrdinalIgnoreCase))
                && string.IsNullOrEmpty(step2);
        }

        private static bool AreEqual(double? left, decimal? right)
        {
            if (!left.HasValue && !right.HasValue) return true;
            if (!left.HasValue || !right.HasValue) return false;
            return Math.Abs(left.Value - (double)right.Value) <= 0.0001;
        }

        private static bool IsOriginalError(Dictionary<string, object> row)
        {
            return !row.TryGetValue("IsOriginalError", out var value) || value is not bool boolValue || boolValue;
        }

        private static void CopyMissingValue(Dictionary<string, object?> target, string key, object? value)
        {
            if ((target.TryGetValue(key, out var current) && current != null && !string.IsNullOrWhiteSpace(current.ToString())) || value == null)
            {
                return;
            }

            target[key] = value;
        }

        private static int ExtractBundleNumber(string bundleName)
        {
            var match = System.Text.RegularExpressions.Regex.Match(bundleName ?? string.Empty, @"^(?:SP|ST)(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return match.Success && int.TryParse(match.Groups[1].Value, out int number) ? number : -1;
        }

        private static bool TryExtractBundleSuffix(string bundleName, out string suffix)
        {
            int dotIndex = bundleName.IndexOf('.');
            suffix = dotIndex >= 0 && dotIndex < bundleName.Length - 1 ? bundleName.Substring(dotIndex) : string.Empty;
            return !string.IsNullOrWhiteSpace(suffix);
        }

        private static bool TryExtractSuffixFromCutting(BOMCuttingListConvertCutting cutting, out string suffix)
        {
            string candidate = cutting.LeadNo ?? cutting.Step2 ?? cutting.Step1 ?? string.Empty;
            int dotIndex = candidate.IndexOf('.');
            suffix = dotIndex >= 0 && dotIndex < candidate.Length - 1 ? candidate.Substring(dotIndex) : string.Empty;
            return !string.IsNullOrWhiteSpace(suffix);
        }

        private static int ExtractBranchNumber(string value, string circuitNo)
        {
            if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(circuitNo))
            {
                return -1;
            }

            int dotIndex = value.IndexOf('.');
            string baseCode = dotIndex >= 0 ? value.Substring(0, dotIndex).Trim() : value.Trim();

            // Nếu sợi mẫu là dây gốc không có số nhánh (ví dụ 'ER106.J170.ENG' -> baseCode='ER106')
            // thì xem đây là nhánh gốc 0, dây phái sinh mới tiếp theo sẽ được gán là -01
            if (string.Equals(baseCode, circuitNo, StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }

            // Nếu sợi mẫu đã có số nhánh theo định dạng 'CIR-XX' (ví dụ 'ER106-01' -> 1)
            string prefix = circuitNo + "-";
            if (baseCode.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                string branchText = baseCode.Substring(prefix.Length).Trim();
                return int.TryParse(branchText, out int branchNumber) ? branchNumber : -1;
            }

            return -1;
        }

        // Tạo dòng rỗng với các cột kỹ thuật để hiển thị ô trống trên Bảng Phương Án Xử Lý
        private static Dictionary<string, object?> CreateEmptySolutionRow()
        {
            return new Dictionary<string, object?>
            {
                ["1st_Step"] = null,
                ["2nd_Step"] = null,
                ["3rd_Step"] = null,
                ["4th_Step"] = null,
                ["Quantity"] = null,
                ["BundleSize"] = null,
                ["LeadNo"] = null,
                ["Term1"] = null,
                ["SS1"] = null,
                ["Tube1"] = null,
                ["Wire"] = null,
                ["Diameter"] = null,
                ["Color"] = null,
                ["Length"] = null,
                ["Term2"] = null,
                ["SS2"] = null,
                ["Tube2"] = null
            };
        }

        // Helper trích xuất mã mạch con từ các Step hoặc LeadNo (quét ngược từ Step4 -> Step3 -> Step2 -> LeadNo).
        // Sau khi cắt trước dấu chấm, chuẩn hóa bằng NormalizeCircuitNo (cắt số nhánh từ đuôi lên nếu có).
        // Ví dụ: 'ZHL1-06.J170.ENG' -> 'ZHL1', 'LB63--02.J170.ENG' -> 'LB63-', 'LB63-.J170.ENG' -> 'LB63-'.
        private static string ExtractCircuitNoFromSteps(BOMCuttingListConvertCutting cutting)
        {
            string[] steps = new[] { cutting.Step4, cutting.Step3, cutting.Step2, cutting.LeadNo };

            foreach (var step in steps)
            {
                if (!string.IsNullOrWhiteSpace(step))
                {
                    string trimmed = step.Trim();
                    int dotIndex = trimmed.IndexOf('.');
                    string circuitNoCandidate = dotIndex > 0
                        ? trimmed.Substring(0, dotIndex).Trim()
                        : trimmed;

                    return NormalizeCircuitNo(circuitNoCandidate);
                }
            }

            return string.Empty;
        }

        // Chuẩn hóa mã mạch ở cả File mới và Data Source để hai bên dùng cùng một quy tắc so khớp.
        // Quét ngược từ đuôi lên: chỉ cắt bỏ số nhánh khi sau dấu '-' cuối cùng hoàn toàn là chữ số.
        // Bảo toàn nguyên vẹn mã mạch gốc nếu kết thúc bằng dấu '-' (ví dụ 'LB63-' khác với 'LB63').
        private static string NormalizeCircuitNo(string? circuitNo)
        {
            if (string.IsNullOrWhiteSpace(circuitNo))
            {
                return string.Empty;
            }

            string normalizedCircuitNo = circuitNo.Trim();
            int lastHyphenIndex = normalizedCircuitNo.LastIndexOf('-');
            if (lastHyphenIndex > 0 && lastHyphenIndex < normalizedCircuitNo.Length - 1)
            {
                string branchPart = normalizedCircuitNo.Substring(lastHyphenIndex + 1).Trim();
                if (int.TryParse(branchPart, out _) && branchPart.All(char.IsDigit))
                {
                    normalizedCircuitNo = normalizedCircuitNo.Substring(0, lastHyphenIndex).Trim();
                }
            }

            return normalizedCircuitNo;
        }

        // Helper trích xuất chuỗi an toàn từ Dictionary
        private static string GetRowStringValue(Dictionary<string, object> row, string key)
        {
            if (row.TryGetValue(key, out var val) && val != null)
            {
                return val.ToString()?.Trim() ?? string.Empty;
            }
            return string.Empty;
        }

        private static bool AreDistinctPairsEqual(string firstLeft, string secondLeft, string firstRight, string secondRight)
        {
            var leftValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                firstLeft.Trim(),
                secondLeft.Trim()
            };
            var rightValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                firstRight.Trim(),
                secondRight.Trim()
            };

            return leftValues.SetEquals(rightValues);
        }

        // Cấu trúc đại diện cho một cụm/bộ dây SP hoặc ST trong Data Source
        private class DataSourceBundle
        {
            public string Step1Key { get; set; } = string.Empty;
            public BOMCuttingListConvertCutting ParentRow { get; set; } = null!;
            public List<BOMCuttingListConvertCutting> ChildRows { get; set; } = new List<BOMCuttingListConvertCutting>();
                public HashSet<string> DistinctTerminals { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                public HashSet<string> DistinctTubes { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                public HashSet<string> DistinctSS { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        // Lưu một bundle đã khớp cùng thứ tự sợi con tương ứng với File mới.
        private class MatchedBundleCandidate
        {
            public DataSourceBundle Bundle { get; set; } = null!;
            public List<BOMCuttingListConvertCutting> MatchedChildOrder { get; set; } = new List<BOMCuttingListConvertCutting>();
        }

        // Xây dựng danh sách các Bundle (SP/ST) từ dữ liệu Data Source
        private static List<DataSourceBundle> BuildDataSourceBundles(List<BOMCuttingListConvertCutting> cuttingList)
        {
            var bundleList = new List<DataSourceBundle>();
            var bundleMap = new Dictionary<string, DataSourceBundle>(StringComparer.OrdinalIgnoreCase);

            foreach (var cutting in cuttingList)
            {
                string step1 = (cutting.Step1 ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(step1))
                {
                    continue;
                }

                // Nhận diện nhóm SP hoặc ST qua tiền tố Step1
                bool isSp = step1.StartsWith("SP", StringComparison.OrdinalIgnoreCase);
                bool isSt = step1.StartsWith("ST", StringComparison.OrdinalIgnoreCase);

                if (!isSp && !isSt)
                {
                    continue;
                }

                if (!bundleMap.TryGetValue(step1, out var bundle))
                {
                    bundle = new DataSourceBundle
                    {
                        Step1Key = step1
                    };
                    bundleMap[step1] = bundle;
                    bundleList.Add(bundle);
                }

                // Phân biệt Dòng Cha đại diện (Step2 rỗng) và Dòng Con chi tiết (Step2 có dữ liệu)
                string step2 = (cutting.Step2 ?? string.Empty).Trim();
                bool isParentRow = string.IsNullOrEmpty(step2);

                if (isParentRow)
                {
                    bundle.ParentRow = cutting;
                }
                else
                {
                    bundle.ChildRows.Add(cutting);

                    // Gom Distinct Terminals từ các dòng con
                    string term1 = (cutting.Term1 ?? string.Empty).Trim();
                    string term2 = (cutting.Term2 ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(term1)) bundle.DistinctTerminals.Add(term1);
                    if (!string.IsNullOrEmpty(term2)) bundle.DistinctTerminals.Add(term2);

                    // Gom Distinct Tubes từ các dòng con
                    string tube1 = (cutting.Tube1 ?? string.Empty).Trim();
                    string tube2 = (cutting.Tube2 ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(tube1)) bundle.DistinctTubes.Add(tube1);
                    if (!string.IsNullOrEmpty(tube2)) bundle.DistinctTubes.Add(tube2);

                    // Gom SS1 và SS2 thành một tập distinct để so khớp theo toàn bộ Bundle.
                    string ss1 = (cutting.SS1 ?? string.Empty).Trim();
                    string ss2 = (cutting.SS2 ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(ss1)) bundle.DistinctSS.Add(ss1);
                    if (!string.IsNullOrEmpty(ss2)) bundle.DistinctSS.Add(ss2);
                }
            }

            // Đảm bảo mỗi Bundle đều có ParentRow hợp lệ (nếu không có dòng Step2 rỗng thì lấy dòng đầu tiên)
            foreach (var bundle in bundleList)
            {
                if (bundle.ParentRow == null && bundle.ChildRows.Count > 0)
                {
                    bundle.ParentRow = bundle.ChildRows[0];
                }
            }

            return bundleList;
        }

        // Helper trích xuất danh sách Bundle ứng viên khớp 100% (5 tiêu chí: số sợi con, Terminals, Tubes, SS/Seal, và từng sợi con)
        private static List<MatchedBundleCandidate> FindMatchingBundleCandidates(
            List<Dictionary<string, object>> bundleChildRows,
            List<DataSourceBundle> dataSourceBundles,
            HashSet<string> matchedBundleStep1Set)
        {
            var matchedBundleCandidates = new List<MatchedBundleCandidate>();

            if (bundleChildRows.Count == 0 || dataSourceBundles.Count == 0)
            {
                return matchedBundleCandidates;
            }

            // 1. Gom Distinct Terminals, Tubes, SS của cụm File Mới
            var newBundleDistinctTerms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var newBundleDistinctTubes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var newBundleDistinctSS = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var cRow in bundleChildRows)
            {
                string ftml = GetRowStringValue(cRow, "ftml");
                string ttml = GetRowStringValue(cRow, "ttml");
                if (!string.IsNullOrEmpty(ftml)) newBundleDistinctTerms.Add(ftml);
                if (!string.IsNullOrEmpty(ttml)) newBundleDistinctTerms.Add(ttml);

                string fpc1 = GetRowStringValue(cRow, "fpc1");
                string tpc1 = GetRowStringValue(cRow, "tpc1");
                if (!string.IsNullOrEmpty(fpc1)) newBundleDistinctTubes.Add(fpc1);
                if (!string.IsNullOrEmpty(tpc1)) newBundleDistinctTubes.Add(tpc1);

                string ss1 = GetRowStringValue(cRow, "fpc");
                string ss2 = GetRowStringValue(cRow, "tpc");
                if (!string.IsNullOrEmpty(ss1)) newBundleDistinctSS.Add(ss1);
                if (!string.IsNullOrEmpty(ss2)) newBundleDistinctSS.Add(ss2);
            }

            // 2. Tìm kiếm trong dataSourceBundles
            foreach (var bundle in dataSourceBundles)
            {
                // Tránh dùng lại bundle đã được ghép cho nhóm lỗi khác
                if (matchedBundleStep1Set.Contains(bundle.Step1Key))
                {
                    continue;
                }

                // Tiêu chí 1: Số lượng sợi con phải bằng nhau
                if (bundle.ChildRows.Count != bundleChildRows.Count)
                {
                    continue;
                }

                // Tiêu chí 2: Distinct Terminals phải khớp 100%
                if (!bundle.DistinctTerminals.SetEquals(newBundleDistinctTerms))
                {
                    continue;
                }

                // Tiêu chí 3: Distinct Tubes phải khớp 100%
                if (!bundle.DistinctTubes.SetEquals(newBundleDistinctTubes))
                {
                    continue;
                }

                // Tiêu chí 4: Tập SS1 và SS2 phải khớp 100% theo cả Bundle
                if (!bundle.DistinctSS.SetEquals(newBundleDistinctSS))
                {
                    continue;
                }

                // Tiêu chí 5: Khớp chi tiết từng sợi con (cir_no + Wire + color + sq + dim)
                var availableDsChildren = new List<BOMCuttingListConvertCutting>(bundle.ChildRows);
                var currentMatchedOrder = new List<BOMCuttingListConvertCutting>();
                bool isAllChildrenMatched = true;

                foreach (var newChild in bundleChildRows)
                {
                    string newCirNo = NormalizeCircuitNo(GetRowStringValue(newChild, "cir_no"));
                    string newColor = GetRowStringValue(newChild, "color");
                    string newWire = GetRowStringValue(newChild, "w_name");
                    double? newSq = GetRowDoubleValue(newChild, "sq");
                    double? newDim = GetRowDoubleValue(newChild, "dim");

                    BOMCuttingListConvertCutting? matchedChild = null;
                    foreach (var dsChild in availableDsChildren)
                    {
                        // A. cir_no = mã mạch đã chuẩn hóa từ Step cuối
                        string dsCirNo = ExtractCircuitNoFromSteps(dsChild);
                        if (!string.Equals(dsCirNo, newCirNo, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        // B. color = Color
                        string dsColor = (dsChild.Color ?? string.Empty).Trim();
                        if (!string.Equals(dsColor, newColor, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        // B.1. Wire = w_name, so sánh riêng từng sợi con.
                        string dsWire = (dsChild.Wire ?? string.Empty).Trim();
                        if (!string.Equals(dsWire, newWire, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        // C. sq = Diameter
                        if (newSq.HasValue || dsChild.Diameter.HasValue)
                        {
                            if (!newSq.HasValue || !dsChild.Diameter.HasValue || Math.Abs(newSq.Value - (double)dsChild.Diameter.Value) > 0.0001)
                            {
                                continue;
                            }
                        }

                        // D. dim = Length
                        if (newDim.HasValue || dsChild.Length.HasValue)
                        {
                            if (!newDim.HasValue || !dsChild.Length.HasValue || Math.Abs(newDim.Value - (double)dsChild.Length.Value) > 0.0001)
                            {
                                continue;
                            }
                        }

                        matchedChild = dsChild;
                        break;
                    }

                    if (matchedChild != null)
                    {
                        availableDsChildren.Remove(matchedChild);
                        currentMatchedOrder.Add(matchedChild);
                    }
                    else
                    {
                        isAllChildrenMatched = false;
                        break;
                    }
                }

                if (isAllChildrenMatched)
                {
                    matchedBundleCandidates.Add(new MatchedBundleCandidate
                    {
                        Bundle = bundle,
                        MatchedChildOrder = currentMatchedOrder
                    });
                }
            }

            return matchedBundleCandidates;
        }

        // Helper trích xuất danh sách dây đơn ứng viên khớp toàn bộ tiêu chí kỹ thuật
        private static List<BOMCuttingListConvertCutting> FindMatchingSingleWireCandidates(
            Dictionary<string, object> newRow,
            List<BOMCuttingListConvertCutting> cuttingList)
        {
            var matchedSingleCandidates = new List<BOMCuttingListConvertCutting>();

            if (cuttingList == null || cuttingList.Count == 0)
            {
                return matchedSingleCandidates;
            }

            string ftmlSingle = GetRowStringValue(newRow, "ftml");
            string ttmlSingle = GetRowStringValue(newRow, "ttml");
            string colorSingle = GetRowStringValue(newRow, "color");
            string wireSingle = GetRowStringValue(newRow, "w_name");
            string ss1Single = GetRowStringValue(newRow, "fpc");
            string ss2Single = GetRowStringValue(newRow, "tpc");
            string fpc1Single = GetRowStringValue(newRow, "fpc1");
            string tpc1Single = GetRowStringValue(newRow, "tpc1");
            double? sqSingle = GetRowDoubleValue(newRow, "sq");
            double? dimSingle = GetRowDoubleValue(newRow, "dim");

            foreach (var cutting in cuttingList)
            {
                // Dây đơn chỉ so khớp với các dòng dây đơn trong Data Source (không phải SP hoặc ST)
                string step1 = (cutting.Step1 ?? string.Empty).Trim();
                if (step1.StartsWith("SP", StringComparison.OrdinalIgnoreCase) || step1.StartsWith("ST", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Terminal: so sánh tập giá trị của hai đầu, không phụ thuộc chiều dây.
                string term1 = (cutting.Term1 ?? string.Empty).Trim();
                string term2 = (cutting.Term2 ?? string.Empty).Trim();
                if (!AreDistinctPairsEqual(ftmlSingle, ttmlSingle, term1, term2))
                {
                    continue;
                }

                // Seal: so sánh tập giá trị của hai đầu, không phụ thuộc chiều dây.
                string ss1 = (cutting.SS1 ?? string.Empty).Trim();
                string ss2 = (cutting.SS2 ?? string.Empty).Trim();
                if (!AreDistinctPairsEqual(ss1Single, ss2Single, ss1, ss2))
                {
                    continue;
                }

                // 3. Wire = w_name
                string wire = (cutting.Wire ?? string.Empty).Trim();
                if (!string.Equals(wire, wireSingle, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // 5. color = Color
                string cuttingColor = (cutting.Color ?? string.Empty).Trim();
                if (!string.Equals(cuttingColor, colorSingle, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Tube: so sánh tập giá trị của hai đầu, không phụ thuộc chiều dây.
                string tube1 = (cutting.Tube1 ?? string.Empty).Trim();
                string tube2 = (cutting.Tube2 ?? string.Empty).Trim();
                if (!AreDistinctPairsEqual(fpc1Single, tpc1Single, tube1, tube2))
                {
                    continue;
                }

                // 8. sq = Diameter
                if (sqSingle.HasValue || cutting.Diameter.HasValue)
                {
                    if (!sqSingle.HasValue || !cutting.Diameter.HasValue || Math.Abs(sqSingle.Value - (double)cutting.Diameter.Value) > 0.0001)
                    {
                        continue;
                    }
                }

                // 9. dim = Length
                if (dimSingle.HasValue || cutting.Length.HasValue)
                {
                    if (!dimSingle.HasValue || !cutting.Length.HasValue || Math.Abs(dimSingle.Value - (double)cutting.Length.Value) > 0.0001)
                    {
                        continue;
                    }
                }

                matchedSingleCandidates.Add(cutting);
            }

            return matchedSingleCandidates;
        }

        // Helper trích xuất số double an toàn từ Dictionary
        private static double? GetRowDoubleValue(Dictionary<string, object> row, string key)
        {
            if (row.TryGetValue(key, out var val) && val != null)
            {
                if (double.TryParse(val.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedVal))
                {
                    return parsedVal;
                }
            }
            return null;
        }

        // Xếp hai đầu terminal theo các nút nối của toàn bộ bundle SP.
        // Hàm độc lập với tab gọi để có thể tái sử dụng trong Compare về sau.
        public static List<(string? Term1, string? Term2, bool HasJoint, bool IsSwapped)> ResolveSpJointTerminalLayout(
            List<Dictionary<string, object>> bundleChildRows)
        {
            var nodeOrder = new List<string>();
            var terminalCodeByNode = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var connectedNodes = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            var anchorByNode = new Dictionary<string, (bool IsTerm1, int Order)>(StringComparer.OrdinalIgnoreCase);
            var rowNodes = new List<(string? LeftNode, string? RightNode, string LeftTerminal, string RightTerminal, bool HasJoint)>();
            int anchorOrder = 0;

            foreach (var row in bundleChildRows)
            {
                string leftTerminal = GetRowStringValue(row, "ftml");
                string rightTerminal = GetRowStringValue(row, "ttml");
                string leftJointCode = GetRowStringValue(row, "jtml_l");
                string rightJointCode = GetRowStringValue(row, "jtml_r");
                string? leftNode = NormalizeSpJointNodeId(GetRowStringValue(row, "jno_l"));
                string? rightNode = NormalizeSpJointNodeId(GetRowStringValue(row, "jno_r"));

                foreach (var joint in new[] { (Node: leftNode, Code: leftJointCode), (Node: rightNode, Code: rightJointCode) })
                {
                    if (string.IsNullOrWhiteSpace(joint.Node))
                    {
                        continue;
                    }

                    if (!connectedNodes.ContainsKey(joint.Node))
                    {
                        connectedNodes[joint.Node] = new List<string>();
                        nodeOrder.Add(joint.Node);
                    }

                    if (!string.IsNullOrWhiteSpace(joint.Code))
                    {
                        if (terminalCodeByNode.TryGetValue(joint.Node, out string? existingCode)
                            && !string.Equals(existingCode, joint.Code, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                $"Bundle SP có nút nối [{joint.Node}] khai báo nhiều mã Joint Terminal: [{existingCode}] và [{joint.Code}].");
                        }

                        terminalCodeByNode[joint.Node] = joint.Code;
                    }
                }

                if (!string.IsNullOrWhiteSpace(leftNode)
                    && !string.IsNullOrWhiteSpace(rightNode)
                    && !string.Equals(leftNode, rightNode, StringComparison.OrdinalIgnoreCase))
                {
                    connectedNodes[leftNode].Add(rightNode);
                    connectedNodes[rightNode].Add(leftNode);
                }

                if (!string.IsNullOrWhiteSpace(leftNode)
                    && !string.IsNullOrWhiteSpace(leftJointCode)
                    && string.Equals(leftTerminal, leftJointCode, StringComparison.OrdinalIgnoreCase)
                    && !anchorByNode.ContainsKey(leftNode))
                {
                    anchorByNode[leftNode] = (true, anchorOrder);
                }
                anchorOrder++;

                if (!string.IsNullOrWhiteSpace(rightNode)
                    && !string.IsNullOrWhiteSpace(rightJointCode)
                    && string.Equals(rightTerminal, rightJointCode, StringComparison.OrdinalIgnoreCase)
                    && !anchorByNode.ContainsKey(rightNode))
                {
                    anchorByNode[rightNode] = (false, anchorOrder);
                }
                anchorOrder++;

                rowNodes.Add((leftNode, rightNode, leftTerminal, rightTerminal,
                    !string.IsNullOrWhiteSpace(leftNode) || !string.IsNullOrWhiteSpace(rightNode)));
            }

            var sideByNode = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (string firstNode in nodeOrder)
            {
                if (sideByNode.ContainsKey(firstNode))
                {
                    continue;
                }

                var component = new List<string>();
                var componentSearch = new Queue<string>();
                var componentNodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { firstNode };
                componentSearch.Enqueue(firstNode);
                while (componentSearch.Count > 0)
                {
                    string currentNode = componentSearch.Dequeue();
                    component.Add(currentNode);
                    foreach (string connectedNode in connectedNodes[currentNode])
                    {
                        if (componentNodes.Add(connectedNode))
                        {
                            componentSearch.Enqueue(connectedNode);
                        }
                    }
                }

                string rootNode = component[0];
                bool rootIsTerm1 = true;
                var anchoredNode = component
                    .Where(node => anchorByNode.ContainsKey(node))
                    .OrderBy(node => anchorByNode[node].Order)
                    .FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(anchoredNode))
                {
                    rootNode = anchoredNode;
                    rootIsTerm1 = anchorByNode[rootNode].IsTerm1;
                }

                var sideSearch = new Queue<string>();
                sideByNode[rootNode] = rootIsTerm1;
                sideSearch.Enqueue(rootNode);
                while (sideSearch.Count > 0)
                {
                    string currentNode = sideSearch.Dequeue();
                    bool connectedSideIsTerm1 = !sideByNode[currentNode];
                    foreach (string connectedNode in connectedNodes[currentNode])
                    {
                        if (sideByNode.TryGetValue(connectedNode, out bool assignedSide))
                        {
                            if (assignedSide != connectedSideIsTerm1)
                            {
                                throw new InvalidOperationException(
                                    $"Bundle SP có xung đột khi xếp phía Joint Terminal tại các nút nối [{currentNode}] và [{connectedNode}].");
                            }
                            continue;
                        }

                        sideByNode[connectedNode] = connectedSideIsTerm1;
                        sideSearch.Enqueue(connectedNode);
                    }
                }
            }

            var terminalLayout = new List<(string? Term1, string? Term2, bool HasJoint, bool IsSwapped)>();
            foreach (var row in rowNodes)
            {
                string leftTerminal = row.LeftTerminal;
                string rightTerminal = row.RightTerminal;
                if (!string.IsNullOrWhiteSpace(row.LeftNode)
                    && terminalCodeByNode.TryGetValue(row.LeftNode, out string? leftJointCode)
                    && string.IsNullOrWhiteSpace(leftTerminal))
                {
                    leftTerminal = leftJointCode;
                }
                if (!string.IsNullOrWhiteSpace(row.RightNode)
                    && terminalCodeByNode.TryGetValue(row.RightNode, out string? rightJointCode)
                    && string.IsNullOrWhiteSpace(rightTerminal))
                {
                    rightTerminal = rightJointCode;
                }

                string? term1;
                string? term2;
                bool isSwapped = false;
                if (!string.IsNullOrWhiteSpace(row.LeftNode)
                    && !string.IsNullOrWhiteSpace(row.RightNode)
                    && !string.Equals(row.LeftNode, row.RightNode, StringComparison.OrdinalIgnoreCase))
                {
                    bool leftNodeIsTerm1 = sideByNode[row.LeftNode];
                    term1 = leftNodeIsTerm1 ? leftTerminal : rightTerminal;
                    term2 = leftNodeIsTerm1 ? rightTerminal : leftTerminal;
                    isSwapped = !leftNodeIsTerm1;
                }
                else if (!string.IsNullOrWhiteSpace(row.LeftNode))
                {
                    bool leftNodeIsTerm1 = sideByNode[row.LeftNode];
                    term1 = leftNodeIsTerm1 ? leftTerminal : rightTerminal;
                    term2 = leftNodeIsTerm1 ? rightTerminal : leftTerminal;
                    isSwapped = !leftNodeIsTerm1;
                }
                else if (!string.IsNullOrWhiteSpace(row.RightNode))
                {
                    bool rightNodeIsTerm1 = sideByNode[row.RightNode];
                    term1 = rightNodeIsTerm1 ? rightTerminal : leftTerminal;
                    term2 = rightNodeIsTerm1 ? leftTerminal : rightTerminal;
                    isSwapped = rightNodeIsTerm1;
                }
                else
                {
                    term1 = leftTerminal;
                    term2 = rightTerminal;
                }

                terminalLayout.Add((term1, term2, row.HasJoint, isSwapped));
            }

            return terminalLayout;
        }

        // Xác định A/B theo mốc đầu tiên của từng số mối trong bundle, rồi đặt hướng theo phía sau khi swap.
        public static List<(string? T1Dir, string? T2Dir)> ResolveSpJointDirections(
            List<Dictionary<string, object>> bundleChildRows,
            List<(string? Term1, string? Term2, bool HasJoint, bool IsSwapped)> terminalLayout)
        {
            if (bundleChildRows.Count != terminalLayout.Count)
            {
                throw new ArgumentException("Số dòng nguồn và kết quả xếp terminal của bundle SP không khớp.");
            }

            var anchorSideByNode = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in bundleChildRows)
            {
                string? leftNode = NormalizeSpJointNodeId(GetRowStringValue(row, "jno_l"));
                string? rightNode = NormalizeSpJointNodeId(GetRowStringValue(row, "jno_r"));

                if (!string.IsNullOrWhiteSpace(leftNode))
                {
                    anchorSideByNode.TryAdd(leftNode, true);
                }
                if (!string.IsNullOrWhiteSpace(rightNode))
                {
                    anchorSideByNode.TryAdd(rightNode, false);
                }
            }

            var directions = new List<(string? T1Dir, string? T2Dir)>();
            for (int rowIndex = 0; rowIndex < bundleChildRows.Count; rowIndex++)
            {
                var row = bundleChildRows[rowIndex];
                string? leftNode = NormalizeSpJointNodeId(GetRowStringValue(row, "jno_l"));
                string? rightNode = NormalizeSpJointNodeId(GetRowStringValue(row, "jno_r"));
                string? leftDirection = null;
                string? rightDirection = null;

                if (!string.IsNullOrWhiteSpace(leftNode)
                    && anchorSideByNode.TryGetValue(leftNode, out bool anchorIsLeft))
                {
                    leftDirection = anchorIsLeft ? "A" : "B";
                }
                if (!string.IsNullOrWhiteSpace(rightNode)
                    && anchorSideByNode.TryGetValue(rightNode, out bool rightAnchorIsLeft))
                {
                    rightDirection = rightAnchorIsLeft ? "B" : "A";
                }

                bool isSwapped = terminalLayout[rowIndex].IsSwapped;
                string? t1Direction = isSwapped ? rightDirection : leftDirection;
                string? t2Direction = isSwapped ? leftDirection : rightDirection;
                directions.Add((t1Direction, t2Direction));
            }

            return directions;
        }

        private static void ApplySpJointTerminalLayout(
            Dictionary<string, object?> solutionRow,
            (string? Term1, string? Term2, bool HasJoint, bool IsSwapped) terminalLayout)
        {
            if (!terminalLayout.HasJoint)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(terminalLayout.Term1))
            {
                solutionRow["Term1"] = terminalLayout.Term1;
            }
            if (!string.IsNullOrWhiteSpace(terminalLayout.Term2))
            {
                solutionRow["Term2"] = terminalLayout.Term2;
            }

            if (terminalLayout.IsSwapped)
            {
                (solutionRow["SS1"], solutionRow["SS2"]) = (solutionRow["SS2"], solutionRow["SS1"]);
                (solutionRow["Tube1"], solutionRow["Tube2"]) = (solutionRow["Tube2"], solutionRow["Tube1"]);
            }
        }

        private static string? NormalizeSpJointNodeId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            string nodeId = value.Trim();
            if (decimal.TryParse(nodeId, System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out decimal numericNodeId))
            {
                if (numericNodeId == 0)
                {
                    return null;
                }

                return numericNodeId.ToString("0.################", System.Globalization.CultureInfo.InvariantCulture);
            }

            return nodeId;
        }

        // =========================================================================
        // Helper giải mã hướng (Direction) dùng chung cho bộ SP
        // Quy tắc:
        // - Áp dụng riêng cho bộ SP (groupKey bắt đầu bằng "SP")
        // - j_sym1 -> map sang T2Dir
        // - j_sym2 -> map sang T1Dir
        // - Nếu gặp Nhóm A -> gán A, cập nhật lastKnownDirection = "A"
        // - Nếu gặp Nhóm B -> gán B, cập nhật lastKnownDirection = "B"
        // - Nếu gặp Nhóm Both (như ◁-▷) -> kế thừa hướng gần nhất trong cụm SP (nếu chưa có thì fallback "A")
        // =========================================================================
        public static (string? T1Dir, string? T2Dir) ResolveSpRowDirections(
            string? jSym1,
            string? jSym2,
            Dictionary<string, string> directionMap,
            ref string lastKnownDirection)
        {
            // j_sym2 map vào T1Dir
            string? t1Dir = ResolveSingleDirection(jSym2, directionMap, ref lastKnownDirection);

            // j_sym1 map vào T2Dir
            string? t2Dir = ResolveSingleDirection(jSym1, directionMap, ref lastKnownDirection);

            return (t1Dir, t2Dir);
        }

        private static string? ResolveSingleDirection(
            string? rawSymbol,
            Dictionary<string, string> directionMap,
            ref string lastKnownDirection)
        {
            if (string.IsNullOrWhiteSpace(rawSymbol))
            {
                return null;
            }

            string cleanSymbol = rawSymbol.Trim();

            // 1. Tra cứu trực tiếp (trường hợp file có sẵn ký hiệu Unicode chuẩn)
            if (directionMap.TryGetValue(cleanSymbol, out string? groupName) && !string.IsNullOrWhiteSpace(groupName))
            {
                return ApplyDirectionGroup(groupName, ref lastKnownDirection);
            }

            // 2. Tự động giải mã chuỗi bị lỗi encoding (Latin-1 / Windows-1252 -> EUC-KR CP949 của Hàn Quốc)
            string decodedSymbol = DecodeMojibakeSymbol(cleanSymbol);
            if (!string.IsNullOrEmpty(decodedSymbol) && !string.Equals(decodedSymbol, cleanSymbol, StringComparison.Ordinal))
            {
                if (directionMap.TryGetValue(decodedSymbol, out string? decodedGroupName) && !string.IsNullOrWhiteSpace(decodedGroupName))
                {
                    return ApplyDirectionGroup(decodedGroupName, ref lastKnownDirection);
                }
            }

            return null;
        }

        // Tự động khôi phục chuỗi bị lệch mã font Hàn Quốc sang ký hiệu Unicode chuẩn
        private static string DecodeMojibakeSymbol(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            try
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                // Lấy mảng byte gốc theo Latin-1 (ISO-8859-1 / Windows-1252)
                byte[] rawBytes = System.Text.Encoding.GetEncoding("iso-8859-1").GetBytes(raw);

                // Giải mã theo EUC-KR (CP949) chuẩn font Hàn Quốc
                string decoded = System.Text.Encoding.GetEncoding(949).GetString(rawBytes).Trim();
                return decoded;
            }
            catch
            {
                return raw;
            }
        }

        private static string? ApplyDirectionGroup(string groupName, ref string lastKnownDirection)
        {
            string normalizedGroup = groupName.Trim().ToUpperInvariant();
            if (normalizedGroup == "A")
            {
                lastKnownDirection = "A";
                return "A";
            }
            else if (normalizedGroup == "B")
            {
                lastKnownDirection = "B";
                return "B";
            }
            else if (normalizedGroup == "BOTH" || normalizedGroup == "AB" || normalizedGroup == "ALL")
            {
                // Kế thừa hướng gần nhất của cụm SP, nếu chưa có thì mặc định là A
                string resolved = string.IsNullOrEmpty(lastKnownDirection) ? "A" : lastKnownDirection;
                lastKnownDirection = resolved;
                return resolved;
            }

            return null;
        }
    }
}
