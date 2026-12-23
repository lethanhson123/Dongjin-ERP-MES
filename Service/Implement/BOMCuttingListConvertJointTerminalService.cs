namespace Service.Implement
{
    public class BOMCuttingListConvertJointTerminalService : BaseService<BOMCuttingListConvertJointTerminal, IBOMCuttingListConvertJointTerminalRepository>
    , IBOMCuttingListConvertJointTerminalService
    {
        private readonly IBOMCuttingListConvertJointTerminalRepository _BOMCuttingListConvertJointTerminalRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public BOMCuttingListConvertJointTerminalService(
            IBOMCuttingListConvertJointTerminalRepository BOMCuttingListConvertJointTerminalRepository,
            IWebHostEnvironment WebHostEnvironment)
            : base(BOMCuttingListConvertJointTerminalRepository)
        {
            _BOMCuttingListConvertJointTerminalRepository = BOMCuttingListConvertJointTerminalRepository;
            _WebHostEnvironment = WebHostEnvironment;
        }

        public override BaseResult<BOMCuttingListConvertJointTerminal> Save(
            BaseParameter<BOMCuttingListConvertJointTerminal> BaseParameter)
        {
            BOMCuttingListConvertJointTerminal? model = BaseParameter?.BaseModel;
            if (model == null)
            {
                return CreateValidationResult("Thiếu dữ liệu Joint Terminal.");
            }

            string? validationMessage = ValidateAndNormalizeCode(model);
            if (validationMessage != null)
            {
                return CreateValidationResult(validationMessage);
            }

            if (model.ID <= 0)
            {
                model.Active = true;
            }

            bool hasDuplicateCode = _BOMCuttingListConvertJointTerminalRepository
                .GetByCondition(o => o.ID != model.ID && o.Code == model.Code)
                .Any();
            if (hasDuplicateCode)
            {
                return CreateValidationResult("Mã Joint Terminal đã tồn tại.");
            }

            return base.Save(BaseParameter);
        }

        public override async Task<BaseResult<BOMCuttingListConvertJointTerminal>> SaveAsync(
            BaseParameter<BOMCuttingListConvertJointTerminal> BaseParameter)
        {
            BOMCuttingListConvertJointTerminal? model = BaseParameter?.BaseModel;
            if (model == null)
            {
                return CreateValidationResult("Thiếu dữ liệu Joint Terminal.");
            }

            string? validationMessage = ValidateAndNormalizeCode(model);
            if (validationMessage != null)
            {
                return CreateValidationResult(validationMessage);
            }

            if (model.ID <= 0)
            {
                model.Active = true;
            }

            bool hasDuplicateCode = await _BOMCuttingListConvertJointTerminalRepository
                .GetByCondition(o => o.ID != model.ID && o.Code == model.Code)
                .AnyAsync();
            if (hasDuplicateCode)
            {
                return CreateValidationResult("Mã Joint Terminal đã tồn tại.");
            }

            return await base.SaveAsync(BaseParameter);
        }

        private static string? ValidateAndNormalizeCode(BOMCuttingListConvertJointTerminal model)
        {
            model.Code = model.Code?.Trim();
            return string.IsNullOrWhiteSpace(model.Code)
                ? "Vui lòng nhập mã Joint Terminal."
                : null;
        }

        private static BaseResult<BOMCuttingListConvertJointTerminal> CreateValidationResult(string message)
        {
            return new BaseResult<BOMCuttingListConvertJointTerminal>
            {
                StatusCode = 400,
                Message = message
            };
        }

        public async Task<BaseResult<BOMCuttingListConvertJointTerminal>> ImportFromExcelAsync(Stream fileStream, long? membershipID)
        {
            var result = new BaseResult<BOMCuttingListConvertJointTerminal>();
            var ListImport = new List<BOMCuttingListConvertJointTerminal>();
            var ListCode = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var Package = new ExcelPackage(fileStream))
            {
                if (Package.Workbook.Worksheets.Count == 0 || Package.Workbook.Worksheets[0].Dimension == null)
                {
                    return CreateValidationResult("File Excel không có dữ liệu.");
                }

                var Worksheet = Package.Workbook.Worksheets[0];
                for (int Row = 2; Row <= Worksheet.Dimension.Rows; Row++)
                {
                    string Code = Worksheet.Cells[Row, 1].Text.Trim();
                    string Description = Worksheet.Cells[Row, 2].Text.Trim();
                    if (string.IsNullOrWhiteSpace(Code) && string.IsNullOrWhiteSpace(Description)) continue;
                    if (string.IsNullOrWhiteSpace(Code))
                    {
                        return CreateValidationResult($"Dòng {Row}: thiếu Code.");
                    }
                    if (!ListCode.Add(Code))
                    {
                        return CreateValidationResult($"Dòng {Row}: Code '{Code}' bị trùng trong file.");
                    }
                    ListImport.Add(new BOMCuttingListConvertJointTerminal { Code = Code, Description = Description });
                }
            }

            if (ListImport.Count == 0)
            {
                return CreateValidationResult("File Excel không có dòng dữ liệu để nhập.");
            }

            result.Count = await _BOMCuttingListConvertJointTerminalRepository.SaveImportRowsAsync(ListImport, membershipID);
            result.StatusCode = 200;
            result.Message = $"Đã nhập {ListImport.Count} dòng Joint Terminal.";
            return result;
        }

        public async Task<BaseResult<BOMCuttingListConvertJointTerminal>> ExportToExcelAsync(
            BaseParameter<BOMCuttingListConvertJointTerminal> BaseParameter)
        {
            var result = new BaseResult<BOMCuttingListConvertJointTerminal>();
            string Search = BaseParameter?.SearchString?.Trim() ?? string.Empty;
            var Query = _BOMCuttingListConvertJointTerminalRepository.DbSet().AsNoTracking();
            if (!string.IsNullOrEmpty(Search))
            {
                Query = Query.Where(o => (o.Code != null && o.Code.Contains(Search)) ||
                    (o.Description != null && o.Description.Contains(Search)));
            }
            var ListExport = await Query.OrderBy(o => o.SortOrder).ThenBy(o => o.Code).ToListAsync();
            using var Package = new ExcelPackage();
            var Worksheet = Package.Workbook.Worksheets.Add("Joint Terminal");
            Worksheet.Cells[1, 1].Value = "Code";
            Worksheet.Cells[1, 2].Value = "Description";
            for (int Index = 0; Index < ListExport.Count; Index++)
            {
                Worksheet.Cells[Index + 2, 1].Value = ListExport[Index].Code;
                Worksheet.Cells[Index + 2, 2].Value = ListExport[Index].Description;
            }
            Worksheet.Cells[Worksheet.Dimension.Address].AutoFitColumns();
            string FileName = "BOMCuttingListConvertJointTerminal_" + GlobalHelper.InitializationDateTimeCode + ".xlsx";
            string PhysicalPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download);
            Directory.CreateDirectory(PhysicalPath);
            Package.SaveAs(new FileInfo(Path.Combine(PhysicalPath, FileName)));
            result.StatusCode = 200;
            result.Count = ListExport.Count;
            result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + FileName;
            return result;
        }
    }
}
