namespace Service.Implement
{
    public class EAMAssetService : BaseService<EAMAsset, IEAMAssetRepository>, IEAMAssetService
    {
        private readonly IEAMAssetRepository _EAMAssetRepository;
        private readonly IEAMLookupCategoryRepository _EAMLookupCategoryRepository;
        private readonly IEAMLookupItemRepository _EAMLookupItemRepository;
        public EAMAssetService(IEAMAssetRepository EAMAssetRepository, IEAMLookupCategoryRepository EAMLookupCategoryRepository, IEAMLookupItemRepository EAMLookupItemRepository) : base(EAMAssetRepository)
        {
            _EAMAssetRepository = EAMAssetRepository;
            _EAMLookupCategoryRepository = EAMLookupCategoryRepository;
            _EAMLookupItemRepository = EAMLookupItemRepository;
        }
        public override void InitializationSave(EAMAsset model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.Code = model.Code ?? model.AssetCode;
            model.Name = model.Name ?? model.AssetCode;
        }
        public override async Task<BaseResult<EAMAsset>> SaveAsync(BaseParameter<EAMAsset> BaseParameter)
        {
            var result = new BaseResult<EAMAsset>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                // FIX BUG #2: GroupID is a lookup category FK; reject unknown IDs so assets
                // do not end up orphaned/invisible to grouped filters.
                if (BaseParameter.BaseModel.GroupID.HasValue && BaseParameter.BaseModel.GroupID.Value > 0)
                {
                    var grp = _EAMLookupItemRepository.GetByID(BaseParameter.BaseModel.GroupID.Value);
                    if (grp == null || grp.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Asset group (lookup category) with ID {BaseParameter.BaseModel.GroupID.Value} does not exist.";
                        return result;
                    }
                }
                else if (BaseParameter.BaseModel.GroupID.HasValue && BaseParameter.BaseModel.GroupID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: GroupID cannot be negative.";
                    return result;
                }

                // FIX (edge case): reject a status outside the known set, otherwise an asset
                // becomes invisible to every status filter/KPI. Empty means "unset" -> allowed.
                if (!string.IsNullOrWhiteSpace(BaseParameter.BaseModel.Status))
                {
                    var allowedStatuses = new[]
                    {
                        "in_stock", "in_use", "normal", "maintenance",
                        "in_repair", "out_of_service", "proposed_disposal", "disposed"
                    };
                    if (!allowedStatuses.Contains(BaseParameter.BaseModel.Status.Trim().ToLowerInvariant()))
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: '{BaseParameter.BaseModel.Status}' is not a valid asset status.";
                        return result;
                    }
                }

                // FIX (edge case): DepreciationMonths is a duration in months; a negative
                // value is meaningless and would corrupt depreciation math downstream.
                if (BaseParameter.BaseModel.DepreciationMonths.HasValue && BaseParameter.BaseModel.DepreciationMonths.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: DepreciationMonths cannot be negative.";
                    return result;
                }

                if (BaseParameter.BaseModel.ID > 0)
                {
                    // Update / xóa mềm (Active=false): chỉ cần ID, không bắt buộc Code/AssetCode.
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    // Tạo mới: bắt buộc phải có Code hoặc AssetCode để định danh tài sản.
                    if (string.IsNullOrEmpty(BaseParameter.BaseModel.AssetCode) && string.IsNullOrEmpty(BaseParameter.BaseModel.Code))
                    {
                        result.StatusCode = 400;
                        result.Message = "Validation failed: Code or AssetCode is required.";
                        return result;
                    }
                    // FIX: prevent duplicate asset identifiers (previously unguarded).
                    var dupCode = !string.IsNullOrWhiteSpace(BaseParameter.BaseModel.Code) ? BaseParameter.BaseModel.Code.Trim() : null;
                    var dupAssetCode = !string.IsNullOrWhiteSpace(BaseParameter.BaseModel.AssetCode) ? BaseParameter.BaseModel.AssetCode.Trim() : null;
                    if ((dupCode != null || dupAssetCode != null) &&
                        GetByCondition(o => o.Active == true &&
                            ((dupCode != null && o.Code == dupCode) || (dupAssetCode != null && o.AssetCode == dupAssetCode))).Any())
                    {
                        result.StatusCode = 400;
                        result.Message = "Validation failed: An asset with the same Code or AssetCode already exists.";
                        return result;
                    }
                    result = await AddAsync(BaseParameter);
                }
            }
            return result;
        }
        public override async Task<BaseResult<EAMAsset>> GetBySearchStringToListAsync(BaseParameter<EAMAsset> BaseParameter)
        {
            var result = new BaseResult<EAMAsset>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o =>
                    (!string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.Name) && o.Name.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.AssetCode) && o.AssetCode.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.SerialNumber) && o.SerialNumber.Contains(BaseParameter.SearchString))
                ).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMAsset>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMAsset> BaseParameter)
        {
            var result = new BaseResult<EAMAsset>();
            result.List = new List<EAMAsset>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID &&
                    ((!string.IsNullOrEmpty(o.Code) && o.Code.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.Name) && o.Name.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.AssetCode) && o.AssetCode.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.SerialNumber) && o.SerialNumber.ToLower().Contains(BaseParameter.SearchString.ToLower())))
                ).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.CreateDate).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMAsset>> GetByCompanyID_PageAndPageSizeToListAsync(BaseParameter<EAMAsset> BaseParameter)
        {
            var result = new BaseResult<EAMAsset>();
            result.List = new List<EAMAsset>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.Page > -1 && BaseParameter.PageSize > -1)
            {
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID)
                    .OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.CreateDate)
                    .Skip(BaseParameter.Page.Value * BaseParameter.PageSize.Value)
                    .Take(BaseParameter.PageSize.Value).ToListAsync();
            }
            return result;
        }
        public string GetNextCode(string prefix)
        {
            var maxCode = _EAMAssetRepository.DbSet()
                .AsNoTracking()
                .Where(o => o.Active == true && o.DjgCode != null && o.DjgCode.StartsWith(prefix))
                .Select(o => o.DjgCode)
                .OrderByDescending(o => o)
                .FirstOrDefault();
            int nextSeq = 1;
            if (!string.IsNullOrEmpty(maxCode) && maxCode.Length > prefix.Length)
            {
                var seqStr = maxCode.Substring(prefix.Length);
                if (int.TryParse(seqStr, out int lastSeq))
                    nextSeq = lastSeq + 1;
            }
            return $"{prefix}{nextSeq:D4}";
        }
    }
}
