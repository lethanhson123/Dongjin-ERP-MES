namespace Service.Implement
{
    public class EAMAssetDescriptionService : BaseService<EAMAssetDescription, IEAMAssetDescriptionRepository>, IEAMAssetDescriptionService
    {
        private readonly IEAMAssetDescriptionRepository _EAMAssetDescriptionRepository;
        private readonly IEAMLookupItemRepository _EAMLookupItemRepository;
        private readonly IEAMAssetRepository _EAMAssetRepository;

        public EAMAssetDescriptionService(
            IEAMAssetDescriptionRepository EAMAssetDescriptionRepository,
            IEAMLookupItemRepository EAMLookupItemRepository,
            IEAMAssetRepository EAMAssetRepository)
            : base(EAMAssetDescriptionRepository)
        {
            _EAMAssetDescriptionRepository = EAMAssetDescriptionRepository;
            _EAMLookupItemRepository = EAMLookupItemRepository;
            _EAMAssetRepository = EAMAssetRepository;
        }

        /// <summary>Fill DetailTypeName from EAMLookupItem when it is missing.</summary>
        private void PopulateDetailTypeName(EAMAssetDescription model)
        {
            if (string.IsNullOrEmpty(model.DetailTypeName) && model.DetailTypeID > 0)
            {
                var item = _EAMLookupItemRepository.GetByID(model.DetailTypeID.Value);
                if (item != null) model.DetailTypeName = item.Name;
            }
        }

        public override async Task<BaseResult<EAMAssetDescription>> SaveAsync(BaseParameter<EAMAssetDescription> BaseParameter)
        {
            var result = new BaseResult<EAMAssetDescription>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                // FIX BUG #12: AssetDescription accepted non-existent AssetID/DetailTypeID
                // and persisted orphan rows. Validate references before saving.
                var m = BaseParameter.BaseModel;
                if (m.AssetID.HasValue && m.AssetID.Value > 0)
                {
                    var asset = _EAMAssetRepository.GetByID(m.AssetID.Value);
                    if (asset == null || asset.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Asset with ID {m.AssetID.Value} does not exist.";
                        return result;
                    }
                }
                if (m.AssetID.HasValue && m.AssetID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: AssetID cannot be negative.";
                    return result;
                }
                if (m.DetailTypeID.HasValue && m.DetailTypeID.Value > 0)
                {
                    var dt = _EAMLookupItemRepository.GetByID(m.DetailTypeID.Value);
                    if (dt == null || dt.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: DetailType lookup item with ID {m.DetailTypeID.Value} does not exist.";
                        return result;
                    }
                }
                if (m.DetailTypeID.HasValue && m.DetailTypeID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: DetailTypeID cannot be negative.";
                    return result;
                }
                if (!string.IsNullOrEmpty(m.Value) && m.Value.Length > 4000)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Value is too long (max 4000).";
                    return result;
                }
                if (BaseParameter.BaseModel.ID > 0)
                    result = await UpdateAsync(BaseParameter);
                else
                    result = await AddAsync(BaseParameter);
            }
            return result;
        }

        public override async Task<BaseResult<EAMAssetDescription>> GetBySearchStringToListAsync(BaseParameter<EAMAssetDescription> BaseParameter)
        {
            var result = new BaseResult<EAMAssetDescription>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o => o.Active == true &&
                    ((!string.IsNullOrEmpty(o.DetailTypeName) && o.DetailTypeName.Contains(BaseParameter.SearchString)) ||
                     (!string.IsNullOrEmpty(o.Value) && o.Value.Contains(BaseParameter.SearchString)))
                ).OrderBy(o => o.SortOrder).ThenByDescending(o => o.ID).ToListAsync();
                foreach (var item in result.List) PopulateDetailTypeName(item);
            }
            return result;
        }

        public virtual async Task<BaseResult<EAMAssetDescription>> GetByAssetIDToListAsync(BaseParameter<EAMAssetDescription> BaseParameter)
        {
            var result = new BaseResult<EAMAssetDescription>();
            result.List = new List<EAMAssetDescription>();
            if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.AssetID > 0)
            {
                var assetId = BaseParameter.BaseModel.AssetID;
                result.List = await GetByCondition(o => o.Active == true && o.AssetID == assetId)
                    .OrderBy(o => o.SortOrder).ThenByDescending(o => o.ID).ToListAsync();
                foreach (var item in result.List) PopulateDetailTypeName(item);
            }
            return result;
        }
    }
}
