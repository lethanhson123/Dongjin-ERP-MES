namespace Service.Implement
{
    public class BOMCuttingListConvertFileService : BaseService<BOMCuttingListConvertFile, IBOMCuttingListConvertFileRepository>
    , IBOMCuttingListConvertFileService
    {
        private const string ConvertFolderName = "BOMCuttingListConvert";
        private const int MaxSuggestionWireDelta = 30;

        private readonly IBOMCuttingListConvertFileRepository _BOMCuttingListConvertFileRepository;
        private readonly IBOMCuttingListConvertCarModelRepository _BOMCuttingListConvertCarModelRepository;
        private readonly IBOMCuttingListConvertL1Repository _BOMCuttingListConvertL1Repository;
        private readonly IBOMCuttingListConvertCuttingL1DetailRepository _BOMCuttingListConvertCuttingL1DetailRepository;
        private readonly IBOMCuttingListConvertCuttingRepository _BOMCuttingListConvertCuttingRepository;
        private readonly IBOMCuttingListConvertCuttingService _BOMCuttingListConvertCuttingService;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public BOMCuttingListConvertFileService(IBOMCuttingListConvertFileRepository BOMCuttingListConvertFileRepository
            , IBOMCuttingListConvertCarModelRepository BOMCuttingListConvertCarModelRepository
            , IBOMCuttingListConvertL1Repository BOMCuttingListConvertL1Repository
            , IBOMCuttingListConvertCuttingL1DetailRepository BOMCuttingListConvertCuttingL1DetailRepository
            , IBOMCuttingListConvertCuttingRepository BOMCuttingListConvertCuttingRepository
            , IBOMCuttingListConvertCuttingService BOMCuttingListConvertCuttingService
            , IWebHostEnvironment WebHostEnvironment
            ) : base(BOMCuttingListConvertFileRepository)
        {
            _BOMCuttingListConvertFileRepository = BOMCuttingListConvertFileRepository;
            _BOMCuttingListConvertCarModelRepository = BOMCuttingListConvertCarModelRepository;
            _BOMCuttingListConvertL1Repository = BOMCuttingListConvertL1Repository;
            _BOMCuttingListConvertCuttingL1DetailRepository = BOMCuttingListConvertCuttingL1DetailRepository;
            _BOMCuttingListConvertCuttingRepository = BOMCuttingListConvertCuttingRepository;
            _BOMCuttingListConvertCuttingService = BOMCuttingListConvertCuttingService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        public virtual async Task<BaseResult<BOMCuttingListConvertFile>> ExportToExcelAsync(BaseParameter<BOMCuttingListConvertFile> BaseParameter)
        {
            var result = new BaseResult<BOMCuttingListConvertFile>();
            if (BaseParameter == null || BaseParameter.ID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Missing original file ID for conversion.";
                return result;
            }

            var OriginalFile = await _BOMCuttingListConvertFileRepository.GetByIDAsync(BaseParameter.ID);
            if (OriginalFile == null)
            {
                result.StatusCode = 400;
                result.Message = "Original file not found for conversion.";
                return result;
            }

            string PhysicalPathOpen = GetPhysicalPathByUrl(OriginalFile.FileName);
            if (!System.IO.File.Exists(PhysicalPathOpen))
            {
                result.StatusCode = 400;
                result.Message = "Original file does not exist on the server (it may have been deleted).";
                return result;
            }

            string FolderPathConvert = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download!, ConvertFolderName);
            if (!System.IO.Directory.Exists(FolderPathConvert))
            {
                System.IO.Directory.CreateDirectory(FolderPathConvert);
            }
            string FileNameConvert = "BOMCuttingListConvert-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
            string PhysicalPathConvert = Path.Combine(FolderPathConvert, FileNameConvert);

            // Đọc file gốc để lấy dữ liệu Project, Item, cir_no, ftml, fpc, fpc1, fstrip, w_code, w_name, sq, color, dim, ttml, tpc, tpc1, tstrip, part_no
            int colProject = 0;
            int colItem = 0;
            int colCirNo = 0;
            int colFtml = 0;
            int colFpc = 0;
            int colFpc1 = 0;
            int colFstrip = 0;
            int colWCode = 0;
            int colWName = 0;
            int colSq = 0;
            int colColor = 0;
            int colDim = 0;
            int colTtml = 0;
            int colTpc = 0;
            int colTpc1 = 0;
            int colTstrip = 0;
            int colPartNo = 0;
            int colLnkInd = 0;
            int colInstruct = 0;
            List<(string Project, string Item, string CirNo, string Ftml, string Fpc, string Fpc1, string Fstrip, string WCode, string WName, string Sq, string Color, string Dim, string Ttml, string Tpc, string Tpc1, string Tstrip, string PartNo, string LnkInd, string Instruct)> ListRowData = new List<(string, string, string, string, string, string, string, string, string, string, string, string, string, string, string, string, string, string, string)>();
            var DynamicPartNos = new List<string>();

            using (ExcelPackage PackageOpen = new ExcelPackage(new FileInfo(PhysicalPathOpen)))
            {
                ExcelWorksheet? WorkSheetOpen = PackageOpen.Workbook.Worksheets.FirstOrDefault();
                if (WorkSheetOpen == null)
                {
                    result.StatusCode = 400;
                    result.Message = "The original Excel file does not contain a valid worksheet.";
                    return result;
                }
                if (WorkSheetOpen.Dimension == null)
                {
                    result.StatusCode = 400;
                    result.Message = "The original file contains no data.";
                    return result;
                }
                int lastCol = WorkSheetOpen.Dimension.End.Column;
                for (int c = 1; c <= lastCol; c++)
                {
                    string header = WorkSheetOpen.Cells[1, c].Text.Trim();
                    if (header.Equals("Project", StringComparison.OrdinalIgnoreCase)) colProject = c;
                    else if (header.Equals("Item", StringComparison.OrdinalIgnoreCase)) colItem = c;
                    else if (header.Equals("cir_no", StringComparison.OrdinalIgnoreCase)) colCirNo = c;
                    else if (header.Equals("ftml", StringComparison.OrdinalIgnoreCase)) colFtml = c;
                    else if (header.Equals("fpc", StringComparison.OrdinalIgnoreCase)) colFpc = c;
                    else if (header.Equals("fpc1", StringComparison.OrdinalIgnoreCase)) colFpc1 = c;
                    else if (header.Equals("fstrip", StringComparison.OrdinalIgnoreCase)) colFstrip = c;
                    else if (header.Equals("w_code", StringComparison.OrdinalIgnoreCase)) colWCode = c;
                    else if (header.Equals("w_name", StringComparison.OrdinalIgnoreCase)) colWName = c;
                    else if (header.Equals("sq", StringComparison.OrdinalIgnoreCase)) colSq = c;
                    else if (header.Equals("color", StringComparison.OrdinalIgnoreCase)) colColor = c;
                    else if (header.Equals("dim", StringComparison.OrdinalIgnoreCase)) colDim = c;
                    else if (header.Equals("ttml", StringComparison.OrdinalIgnoreCase)) colTtml = c;
                    else if (header.Equals("tpc", StringComparison.OrdinalIgnoreCase)) colTpc = c;
                    else if (header.Equals("tpc1", StringComparison.OrdinalIgnoreCase)) colTpc1 = c;
                    else if (header.Equals("tstrip", StringComparison.OrdinalIgnoreCase)) colTstrip = c;
                    else if (header.Equals("part_no", StringComparison.OrdinalIgnoreCase)) colPartNo = c;
                    else if (header.Equals("lnk_ind", StringComparison.OrdinalIgnoreCase)) colLnkInd = c;
                    else if (header.Equals("instruct", StringComparison.OrdinalIgnoreCase)) colInstruct = c;
                }
                int lastRow = WorkSheetOpen.Dimension.End.Row;
                for (int r = 2; r <= lastRow; r++)
                {
                    bool isEmpty = true;
                    for (int c = 1; c <= lastCol; c++)
                    {
                        if (!string.IsNullOrWhiteSpace(WorkSheetOpen.Cells[r, c].Text)) { isEmpty = false; break; }
                    }
                    if (isEmpty) continue;
                    string project = colProject > 0 ? WorkSheetOpen.Cells[r, colProject].Text.Trim() : "";
                    string item = colItem > 0 ? WorkSheetOpen.Cells[r, colItem].Text.Trim() : "";
                    string cirNo = colCirNo > 0 ? WorkSheetOpen.Cells[r, colCirNo].Text.Trim() : "";
                    string ftml = colFtml > 0 ? WorkSheetOpen.Cells[r, colFtml].Text.Trim() : "";
                    string fpc = colFpc > 0 ? WorkSheetOpen.Cells[r, colFpc].Text.Trim() : "";
                    string fpc1 = colFpc1 > 0 ? WorkSheetOpen.Cells[r, colFpc1].Text.Trim() : "";
                    string fstrip = colFstrip > 0 ? WorkSheetOpen.Cells[r, colFstrip].Text.Trim() : "";
                    string wCode = colWCode > 0 ? WorkSheetOpen.Cells[r, colWCode].Text.Trim() : "";
                    string wName = colWName > 0 ? WorkSheetOpen.Cells[r, colWName].Text.Trim() : "";
                    string sq = colSq > 0 ? WorkSheetOpen.Cells[r, colSq].Text.Trim() : "";
                    string color = colColor > 0 ? WorkSheetOpen.Cells[r, colColor].Text.Trim() : "";
                    string dim = colDim > 0 ? WorkSheetOpen.Cells[r, colDim].Text.Trim() : "";
                    string ttml = colTtml > 0 ? WorkSheetOpen.Cells[r, colTtml].Text.Trim() : "";
                    string tpc = colTpc > 0 ? WorkSheetOpen.Cells[r, colTpc].Text.Trim() : "";
                    string tpc1 = colTpc1 > 0 ? WorkSheetOpen.Cells[r, colTpc1].Text.Trim() : "";
                    string tstrip = colTstrip > 0 ? WorkSheetOpen.Cells[r, colTstrip].Text.Trim() : "";
                    string partNo = colPartNo > 0 ? WorkSheetOpen.Cells[r, colPartNo].Text.Trim() : "";
                    string lnkInd = colLnkInd > 0 ? WorkSheetOpen.Cells[r, colLnkInd].Text.Trim() : "";
                    string instruct = colInstruct > 0 ? WorkSheetOpen.Cells[r, colInstruct].Text.Trim() : "";

                    if (!string.IsNullOrEmpty(partNo) && !DynamicPartNos.Contains(partNo))
                    {
                        DynamicPartNos.Add(partNo);
                    }

                    ListRowData.Add((project, item, cirNo, ftml, fpc, fpc1, fstrip, wCode, wName, sq, color, dim, ttml, tpc, tpc1, tstrip, partNo, lnkInd, instruct));
                }
            }

            // Tạo sheet "Cutting list" với header chuẩn 43 cột (format theo InitializationExcel của BOMService)
            using (ExcelPackage PackageConvert = new ExcelPackage())
            {
                ExcelWorksheet WorkSheetConvert = PackageConvert.Workbook.Worksheets.Add("Cutting list");
                int row = 1;
                int column = 1;
                WorkSheetConvert.Cells[row, column].Value = "Project"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Item"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Group"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "1st_Step"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "2nd_Step"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "3rd_Step"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "4th_Step"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Quantity"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Bundle Size"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "LEAD NO"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Combination Lead NO"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "T1.Dir"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "T1.No"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "T1.Auto"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "T2.Dir"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "T2.No"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "T2.Auto"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "W/Link"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Term1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "REF1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "CCH1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "CCW1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "ICH1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "ICW1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "SS1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Tube1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Strip1"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "W.Part no"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "W.R/No"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Wire"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Diameter"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Color"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Length"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Term2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "REF2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "CCH2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "CCW2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "ICH2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "ICW2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "SS2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Tube2"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Tape"; column = column + 1;
                WorkSheetConvert.Cells[row, column].Value = "Strip2"; column = column + 1;

                foreach (var dynCol in DynamicPartNos)
                {
                    WorkSheetConvert.Cells[row, column].Value = dynCol;
                    column = column + 1;
                }

                int totalColumns = column - 1;

                for (int i = 1; i <= totalColumns; i++)
                {
                    WorkSheetConvert.Cells[1, i].Style.Font.Bold = true;
                    WorkSheetConvert.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    WorkSheetConvert.Cells[1, i].Style.Font.Name = "Times New Roman";
                    WorkSheetConvert.Cells[1, i].Style.Font.Size = 12;
                    WorkSheetConvert.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    WorkSheetConvert.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    WorkSheetConvert.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    WorkSheetConvert.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                // Ghi dữ liệu row: Project, Item từ file gốc; Group bỏ trống; 1st_Step & LEAD NO = cir_no.Item.Project; Term1 = ftml; REF1 = ""; SS1 = fpc; Tube1 = fpc1; Strip1 = fstrip; W.Part no = w_code; W.R/No = ""; Wire = w_name; Diameter = sq; Color = color; Length = dim; Term2 = ttml; REF2 = ""
                int outputRow = 2;
                var spGroupDictExport = new Dictionary<string, int>();
                var stGroupDictExport = new Dictionary<string, int>();
                var insertedParentGroupsExport = new HashSet<string>();

                foreach (var rowData in ListRowData)
                {
                    string firstStepExport = "";
                    string secondStepExport = "";
                    string leadNoExport = $"{rowData.CirNo}.{rowData.Item}.{rowData.Project}";
                    string groupKeyExport = "";
                    bool isSpOrStExport = false;

                    if (!string.IsNullOrEmpty(rowData.LnkInd))
                    {
                        string groupPrefix = rowData.LnkInd.Split(new[] { 'x', 'X' })[0].Trim();
                        if (!spGroupDictExport.ContainsKey(groupPrefix))
                        {
                            spGroupDictExport[groupPrefix] = spGroupDictExport.Count + 1;
                        }
                        int spNo = spGroupDictExport[groupPrefix];
                        firstStepExport = $"SP{spNo}.{rowData.Item}.{rowData.Project}";
                        secondStepExport = $"{rowData.CirNo}.{rowData.Item}.{rowData.Project}";
                        groupKeyExport = $"SP_{groupPrefix}";
                        isSpOrStExport = true;
                    }
                    else if (!string.IsNullOrEmpty(rowData.Instruct))
                    {
                        string twLen = "";
                        if (rowData.Instruct.Contains("="))
                        {
                            twLen = rowData.Instruct.Split('=')[1].Trim();
                        }
                        else
                        {
                            twLen = rowData.Instruct.Trim();
                        }

                        string cirPrefix = rowData.CirNo.Length >= 2 ? rowData.CirNo.Substring(0, 2) : rowData.CirNo;
                        string stCompositeKey = $"{cirPrefix}_{twLen}";

                        if (!stGroupDictExport.ContainsKey(stCompositeKey))
                        {
                            stGroupDictExport[stCompositeKey] = stGroupDictExport.Count + 1;
                        }
                        int stNo = stGroupDictExport[stCompositeKey];
                        firstStepExport = $"ST{stNo}.{rowData.Item}.{rowData.Project}";
                        secondStepExport = $"{rowData.CirNo}.{rowData.Item}.{rowData.Project}";
                        groupKeyExport = $"ST_{stCompositeKey}";
                        isSpOrStExport = true;
                    }
                    else
                    {
                        firstStepExport = $"{rowData.CirNo}.{rowData.Item}.{rowData.Project}";
                        secondStepExport = "";
                    }

                    if (isSpOrStExport && !insertedParentGroupsExport.Contains(groupKeyExport))
                    {
                        insertedParentGroupsExport.Add(groupKeyExport);

                        WorkSheetConvert.Cells[outputRow, 1].Value = rowData.Project;
                        WorkSheetConvert.Cells[outputRow, 2].Value = rowData.Item;
                        WorkSheetConvert.Cells[outputRow, 3].Value = "";
                        WorkSheetConvert.Cells[outputRow, 4].Value = firstStepExport;
                        for (int cCol = 5; cCol <= totalColumns; cCol++)
                        {
                            WorkSheetConvert.Cells[outputRow, cCol].Value = "";
                        }

                        foreach (var dynCol in DynamicPartNos)
                        {
                            int colIdx = 44;
                            foreach (var dName in DynamicPartNos)
                            {
                                if (dName == dynCol) break;
                                colIdx++;
                            }
                            if (dynCol == rowData.PartNo)
                            {
                                WorkSheetConvert.Cells[outputRow, colIdx].Value = "1";
                            }
                        }

                        outputRow++;
                    }

                    WorkSheetConvert.Cells[outputRow, 1].Value = rowData.Project;
                    WorkSheetConvert.Cells[outputRow, 2].Value = rowData.Item;
                    WorkSheetConvert.Cells[outputRow, 3].Value = "";
                    WorkSheetConvert.Cells[outputRow, 4].Value = firstStepExport;
                    WorkSheetConvert.Cells[outputRow, 5].Value = secondStepExport;
                    WorkSheetConvert.Cells[outputRow, 6].Value = "";
                    WorkSheetConvert.Cells[outputRow, 7].Value = "";
                    WorkSheetConvert.Cells[outputRow, 8].Value = "";
                    WorkSheetConvert.Cells[outputRow, 9].Value = "";
                    WorkSheetConvert.Cells[outputRow, 10].Value = leadNoExport;
                    WorkSheetConvert.Cells[outputRow, 11].Value = "";
                    WorkSheetConvert.Cells[outputRow, 12].Value = "";
                    WorkSheetConvert.Cells[outputRow, 13].Value = "";
                    WorkSheetConvert.Cells[outputRow, 14].Value = "";
                    WorkSheetConvert.Cells[outputRow, 15].Value = "";
                    WorkSheetConvert.Cells[outputRow, 16].Value = "";
                    WorkSheetConvert.Cells[outputRow, 17].Value = "";
                    WorkSheetConvert.Cells[outputRow, 18].Value = "";
                    WorkSheetConvert.Cells[outputRow, 19].Value = rowData.Ftml;
                    WorkSheetConvert.Cells[outputRow, 20].Value = "";
                    WorkSheetConvert.Cells[outputRow, 21].Value = "";
                    WorkSheetConvert.Cells[outputRow, 22].Value = "";
                    WorkSheetConvert.Cells[outputRow, 23].Value = "";
                    WorkSheetConvert.Cells[outputRow, 24].Value = "";
                    WorkSheetConvert.Cells[outputRow, 25].Value = rowData.Fpc;
                    WorkSheetConvert.Cells[outputRow, 26].Value = rowData.Fpc1;
                    WorkSheetConvert.Cells[outputRow, 27].Value = rowData.Fstrip;
                    WorkSheetConvert.Cells[outputRow, 28].Value = rowData.WCode;
                    WorkSheetConvert.Cells[outputRow, 29].Value = "";
                    WorkSheetConvert.Cells[outputRow, 30].Value = rowData.WName;
                    WorkSheetConvert.Cells[outputRow, 31].Value = rowData.Sq;
                    WorkSheetConvert.Cells[outputRow, 32].Value = rowData.Color;
                    WorkSheetConvert.Cells[outputRow, 33].Value = rowData.Dim;
                    WorkSheetConvert.Cells[outputRow, 34].Value = rowData.Ttml;
                    WorkSheetConvert.Cells[outputRow, 35].Value = "";
                    WorkSheetConvert.Cells[outputRow, 36].Value = "";
                    WorkSheetConvert.Cells[outputRow, 37].Value = "";
                    WorkSheetConvert.Cells[outputRow, 38].Value = "";
                    WorkSheetConvert.Cells[outputRow, 39].Value = "";
                    WorkSheetConvert.Cells[outputRow, 40].Value = rowData.Tpc;
                    WorkSheetConvert.Cells[outputRow, 41].Value = rowData.Tpc1;
                    WorkSheetConvert.Cells[outputRow, 42].Value = "";
                    WorkSheetConvert.Cells[outputRow, 43].Value = rowData.Tstrip;

                    int dynColIdx = 44;
                    foreach (var dynCol in DynamicPartNos)
                    {
                        WorkSheetConvert.Cells[outputRow, dynColIdx].Value = (dynCol == rowData.PartNo) ? 1 : (object)"";
                        dynColIdx++;
                    }

                    outputRow = outputRow + 1;
                }

                for (int i = 1; i <= totalColumns; i++)
                {
                    WorkSheetConvert.Column(i).AutoFit();
                }
                using (var stream = new FileStream(PhysicalPathConvert, FileMode.Create))
                {
                    PackageConvert.SaveAs(stream);
                }
            }

            long FileSizeConvertByte = new FileInfo(PhysicalPathConvert).Length;
            string URLConvert = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + ConvertFolderName + "/" + FileNameConvert;

            var ConvertedFile = await _BOMCuttingListConvertFileRepository
                .GetByCondition(o => o.ParentID == OriginalFile.ID).FirstOrDefaultAsync();
            if (ConvertedFile == null)
            {
                ConvertedFile = new BOMCuttingListConvertFile();
            }

            // Lưu URL file cũ để xóa vật lý chỉ khi file mới lưu DB thành công (tránh rác đĩa)
            string? OldConvertedFileUrl = null;
            if (ConvertedFile.ID > 0 && !string.IsNullOrEmpty(ConvertedFile.FileName))
            {
                OldConvertedFileUrl = ConvertedFile.FileName;
            }

            ConvertedFile.ParentID = OriginalFile.ID;
            ConvertedFile.ParentName = OriginalFile.Name;
            ConvertedFile.Code = null;
            ConvertedFile.CompanyID = null;
            ConvertedFile.Name = FileNameConvert;
            ConvertedFile.FileName = URLConvert;
            ConvertedFile.FileSize = GlobalHelper.GetFileSizeDisplay(FileSizeConvertByte);
            ConvertedFile.Active = true;
            ConvertedFile.UpdateUserID = BaseParameter.MembershipID.HasValue && BaseParameter.MembershipID.Value > 0
                ? BaseParameter.MembershipID : OriginalFile.UpdateUserID;
            if (ConvertedFile.CreateUserID == null || ConvertedFile.CreateUserID == 0)
            {
                ConvertedFile.CreateUserID = OriginalFile.CreateUserID;
                ConvertedFile.CreateUserCode = OriginalFile.CreateUserCode;
                ConvertedFile.CreateUserName = OriginalFile.CreateUserName;
            }

            var BaseParameterConvertedFile = new BaseParameter<BOMCuttingListConvertFile>();
            BaseParameterConvertedFile.BaseModel = ConvertedFile;
            var ResultSave = await SaveAsync(BaseParameterConvertedFile);
            result.BaseModel = ResultSave.BaseModel;
            result.Message = URLConvert;

            // Chỉ xóa file vật lý cũ khi file mới đã lưu DB thành công (đảm bảo quan hệ 1-1, không rác đĩa)
            if (ResultSave != null && ResultSave.BaseModel != null && ResultSave.BaseModel.ID > 0 && !string.IsNullOrEmpty(OldConvertedFileUrl))
            {
                DeletePhysicalFileByUrl(OldConvertedFileUrl);
            }

            return result;
        }

        public virtual async Task<BaseResult<BOMCuttingListConvertFile>> GetAllWithConvertedToListAsync(BaseParameter<BOMCuttingListConvertFile> BaseParameter)
        {
            var result = new BaseResult<BOMCuttingListConvertFile>();
            result.List = new List<BOMCuttingListConvertFile>();
            result.ListChild = new List<BOMCuttingListConvertFile>();

            long CompanyID = BaseParameter != null && BaseParameter.CompanyID.HasValue ? BaseParameter.CompanyID.Value : 0;

            var queryOriginal = _BOMCuttingListConvertFileRepository
                .GetByCondition(o => o.ParentID == null);
            if (BaseParameter != null && BaseParameter.Active.HasValue)
            {
                queryOriginal = queryOriginal.Where(o => o.Active == BaseParameter.Active.Value);
            }
            if (CompanyID > 0)
            {
                queryOriginal = queryOriginal.Where(o => o.CompanyID == CompanyID);
            }
            result.List = await queryOriginal.OrderByDescending(o => o.ID).ToListAsync();

            // Map CarModelName cho các file gốc có BOMCuttingListConvertCarModelID
            var carModelIDs = result.List
                .Where(o => o.BOMCuttingListConvertCarModelID.HasValue && o.BOMCuttingListConvertCarModelID.Value > 0)
                .Select(o => o.BOMCuttingListConvertCarModelID!.Value)
                .Distinct()
                .ToList();

            if (carModelIDs.Count > 0)
            {
                var carModelMap = await _BOMCuttingListConvertCarModelRepository
                    .GetByCondition(o => carModelIDs.Contains(o.ID))
                    .ToDictionaryAsync(o => o.ID, o => o.Name ?? string.Empty);

                foreach (var file in result.List)
                {
                    if (file.BOMCuttingListConvertCarModelID.HasValue && carModelMap.TryGetValue(file.BOMCuttingListConvertCarModelID.Value, out var carModelName))
                    {
                        file.CarModelName = carModelName;
                    }
                }
            }

            // Bổ sung L1Code cho các file đã có BOMCuttingListConvertL1ID nhưng chưa lưu L1Code
            var filesMissingL1Code = result.List
                .Where(o => o.BOMCuttingListConvertL1ID.HasValue && o.BOMCuttingListConvertL1ID.Value > 0 && string.IsNullOrEmpty(o.L1Code))
                .ToList();

            if (filesMissingL1Code.Count > 0)
            {
                var l1IDs = filesMissingL1Code.Select(o => o.BOMCuttingListConvertL1ID!.Value).Distinct().ToList();
                var l1Map = await _BOMCuttingListConvertL1Repository
                    .GetByCondition(o => l1IDs.Contains(o.ID))
                    .ToDictionaryAsync(o => o.ID, o => o.Code ?? string.Empty);

                foreach (var file in filesMissingL1Code)
                {
                    if (l1Map.TryGetValue(file.BOMCuttingListConvertL1ID!.Value, out var l1Code))
                    {
                        file.L1Code = l1Code;
                    }
                }
            }

            var ListParentID = result.List.Select(o => o.ID).ToList();
            if (ListParentID.Count > 0)
            {
                result.ListChild = await _BOMCuttingListConvertFileRepository
                    .GetByCondition(o => o.ParentID != null && ListParentID.Contains(o.ParentID.Value))
                    .ToListAsync();
            }
            return result;
        }

        // Lấy danh sách distinct Description của file gốc cho dropdown Type
        public virtual async Task<List<string>> GetDistinctDescriptionToListAsync()
        {
            return await _BOMCuttingListConvertFileRepository
                .GetByCondition(o => o.ParentID == null && !string.IsNullOrEmpty(o.Description))
                .Select(o => o.Description!)
                .Distinct()
                .OrderBy(o => o)
                .ToListAsync();
        }

        // Lấy file theo mã Code (dùng để kiểm tra trùng lặp theo MD5 Hash, không lọc ParentID)
        public virtual async Task<BOMCuttingListConvertFile?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrEmpty(code)) return null;
            return await _BOMCuttingListConvertFileRepository
                .GetByCondition(o => o.Code == code)
                .FirstOrDefaultAsync();
        }

        public override async Task<BaseResult<BOMCuttingListConvertFile>> RemoveAsync(BaseParameter<BOMCuttingListConvertFile> BaseParameter)
        {
            var result = new BaseResult<BOMCuttingListConvertFile>();
            if (BaseParameter == null || BaseParameter.ID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Missing record ID to delete.";
                return result;
            }

            var OriginalFile = await _BOMCuttingListConvertFileRepository.GetByIDAsync(BaseParameter.ID);
            if (OriginalFile == null)
            {
                result.StatusCode = 400;
                result.Message = "Record not found to delete.";
                return result;
            }

            int TotalDeleted = 0;

            var ListConvertedFile = await _BOMCuttingListConvertFileRepository
                .GetByCondition(o => o.ParentID == OriginalFile.ID).ToListAsync();
            foreach (var ConvertedFile in ListConvertedFile)
            {
                DeletePhysicalFileByUrl(ConvertedFile.FileName);
                var BaseParameterRemoveChild = new BaseParameter<BOMCuttingListConvertFile>();
                BaseParameterRemoveChild.ID = ConvertedFile.ID;
                var ResultRemoveChild = await base.RemoveAsync(BaseParameterRemoveChild);
                TotalDeleted = TotalDeleted + (ResultRemoveChild.Count ?? 0);
            }

            DeletePhysicalFileByUrl(OriginalFile.FileName);
            var BaseParameterRemoveOriginal = new BaseParameter<BOMCuttingListConvertFile>();
            BaseParameterRemoveOriginal.ID = OriginalFile.ID;
            result = await base.RemoveAsync(BaseParameterRemoveOriginal);
            result.Count = TotalDeleted + result.Count;
            return result;
        }

        private void DeletePhysicalFileByUrl(string? FileUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(FileUrl))
                {
                    return;
                }
                string PhysicalPath = GetPhysicalPathByUrl(FileUrl);
                if (System.IO.File.Exists(PhysicalPath))
                {
                    System.IO.File.Delete(PhysicalPath);
                }
            }
            catch (Exception)
            {
            }
        }

        private string GetPhysicalPathByUrl(string? FileUrl)
        {
            if (string.IsNullOrWhiteSpace(FileUrl))
            {
                return string.Empty;
            }

            string relativePath = FileUrl.Trim();
            if (Uri.TryCreate(relativePath, UriKind.Absolute, out var fileUri))
            {
                relativePath = fileUri.AbsolutePath;
            }

            relativePath = relativePath
                .TrimStart('/', '\\')
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            // Giữ nguyên đường dẫn con trong URL để hỗ trợ cả thư mục Upload và Download trên server hiện tại.
            return Path.Combine(_WebHostEnvironment.WebRootPath, relativePath);
        }

        // Danh sách 68 cột chuẩn từ A tới BP của file template Compare CCL
        private static readonly string[] StandardCompareColumns = new string[]
        {
            "subno", "lnk_ind", "c_gru", "cir_no", "w_name", "sq", "color", "dim",
            "mdim1", "mdim2", "fstrip", "tstrip", "fpc", "tpc", "fpc1", "tpc1",
            "fpc2", "tpc2", "ftml", "j_sym1", "j_sym2", "j_sym3", "j_sym4", "j_sym5",
            "j_sym6", "j_sym7", "ttml", "fsd", "tsd", "fpc3", "tpc3", "jno_l",
            "jno_r", "b_1", "jtml_l", "jtml_r", "flink", "tlink", "a_dim", "dim_p",
            "fw_in", "tw_in", "tw", "twcir_no", "rela_cir", "b_2", "b_3", "b_4",
            "b_5", "b_6", "b_7", "b_8", "w_code", "b_9", "b_10", "fstrip2",
            "tstrip2", "mstt", "fstt", "tstt", "f_cno", "t_cno", "f_hno", "t_hno",
            "l_c_id", "r_c_id", "part_no", "instruct"
        };

        // 12 cột kỹ thuật cần so sánh giá trị
        private static readonly string[] TargetCompareColumns = new string[]
        {
            "cir_no", "w_name", "sq", "color", "dim", "fpc", "tpc", "fpc1", "tpc1", "ftml", "ttml", "w_code"
        };

        // Đọc 2 file Excel và so sánh 2 chiều giữa File mới và File cũ tham khảo
        public virtual async Task<BaseResult<BOMCuttingListCompareResult>> CompareExcelFilesAsync(
            Stream newFileStream, string newFileName, Stream referenceFileStream, string referenceFileName, long? carModelID = null, long? l1ID = null, string? selectedSuffix = null, long? selectedSuffixDataSourceID = null, string? selectedProject = null, string? selectedItem = null, string? selectedGroup = null)
        {
            var result = new BaseResult<BOMCuttingListCompareResult>();
            var compareResult = new BOMCuttingListCompareResult
            {
                NewFileName = newFileName,
                ReferenceFileName = referenceFileName
            };

            try
            {
                // 1. Đọc và kiểm tra cấu trúc 68 cột của File Mới (kèm trích xuất PartNo từ cột 'part_no' ở Hàng 2 hoặc Hàng 3)
                using (var newPackage = new ExcelPackage(newFileStream))
                {
                    var newWorksheet = newPackage.Workbook.Worksheets.FirstOrDefault();
                    if (newWorksheet == null || newWorksheet.Dimension == null)
                    {
                        result.StatusCode = 400;
                        result.Message = $"File [{newFileName}] does not contain a valid worksheet or data.";
                        return result;
                    }

                    var newValidation = ValidateAndReadExcelRows(newWorksheet, newFileName);
                    if (!newValidation.Success)
                    {
                        result.StatusCode = 400;
                        result.Message = newValidation.ErrorMessage;
                        return result;
                    }
                    compareResult.NewFileData = newValidation.Rows;
                    compareResult.NewFilePartNo = newValidation.PartNo;
                }

                // 2. Đọc và kiểm tra cấu trúc 68 cột của File Tham Khảo
                using (var refPackage = new ExcelPackage(referenceFileStream))
                {
                    var refWorksheet = refPackage.Workbook.Worksheets.FirstOrDefault();
                    if (refWorksheet == null || refWorksheet.Dimension == null)
                    {
                        result.StatusCode = 400;
                        result.Message = $"File [{referenceFileName}] does not contain a valid worksheet or data.";
                        return result;
                    }

                    var refValidation = ValidateAndReadExcelRows(refWorksheet, referenceFileName);
                    if (!refValidation.Success)
                    {
                        result.StatusCode = 400;
                        result.Message = refValidation.ErrorMessage;
                        return result;
                    }
                    compareResult.ReferenceFileData = refValidation.Rows;
                }

                // 3. So sánh 2 chiều giữa 2 danh sách dữ liệu
                ExecuteBidirectionalCompare(compareResult);

                // 4. Lấy thông tin Mã L1 đã chọn
                string? selectedL1Code = null;
                if (l1ID.HasValue && l1ID.Value > 0)
                {
                    var l1Entity = await _BOMCuttingListConvertL1Repository.GetByIDAsync(l1ID.Value);
                    if (l1Entity != null && !string.IsNullOrWhiteSpace(l1Entity.Code))
                    {
                        selectedL1Code = l1Entity.Code.Trim();
                    }
                }
                compareResult.SelectedL1Code = selectedL1Code;

                // 5. Lọc các dòng lỗi (False hoặc NA) của File Mới, kèm các dòng cùng bộ SP/ST
                // Quy tắc: Nếu 1 dây trong bộ SP hoặc ST bị lỗi thì lấy cả bộ đó vào danh sách cần xử lý.
                var errorGroupKeySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Bước 5.1: Xác định tập GroupKey bị lỗi từ các dòng False/NA
                foreach (var row in compareResult.NewFileData)
                {
                    string check = row.TryGetValue("CHECK", out var cv) ? (cv?.ToString() ?? string.Empty).Trim().ToUpperInvariant() : string.Empty;
                    if (check == "FALSE" || check == "NA")
                    {
                        string groupKey = GetRowWireGroupKey(row);
                        if (!string.IsNullOrEmpty(groupKey))
                        {
                            errorGroupKeySet.Add(groupKey);
                        }
                    }
                }

                // Bổ sung GroupKey của File Mới khi một sợi trong Bundle tương ứng ở File Tham Khảo bị lỗi/mất.
                var invalidReferenceGroupKeySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var referenceRow in compareResult.ReferenceFileData)
                {
                    string check = referenceRow.TryGetValue("CHECK", out var checkValue)
                        ? (checkValue?.ToString() ?? string.Empty).Trim().ToUpperInvariant()
                        : string.Empty;
                    string groupKey = GetRowWireGroupKey(referenceRow);

                    if ((check == "FALSE" || check == "NA") && !string.IsNullOrEmpty(groupKey))
                    {
                        invalidReferenceGroupKeySet.Add(groupKey);
                    }
                }

                if (invalidReferenceGroupKeySet.Count > 0)
                {
                    var invalidReferenceCircuitSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var referenceRow in compareResult.ReferenceFileData)
                    {
                        string groupKey = GetRowWireGroupKey(referenceRow);
                        if (!string.IsNullOrEmpty(groupKey) && invalidReferenceGroupKeySet.Contains(groupKey))
                        {
                            string circuitNo = referenceRow.TryGetValue("cir_no", out var circuitValue)
                                ? (circuitValue?.ToString() ?? string.Empty).Trim()
                                : string.Empty;
                            if (!string.IsNullOrEmpty(circuitNo))
                            {
                                invalidReferenceCircuitSet.Add(circuitNo);
                            }
                        }
                    }

                    foreach (var newRow in compareResult.NewFileData)
                    {
                        string circuitNo = newRow.TryGetValue("cir_no", out var circuitValue)
                            ? (circuitValue?.ToString() ?? string.Empty).Trim()
                            : string.Empty;
                        if (!string.IsNullOrEmpty(circuitNo) && invalidReferenceCircuitSet.Contains(circuitNo))
                        {
                            string groupKey = GetRowWireGroupKey(newRow);
                            if (!string.IsNullOrEmpty(groupKey))
                            {
                                errorGroupKeySet.Add(groupKey);
                            }
                        }
                    }
                }

                // Bước 5.2: Gom danh sách newFileErrorRows kèm 1 dòng trống chèn trước mỗi bộ SP/ST
                // Mục đích: Dòng trống này đóng vai trò placeholder cho dòng cha gộp trong Data Source (bên bảng Phương án xử lý)
                var newFileErrorRows = new List<Dictionary<string, object>>();
                var insertedGroupHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var row in compareResult.NewFileData)
                {
                    string check = row.TryGetValue("CHECK", out var cv) ? (cv?.ToString() ?? string.Empty).Trim().ToUpperInvariant() : string.Empty;
                    bool isDirectError = (check == "FALSE" || check == "NA");
                    string groupKey = GetRowWireGroupKey(row);
                    bool isBelongToErrorGroup = !string.IsNullOrEmpty(groupKey) && errorGroupKeySet.Contains(groupKey);

                    if (isDirectError || isBelongToErrorGroup)
                    {
                        // Nếu là dây thuộc bộ SP hoặc ST và chưa chèn dòng header trống cho bộ này
                        if (!string.IsNullOrEmpty(groupKey) && !insertedGroupHeaders.Contains(groupKey))
                        {
                            insertedGroupHeaders.Add(groupKey);

                            // Tạo dòng header trống đại diện cho dòng gộp của bộ SP/ST
                            var groupHeaderRow = new Dictionary<string, object>
                            {
                                ["IsGroupHeader"] = true,
                                ["IsOriginalError"] = false,
                                ["GroupKey"] = groupKey,
                                ["subno"] = string.Empty,
                                ["lnk_ind"] = string.Empty,
                                ["cir_no"] = string.Empty,
                                ["w_name"] = string.Empty,
                                ["sq"] = string.Empty,
                                ["color"] = string.Empty,
                                ["dim"] = string.Empty,
                                ["fpc"] = string.Empty,
                                ["tpc"] = string.Empty,
                                ["fpc1"] = string.Empty,
                                ["tpc1"] = string.Empty,
                                ["ftml"] = string.Empty,
                                ["ttml"] = string.Empty,
                                ["w_code"] = string.Empty,
                                ["instruct"] = string.Empty,
                                ["CHECK"] = string.Empty
                            };
                            newFileErrorRows.Add(groupHeaderRow);
                        }

                        // Tạo bản sao shallow để gán cờ IsOriginalError không ảnh hưởng đến NewFileData gốc
                        var errorRowCopy = new Dictionary<string, object>(row);
                        errorRowCopy["IsGroupHeader"] = false;
                        errorRowCopy["IsOriginalError"] = isDirectError;
                        if (!string.IsNullOrEmpty(groupKey))
                        {
                            errorRowCopy["GroupKey"] = groupKey;
                        }
                        newFileErrorRows.Add(errorRowCopy);
                    }
                }

                var (solutionRows, matchedCuttingIdSet, distinctSuffixes, sampleCircuitNo) = await _BOMCuttingListConvertCuttingService.BuildSolutionDataAsync(carModelID, newFileErrorRows, selectedSuffix, selectedSuffixDataSourceID, selectedProject, selectedItem, selectedGroup);
                compareResult.SolutionData = solutionRows;
                compareResult.DistinctSuffixes = distinctSuffixes;
                compareResult.SampleCircuitNo = sampleCircuitNo;
                compareResult.NewFileErrorRows = newFileErrorRows;

                // 6. Ủy quyền cho CuttingService tạo dữ liệu Bảng Kết Quả (43 cột chuẩn Data Source + 2 cột L1 động)
                // Các dòng dây thuộc matchedCuttingIdSet sẽ được đánh số 1 ở cột L1 mới và gắn cờ IsSolution = true để tô màu xanh
                compareResult.ResultData = await _BOMCuttingListConvertCuttingService.BuildResultDataAsync(
                    carModelID, l1ID, compareResult.NewFilePartNo, selectedL1Code, compareResult.ReferenceFileData, matchedCuttingIdSet, newFileErrorRows);

                result.BaseModel = compareResult;
                result.StatusCode = 200;
                result.Message = "Comparison completed successfully.";
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        // Bóc tách file Excel và kết hợp so khớp Data Source để tạo dữ liệu xem trước Convert.
        public virtual async Task<BaseResult<BOMCuttingListConvertConvertResult>> ConvertExcelFileAsync(
            Stream fileStream, string fileName, long carModelID, string project, string item)
        {
            var Result = new BaseResult<BOMCuttingListConvertConvertResult>();

            if (fileStream == null || !fileStream.CanRead)
            {
                Result.StatusCode = 400;
                Result.Message = "Không thể đọc file Excel được gửi lên.";
                return Result;
            }

            if (carModelID <= 0)
            {
                Result.StatusCode = 400;
                Result.Message = "Vui lòng chọn Car Model hợp lệ.";
                return Result;
            }

            if (string.IsNullOrWhiteSpace(project) || string.IsNullOrWhiteSpace(item))
            {
                Result.StatusCode = 400;
                Result.Message = "Project và Item không được để trống.";
                return Result;
            }

            try
            {
                using (var Package = new ExcelPackage(fileStream))
                {
                    ExcelWorksheet? WorkSheet = Package.Workbook.Worksheets.FirstOrDefault();
                    if (WorkSheet == null || WorkSheet.Dimension == null)
                    {
                        Result.StatusCode = 400;
                        Result.Message = $"File [{fileName}] không có sheet Excel hợp lệ hoặc không có dữ liệu.";
                        return Result;
                    }

                    var Validation = ValidateAndReadExcelRows(WorkSheet, fileName);
                    if (!Validation.Success)
                    {
                        Result.StatusCode = 400;
                        Result.Message = Validation.ErrorMessage;
                        return Result;
                    }

                    var ColumnIndexByHeader = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    for (int ColumnIndex = 0; ColumnIndex < StandardCompareColumns.Length; ColumnIndex++)
                    {
                        ColumnIndexByHeader[StandardCompareColumns[ColumnIndex]] = ColumnIndex + 1;
                    }

                    string[] SourceRowDataColumns = new string[]
                    {
                        "subno", "lnk_ind", "cir_no", "w_name", "sq", "color", "dim", "tw",
                        "fstrip", "tstrip", "fpc", "tpc", "fpc1", "tpc1", "ftml", "ttml", "w_code", "instruct",
                        "j_sym1", "j_sym2"
                    };

                    int PartNoColumnIndex = ColumnIndexByHeader["part_no"];
                    string L1Code = string.Empty;
                    int LastRow = WorkSheet.Dimension.End.Row;

                    for (int RowIndex = 2; RowIndex <= LastRow; RowIndex++)
                    {
                        string PartNoValue = WorkSheet.Cells[RowIndex, PartNoColumnIndex].Text.Trim();
                        if (!string.IsNullOrWhiteSpace(PartNoValue))
                        {
                            L1Code = PartNoValue;
                            break;
                        }
                    }

                    var fileRowsWithHeaders = new List<Dictionary<string, object>>();
                    var InsertedGroupHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    for (int RowIndex = 2; RowIndex <= LastRow; RowIndex++)
                    {
                        bool HasRowData = false;
                        foreach (string ColumnName in SourceRowDataColumns)
                        {
                            string CellValue = WorkSheet.Cells[RowIndex, ColumnIndexByHeader[ColumnName]].Text.Trim();
                            if (!string.IsNullOrWhiteSpace(CellValue))
                            {
                                HasRowData = true;
                                break;
                            }
                        }

                        if (!HasRowData)
                        {
                            continue;
                        }

                        var SourceRow = new Dictionary<string, object>();
                        foreach (string ColumnName in SourceRowDataColumns)
                        {
                            SourceRow[ColumnName] = WorkSheet.Cells[RowIndex, ColumnIndexByHeader[ColumnName]].Text.Trim();
                        }
                        SourceRow["jno_l"] = WorkSheet.Cells[RowIndex, ColumnIndexByHeader["jno_l"]].Text.Trim();
                        SourceRow["jno_r"] = WorkSheet.Cells[RowIndex, ColumnIndexByHeader["jno_r"]].Text.Trim();
                        SourceRow["jtml_l"] = WorkSheet.Cells[RowIndex, ColumnIndexByHeader["jtml_l"]].Text.Trim();
                        SourceRow["jtml_r"] = WorkSheet.Cells[RowIndex, ColumnIndexByHeader["jtml_r"]].Text.Trim();

                        string GroupKey = GetRowWireGroupKey(SourceRow);

                        // Nếu là nhóm SP/ST và chưa chèn dòng Header thì chèn dòng Header trước
                        if (!string.IsNullOrWhiteSpace(GroupKey) && InsertedGroupHeaders.Add(GroupKey))
                        {
                            var GroupHeaderRow = new Dictionary<string, object>
                            {
                                ["IsGroupHeader"] = true,
                                ["GroupKey"] = GroupKey
                            };
                            fileRowsWithHeaders.Add(GroupHeaderRow);
                        }

                        var ChildRow = new Dictionary<string, object>(SourceRow)
                        {
                            ["IsGroupHeader"] = false
                        };
                        if (!string.IsNullOrWhiteSpace(GroupKey))
                        {
                            ChildRow["GroupKey"] = GroupKey;
                        }
                        fileRowsWithHeaders.Add(ChildRow);
                    }

                    // Gọi CuttingService để so khớp với Data Source (tái sử dụng dây cũ hoặc tạo dây mới kèm cờ IsNewSolution)
                    var ConvertResultData = await _BOMCuttingListConvertCuttingService.BuildConvertDataAsync(
                        carModelID,
                        project.Trim(),
                        item.Trim(),
                        fileRowsWithHeaders);

                    var PreviewResult = new BOMCuttingListConvertConvertResult
                    {
                        L1Code = L1Code,
                        ResultData = ConvertResultData
                    };

                    Result.BaseModel = PreviewResult;
                    Result.StatusCode = 200;
                    Result.Message = "Tạo dữ liệu xem trước Convert thành công.";
                }
            }
            catch (Exception Exception)
            {
                Result.StatusCode = 500;
                Result.Message = Exception.Message;
            }

            return Result;
        }

        private static Dictionary<string, object?> CreateEmptyConvertPreviewRow()
        {
            return new Dictionary<string, object?>
            {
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
                ["L1"] = string.Empty
            };
        }

        // Đọc File mới và xếp hạng các mã L1 phù hợp theo prefix Part No và độ lệch số dây.
        public virtual async Task<BaseResult<BOMCuttingListConvertFileSuggestionResult>> GetReferenceFileSuggestionsAsync(
            Stream newFileStream, string newFileName, long carModelID)
        {
            var result = new BaseResult<BOMCuttingListConvertFileSuggestionResult>
            {
                BaseModel = new BOMCuttingListConvertFileSuggestionResult()
            };

            if (carModelID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Car Model không hợp lệ.";
                return result;
            }

            try
            {
                string newPartNo = string.Empty;
                int newWireCount = 0;

                using (var package = new ExcelPackage(newFileStream))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null || worksheet.Dimension == null)
                    {
                        result.StatusCode = 400;
                        result.Message = $"File [{newFileName}] không có worksheet hợp lệ.";
                        return result;
                    }

                    var headerColumnMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    for (int columnIndex = 1; columnIndex <= worksheet.Dimension.End.Column; columnIndex++)
                    {
                        string header = (worksheet.Cells[1, columnIndex].Value?.ToString() ?? string.Empty).Trim();
                        if (!string.IsNullOrEmpty(header))
                        {
                            headerColumnMap[header] = columnIndex;
                        }
                    }

                    if (!headerColumnMap.TryGetValue("part_no", out int partNoColumnIndex))
                    {
                        result.StatusCode = 400;
                        result.Message = $"File [{newFileName}] không có cột part_no.";
                        return result;
                    }

                    if (!headerColumnMap.TryGetValue("cir_no", out int circuitNoColumnIndex)
                        || !headerColumnMap.TryGetValue("w_name", out int wireNameColumnIndex)
                        || !headerColumnMap.TryGetValue("dim", out int lengthColumnIndex))
                    {
                        result.StatusCode = 400;
                        result.Message = $"File [{newFileName}] thiếu cột kỹ thuật để đếm số dây.";
                        return result;
                    }

                    for (int rowIndex = 2; rowIndex <= worksheet.Dimension.End.Row; rowIndex++)
                    {
                        if (string.IsNullOrWhiteSpace(newPartNo))
                        {
                            newPartNo = (worksheet.Cells[rowIndex, partNoColumnIndex].Value?.ToString() ?? string.Empty).Trim();
                        }

                        string circuitNo = (worksheet.Cells[rowIndex, circuitNoColumnIndex].Value?.ToString() ?? string.Empty).Trim();
                        string wireName = (worksheet.Cells[rowIndex, wireNameColumnIndex].Value?.ToString() ?? string.Empty).Trim();
                        string length = (worksheet.Cells[rowIndex, lengthColumnIndex].Value?.ToString() ?? string.Empty).Trim();
                        if (!string.IsNullOrEmpty(circuitNo) || !string.IsNullOrEmpty(wireName) || !string.IsNullOrEmpty(length))
                        {
                            newWireCount++;
                        }
                    }
                }

                result.BaseModel.NewPartNo = newPartNo;
                result.BaseModel.NewWireCount = newWireCount;

                var l1List = await _BOMCuttingListConvertL1Repository
                    .GetByCondition(l1 => l1.ParentID == carModelID && l1.Active == true)
                    .ToListAsync();
                var l1Ids = l1List.Select(l1 => l1.ID).ToList();

                if (l1Ids.Count == 0)
                {
                    result.StatusCode = 200;
                    result.Message = "Không tìm thấy mã L1 nào thuộc Car Model đã chọn.";
                    return result;
                }

                var detailList = await _BOMCuttingListConvertCuttingL1DetailRepository
                    .GetByCondition(detail => detail.ParentID == carModelID
                        && detail.Active == true
                        && l1Ids.Contains(detail.BOMCuttingListConvertL1ID))
                    .ToListAsync();
                var cuttingIds = detailList.Select(detail => detail.BOMCuttingListConvertCuttingID).Distinct().ToList();
                var cuttingList = await _BOMCuttingListConvertCuttingRepository
                    .GetByCondition(cutting => cutting.ParentID == carModelID
                        && cutting.Active == true
                        && cuttingIds.Contains(cutting.ID))
                    .ToListAsync();
                var cuttingById = cuttingList.ToDictionary(cutting => cutting.ID);

                var wireCountByL1 = detailList
                    .GroupBy(detail => detail.BOMCuttingListConvertL1ID)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Count(detail =>
                            cuttingById.TryGetValue(detail.BOMCuttingListConvertCuttingID, out var cutting)
                            && (!string.IsNullOrWhiteSpace(cutting.LeadNo)
                                || !string.IsNullOrWhiteSpace(cutting.Wire)
                                || cutting.Length.HasValue)));

                string partNoPrefix = GetPrefix(newPartNo, 8);
                result.BaseModel.Suggestions = l1List
                    .Select(l1 =>
                    {
                        string l1Code = (l1.Code ?? string.Empty).Trim();
                        int wireCount = wireCountByL1.GetValueOrDefault(l1.ID, 0);
                        int delta = wireCount - newWireCount;
                        return new BOMCuttingListConvertL1Suggestion
                        {
                            L1ID = l1.ID,
                            L1Code = l1Code,
                            WireCount = wireCount,
                            Delta = delta,
                            AbsDelta = Math.Abs(delta),
                            IsMatchPrefix8 = !string.IsNullOrEmpty(partNoPrefix)
                                && string.Equals(GetPrefix(l1Code, 8), partNoPrefix, StringComparison.OrdinalIgnoreCase)
                        };
                    })
                    .Where(suggestion => suggestion.IsMatchPrefix8
                        && suggestion.AbsDelta <= MaxSuggestionWireDelta)
                    .OrderByDescending(suggestion => suggestion.IsMatchPrefix8)
                    .ThenBy(suggestion => suggestion.AbsDelta)
                    .ThenBy(suggestion => suggestion.L1Code, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                result.StatusCode = 200;
                result.Message = "Đã tạo danh sách gợi ý file cũ.";
            }
            catch (Exception exception)
            {
                result.StatusCode = 500;
                result.Message = exception.Message;
            }

            return result;
        }

        private static string GetPrefix(string? value, int length)
        {
            string normalizedValue = (value ?? string.Empty).Trim();
            return normalizedValue.Length <= length ? normalizedValue : normalizedValue.Substring(0, length);
        }

        // Kiểm tra cấu trúc 68 cột chuẩn và trích xuất dữ liệu 14 cột kỹ thuật từ Excel Worksheet (kèm Part No từ cột BO)
        private (bool Success, string? ErrorMessage, List<Dictionary<string, object>> Rows, string? PartNo) ValidateAndReadExcelRows(
            ExcelWorksheet worksheet, string fileName)
        {
            int totalColumns = worksheet.Dimension.End.Column;
            if (totalColumns < StandardCompareColumns.Length)
            {
                return (false, $"File [{fileName}] does not have enough {StandardCompareColumns.Length} columns required by template!", new List<Dictionary<string, object>>(), null);
            }

            // Map vị trí index cột của 14 trường dữ liệu cần đọc (1-based index)
            var columnIndexMap = new Dictionary<string, int>();

            // Validate thứ tự và tên 68 cột ở dòng 1 (không phân biệt hoa/thường)
            for (int colIndex = 1; colIndex <= StandardCompareColumns.Length; colIndex++)
            {
                string expected = StandardCompareColumns[colIndex - 1];
                string actual = (worksheet.Cells[1, colIndex].Value?.ToString() ?? string.Empty).Trim().ToLowerInvariant();

                if (actual != expected)
                {
                    return (false, $"File [{fileName}] column {colIndex} is invalid (expected: {expected})!", new List<Dictionary<string, object>>(), null);
                }

                columnIndexMap[expected] = colIndex;
            }

            // Trích xuất mã PartNo từ cột 'part_no': Đọc giá trị ở Hàng 2 sau khi Trim, nếu rỗng thì đọc Hàng 3
            string? extractedPartNo = null;
            if (columnIndexMap.TryGetValue("part_no", out int partNoColIndex))
            {
                string row2Val = (worksheet.Cells[2, partNoColIndex].Value?.ToString() ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(row2Val))
                {
                    extractedPartNo = row2Val;
                }
                else
                {
                    string row3Val = (worksheet.Cells[3, partNoColIndex].Value?.ToString() ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(row3Val))
                    {
                        extractedPartNo = row3Val;
                    }
                }
            }

            // 15 cột kỹ thuật cốt lõi cần trích xuất ra bảng hiển thị (bao gồm instruct)
            string[] displayColumns = new string[]
            {
                "subno", "lnk_ind", "cir_no", "w_name", "sq", "color", "dim", "tw",
                "fpc", "tpc", "fpc1", "tpc1", "ftml", "ttml", "w_code", "instruct"
            };

            var rows = new List<Dictionary<string, object>>();
            int totalRows = worksheet.Dimension.End.Row;

            for (int rowIndex = 2; rowIndex <= totalRows; rowIndex++)
            {
                var rowData = new Dictionary<string, object>();
                bool hasAnyData = false;

                foreach (var colName in displayColumns)
                {
                    int colNumber = columnIndexMap[colName];
                    var cellValue = worksheet.Cells[rowIndex, colNumber].Value;
                    string cellString = cellValue?.ToString()?.Trim() ?? string.Empty;

                    if (!string.IsNullOrEmpty(cellString))
                    {
                        hasAnyData = true;
                    }

                    rowData[colName] = cellString;
                }

                // Giữ Strip nguồn để bù khi mẫu kỹ thuật thiếu; không tham gia CHECK hoặc cột hiển thị.
                rowData["fstrip"] = (worksheet.Cells[rowIndex, columnIndexMap["fstrip"]].Value?.ToString() ?? string.Empty).Trim();
                rowData["tstrip"] = (worksheet.Cells[rowIndex, columnIndexMap["tstrip"]].Value?.ToString() ?? string.Empty).Trim();
                rowData["jno_l"] = (worksheet.Cells[rowIndex, columnIndexMap["jno_l"]].Value?.ToString() ?? string.Empty).Trim();
                rowData["jno_r"] = (worksheet.Cells[rowIndex, columnIndexMap["jno_r"]].Value?.ToString() ?? string.Empty).Trim();
                rowData["jtml_l"] = (worksheet.Cells[rowIndex, columnIndexMap["jtml_l"]].Value?.ToString() ?? string.Empty).Trim();
                rowData["jtml_r"] = (worksheet.Cells[rowIndex, columnIndexMap["jtml_r"]].Value?.ToString() ?? string.Empty).Trim();

                // Bỏ qua dòng trống hoàn toàn
                if (hasAnyData)
                {
                    rows.Add(rowData);
                }
            }

            return (true, null, rows, extractedPartNo);
        }

        // Xác định GroupKey của dây (SP, ST, hoặc rỗng nếu là dây đơn) theo quy tắc nhận diện File Mới
        private string GetRowWireGroupKey(Dictionary<string, object> row)
        {
            string lnkInd = row.TryGetValue("lnk_ind", out var lnkVal) ? (lnkVal?.ToString() ?? string.Empty).Trim() : string.Empty;
            string instruct = row.TryGetValue("instruct", out var insVal) ? (insVal?.ToString() ?? string.Empty).Trim() : string.Empty;

            // 1. Dây SP: lnk_ind có giá trị -> gom nhóm theo prefix trước ký tự x/X
            if (!string.IsNullOrEmpty(lnkInd))
            {
                string groupPrefix = lnkInd.Split(new[] { 'x', 'X' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToUpperInvariant();
                return $"SP_{groupPrefix}";
            }

            // 2. Dây ST: lnk_ind rỗng VÀ instruct có giá trị -> gom nhóm theo 4 yếu tố: tw + sq + ftml + ttml (không dùng 2 ký tự đầu cir_no)
            if (!string.IsNullOrEmpty(instruct))
            {
                string tw = row.TryGetValue("tw", out var twVal) ? (twVal?.ToString() ?? string.Empty).Trim().ToUpperInvariant() : string.Empty;
                string sq = row.TryGetValue("sq", out var sqVal) ? (sqVal?.ToString() ?? string.Empty).Trim().ToUpperInvariant() : string.Empty;
                string ftml = row.TryGetValue("ftml", out var ftmlVal) ? (ftmlVal?.ToString() ?? string.Empty).Trim().ToUpperInvariant() : string.Empty;
                string ttml = row.TryGetValue("ttml", out var ttmlVal) ? (ttmlVal?.ToString() ?? string.Empty).Trim().ToUpperInvariant() : string.Empty;

                return $"ST_{tw}_{sq}_{ftml}_{ttml}";
            }

            // 3. Dây Đơn: Cả lnk_ind và instruct rỗng -> không gom nhóm
            return string.Empty;
        }

        // Thực hiện so sánh 2 chiều giữa File mới và File tham khảo
        private void ExecuteBidirectionalCompare(BOMCuttingListCompareResult compareResult)
        {
            // A. So sánh File mới với File tham khảo
            var referenceMap = new Dictionary<string, Dictionary<string, object>>(StringComparer.OrdinalIgnoreCase);
            foreach (var refRow in compareResult.ReferenceFileData)
            {
                string key = refRow.TryGetValue("cir_no", out var val) ? (val?.ToString() ?? string.Empty).Trim() : string.Empty;
                if (!string.IsNullOrEmpty(key) && !referenceMap.ContainsKey(key))
                {
                    referenceMap[key] = refRow;
                }
            }

            int countTrue = 0;
            int countFalse = 0;
            int countNA = 0;

            foreach (var newRow in compareResult.NewFileData)
            {
                string key = newRow.TryGetValue("cir_no", out var val) ? (val?.ToString() ?? string.Empty).Trim() : string.Empty;

                if (string.IsNullOrEmpty(key) || !referenceMap.TryGetValue(key, out var refRow))
                {
                    newRow["CHECK"] = "NA";
                    countNA++;
                    continue;
                }

                bool isMatch = true;
                foreach (var col in TargetCompareColumns)
                {
                    var valNew = newRow.TryGetValue(col, out var vn) ? vn : null;
                    var valRef = refRow.TryGetValue(col, out var vr) ? vr : null;

                    if (!IsValueMatch(valNew, valRef))
                    {
                        isMatch = false;
                        break;
                    }
                }

                if (isMatch)
                {
                    newRow["CHECK"] = "True";
                    countTrue++;
                }
                else
                {
                    newRow["CHECK"] = "False";
                    countFalse++;
                }
            }

            compareResult.CountTrue = countTrue;
            compareResult.CountFalse = countFalse;
            compareResult.CountNA = countNA;

            // B. So sánh ngược lại File tham khảo với File mới
            var newMap = new Dictionary<string, Dictionary<string, object>>(StringComparer.OrdinalIgnoreCase);
            foreach (var newRow in compareResult.NewFileData)
            {
                string key = newRow.TryGetValue("cir_no", out var val) ? (val?.ToString() ?? string.Empty).Trim() : string.Empty;
                if (!string.IsNullOrEmpty(key) && !newMap.ContainsKey(key))
                {
                    newMap[key] = newRow;
                }
            }

            int refCountTrue = 0;
            int refCountFalse = 0;
            int refCountNA = 0;

            foreach (var refRow in compareResult.ReferenceFileData)
            {
                string key = refRow.TryGetValue("cir_no", out var val) ? (val?.ToString() ?? string.Empty).Trim() : string.Empty;

                if (string.IsNullOrEmpty(key) || !newMap.TryGetValue(key, out var newRow))
                {
                    refRow["CHECK"] = "NA";
                    refCountNA++;
                    continue;
                }

                bool isMatch = true;
                foreach (var col in TargetCompareColumns)
                {
                    var valRef = refRow.TryGetValue(col, out var vr) ? vr : null;
                    var valNew = newRow.TryGetValue(col, out var vn) ? vn : null;

                    if (!IsValueMatch(valRef, valNew))
                    {
                        isMatch = false;
                        break;
                    }
                }

                if (isMatch)
                {
                    refRow["CHECK"] = "True";
                    refCountTrue++;
                }
                else
                {
                    refRow["CHECK"] = "False";
                    refCountFalse++;
                }
            }

            compareResult.RefCountTrue = refCountTrue;
            compareResult.RefCountFalse = refCountFalse;
            compareResult.RefCountNA = refCountNA;
        }

        // Danh sách 43 cột chuẩn từ A tới AQ của file Data Source
        private static readonly string[] StandardDataSourceColumns = new string[]
        {
            "project", "item", "group", "1st_step", "2nd_step", "3rd_step", "4th_step",
            "quantity", "bundle size", "lead no", "combination lead no",
            "t1.dir", "t1.no", "t1.auto", "t2.dir", "t2.no", "t2.auto",
            "w/link", "term1", "ref1", "cch1", "ccw1", "ich1", "icw1",
            "ss1", "tube1", "strip1", "w.part no", "w.r/no", "wire", "diameter",
            "color", "length", "term2", "ref2", "cch2", "ccw2", "ich2", "icw2",
            "ss2", "tube2", "tape", "strip2"
        };

        // Kiểm tra cấu trúc 43 cột đầu tiên (A -> AQ) của file Data Source
        public virtual (bool Success, string? ErrorMessage) ValidateDataSourceFile(Stream fileStream, string fileName)
        {
            try
            {
                using (var package = new ExcelPackage(fileStream))
                {
                    // 1. Kiểm tra số lượng sheet: Bắt buộc chỉ được có duy nhất 1 sheet
                    if (package.Workbook.Worksheets.Count != 1)
                    {
                        return (false, $"File [{fileName}] contains {package.Workbook.Worksheets.Count} sheets. Only 1 sheet is allowed!");
                    }

                    var worksheet = package.Workbook.Worksheets.First();
                    if (worksheet == null || worksheet.Dimension == null)
                    {
                        return (false, $"File [{fileName}] does not contain a valid worksheet or data.");
                    }

                    int totalColumns = worksheet.Dimension.End.Column;
                    if (totalColumns < StandardDataSourceColumns.Length)
                    {
                        return (false, $"File [{fileName}] does not have enough {StandardDataSourceColumns.Length} columns (A to AQ) required by template!");
                    }

                    // Validate đúng thứ tự và tên 43 cột đầu tiên (không phân biệt hoa/thường)
                    for (int colIndex = 1; colIndex <= StandardDataSourceColumns.Length; colIndex++)
                    {
                        string expected = StandardDataSourceColumns[colIndex - 1];
                        string actual = (worksheet.Cells[1, colIndex].Value?.ToString() ?? string.Empty).Trim().ToLowerInvariant();

                        if (actual != expected)
                        {
                            return (false, $"File [{fileName}] column {colIndex} is invalid (expected: {expected})!");
                        }
                    }
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Error reading Excel file [{fileName}]: {ex.Message}");
            }
        }

        // So sánh giá trị 2 ô (hỗ trợ so sánh số và chuỗi không phân biệt hoa/thường)
        private static bool IsValueMatch(object? val1, object? val2)
        {
            string s1 = val1?.ToString()?.Trim() ?? string.Empty;
            string s2 = val2?.ToString()?.Trim() ?? string.Empty;

            if (string.Equals(s1, s2, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Nếu cả 2 đều là số hợp lệ thì so sánh giá trị số (vd: 150 == 150.0)
            if (s1.Length > 0 && s2.Length > 0 && decimal.TryParse(s1, out decimal d1) && decimal.TryParse(s2, out decimal d2))
            {
                return d1 == d2;
            }

            return false;
        }
    }
}
