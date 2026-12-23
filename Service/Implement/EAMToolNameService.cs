namespace Service.Implement
{
    /// <summary>
    /// Quản lý các tên bổ sung của khuôn do ME đặt (bảng EAMToolName, quan hệ 1-N với EAMTool).
    /// Không đụng tới dữ liệu đồng bộ MES trên bảng EAMTool.
    /// </summary>
    public class EAMToolNameService : BaseService<EAMToolName, IEAMToolNameRepository>, IEAMToolNameService
    {
        /// <summary>Whitelist loại tên — giữ đồng bộ với dropdown ở Angular (ToolName.model.ts).</summary>
        private static readonly string[] NameTypes = { "ME", "English", "Product", "Customer", "Other" };

        /// <summary>Whitelist ngôn ngữ.</summary>
        private static readonly string[] Languages = { "vi", "en", "ko" };

        private readonly IEAMToolNameRepository _EAMToolNameRepository;
        private readonly IEAMToolRepository _EAMToolRepository;

        public EAMToolNameService(
            IEAMToolNameRepository EAMToolNameRepository,
            IEAMToolRepository EAMToolRepository) : base(EAMToolNameRepository)
        {
            _EAMToolNameRepository = EAMToolNameRepository;
            _EAMToolRepository = EAMToolRepository;
        }

        public List<string> GetNameTypeList() => NameTypes.ToList();

        public List<string> GetLanguageList() => Languages.ToList();

        public override void InitializationSave(EAMToolName model)
        {
            base.InitializationSave(model);
            // NameValue là nguồn duy nhất của tên; BaseModel.Name/Display được mirror để
            // các tiện ích dùng chung (tìm kiếm, hiển thị) vẫn hoạt động.
            model.Name = model.NameValue;
            model.Display = model.NameValue;
        }

        public override async Task<BaseResult<EAMToolName>> SaveAsync(BaseParameter<EAMToolName> BaseParameter)
        {
            var result = new BaseResult<EAMToolName>();
            if (BaseParameter?.BaseModel == null)
            {
                result.StatusCode = 400;
                result.Message = "Invalid request: BaseParameter or BaseModel is null.";
                return result;
            }

            var model = BaseParameter.BaseModel;

            // Xóa mềm chỉ cần ID và Active=false; không yêu cầu gửi lại toàn bộ dữ liệu tên.
            if (model.ID > 0 && model.Active == false)
            {
                var existing = await _EAMToolNameRepository
                    .GetByCondition(o => o.ID == model.ID && o.Active == true)
                    .FirstOrDefaultAsync();
                if (existing == null)
                {
                    result.StatusCode = 404;
                    result.Message = "Tool name not found.";
                    return result;
                }

                var ownerTool = existing.ToolID.HasValue
                    ? await _EAMToolRepository.GetByCondition(o =>
                        o.ID == existing.ToolID.Value && o.CompanyID == GlobalHelper.CompanyID)
                        .FirstOrDefaultAsync()
                    : null;
                if (ownerTool == null)
                {
                    result.StatusCode = 404;
                    result.Message = "Tool name not found in the current company.";
                    return result;
                }

                existing.Active = false;
                existing.UpdateUserName = model.UpdateUserName;
                existing.UpdateDate = DateTime.Now;
                result.Count = await _EAMToolNameRepository.UpdateAsync(existing);
                result.BaseModel = existing;
                result.StatusCode = 200;
                return result;
            }

            InitializationSave(model);

            // ── Validate ─────────────────────────────────────────────
            if (!model.ToolID.HasValue || model.ToolID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: ToolID is required.";
                return result;
            }
            var tool = await _EAMToolRepository.GetByCondition(o =>
                o.ID == model.ToolID.Value && o.CompanyID == GlobalHelper.CompanyID)
                .FirstOrDefaultAsync();
            if (tool == null)
            {
                result.StatusCode = 400;
                result.Message = $"Validation failed: Tool with ID {model.ToolID.Value} does not exist in the current company.";
                return result;
            }

            model.CompanyID = tool.CompanyID;
            model.CompanyName = tool.CompanyName;

            model.NameType = NormalizeNameType(model.NameType);
            if (model.NameType == null)
            {
                result.StatusCode = 400;
                result.Message = $"Validation failed: NameType must be one of {string.Join(", ", NameTypes)}.";
                return result;
            }

            model.Language = NormalizeLanguage(model.Language);
            if (model.Language == null)
            {
                result.StatusCode = 400;
                result.Message = $"Validation failed: Language must be one of {string.Join(", ", Languages)}.";
                return result;
            }

            model.NameValue = model.NameValue?.Trim();
            if (string.IsNullOrWhiteSpace(model.NameValue))
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: Name is required.";
                return result;
            }
            if (model.NameValue.Length > 200)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: Name is too long (max 200).";
                return result;
            }

            // Một khuôn không được có 2 dòng trùng (cùng loại + cùng ngôn ngữ + cùng nội dung).
            var duplicated = await _EAMToolNameRepository.GetByCondition(o =>
                o.Active == true
                && o.ToolID == model.ToolID
                && o.NameType == model.NameType
                && o.Language == model.Language
                && o.NameValue == model.NameValue
                && o.ID != model.ID).AnyAsync();
            if (duplicated)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: This name already exists for the tool.";
                return result;
            }

            model.Active = true;
            model.Code = tool.Code;

            // ── Ghi ──────────────────────────────────────────────────
            var saved = model.ID > 0
                ? await UpdateAsync(BaseParameter)
                : await AddAsync(BaseParameter);

            // Mỗi (ToolID, NameType) chỉ có đúng một tên chính.
            var savedId = saved.BaseModel?.ID ?? 0;
            if (saved.StatusCode == 200 && model.IsPrimary == true && savedId > 0)
            {
                await _EAMToolNameRepository.ResetPrimaryAsync(model.ToolID.Value, model.NameType!, savedId);
            }

            return saved;
        }

        public override async Task<BaseResult<EAMToolName>> GetBySearchStringToListAsync(BaseParameter<EAMToolName> BaseParameter)
        {
            var result = new BaseResult<EAMToolName>();
            var keyword = BaseParameter?.SearchString?.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                result.List = await GetByCondition(o => o.Active == true
                    && ((!string.IsNullOrEmpty(o.NameValue) && o.NameValue.Contains(keyword))
                     || (!string.IsNullOrEmpty(o.NameType) && o.NameType.Contains(keyword))))
                    .OrderBy(o => o.SortOrder).ThenBy(o => o.ID).ToListAsync();
            }
            return result;
        }

        public virtual async Task<BaseResult<EAMToolName>> GetByToolIDToListAsync(BaseParameter<EAMToolName> BaseParameter)
        {
            var result = new BaseResult<EAMToolName>();
            result.List = new List<EAMToolName>();
            var toolID = BaseParameter?.BaseModel?.ToolID ?? 0;
            if (toolID > 0 && await IsToolInCurrentCompanyAsync(toolID))
            {
                result.List = await GetByCondition(o => o.Active == true && o.ToolID == toolID)
                    .OrderBy(o => o.SortOrder).ThenBy(o => o.ID).ToListAsync();
            }
            result.StatusCode = 200;
            return result;
        }

        public async Task<List<EAMToolName>> GetByToolIDsToListAsync(IEnumerable<long> toolIDs)
        {
            var ids = toolIDs?.Where(id => id > 0).Distinct().ToList() ?? new List<long>();
            if (ids.Count == 0) return new List<EAMToolName>();

            var companyToolIds = _EAMToolRepository.GetByCondition(t =>
                    t.CompanyID == GlobalHelper.CompanyID && ids.Contains(t.ID))
                .Select(t => t.ID);

            return await GetByCondition(o => o.Active == true
                    && o.ToolID.HasValue
                    && companyToolIds.Contains(o.ToolID.Value))
                .OrderBy(o => o.SortOrder).ThenBy(o => o.ID).ToListAsync();
        }

        private async Task<bool> IsToolInCurrentCompanyAsync(long toolID)
        {
            return await _EAMToolRepository.GetByCondition(t =>
                    t.ID == toolID && t.CompanyID == GlobalHelper.CompanyID)
                .AnyAsync();
        }

        private static string? NormalizeNameType(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var trimmed = value.Trim();
            return NameTypes.FirstOrDefault(x => string.Equals(x, trimmed, StringComparison.OrdinalIgnoreCase));
        }

        private static string? NormalizeLanguage(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "vi";
            var trimmed = value.Trim();
            return Languages.FirstOrDefault(x => string.Equals(x, trimmed, StringComparison.OrdinalIgnoreCase));
        }
    }
}
