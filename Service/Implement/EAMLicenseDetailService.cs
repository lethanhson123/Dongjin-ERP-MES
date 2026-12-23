namespace Service.Implement
{
    public class EAMLicenseDetailService : BaseService<EAMLicenseDetail, IEAMLicenseDetailRepository>, IEAMLicenseDetailService
    {
        private readonly IEAMLicenseDetailRepository _EAMLicenseDetailRepository;
        private readonly IEAMAssetRepository _EAMAssetRepository;
        private readonly IEAMLookupItemRepository _EAMLookupItemRepository;

        public EAMLicenseDetailService(
            IEAMLicenseDetailRepository EAMLicenseDetailRepository,
            IEAMAssetRepository EAMAssetRepository,
            IEAMLookupItemRepository EAMLookupItemRepository)
            : base(EAMLicenseDetailRepository)
        {
            _EAMLicenseDetailRepository = EAMLicenseDetailRepository;
            _EAMAssetRepository = EAMAssetRepository;
            _EAMLookupItemRepository = EAMLookupItemRepository;
        }

        private void PopulateLookupNames(EAMLicenseDetail model)
        {
            if (model.ApplicationID > 0)
            {
                var item = _EAMLookupItemRepository.GetByID(model.ApplicationID.Value);
                if (item != null) model.ApplicationName = item.Name;
            }
            if (model.LicenseID > 0)
            {
                var item = _EAMLookupItemRepository.GetByID(model.LicenseID.Value);
                if (item != null) model.LicenseName = item.Name;
            }
            if (model.VenderID > 0)
            {
                var item = _EAMLookupItemRepository.GetByID(model.VenderID.Value);
                if (item != null) model.VenderName = item.Name;
            }
            if (model.LicenseType > 0)
            {
                var item = _EAMLookupItemRepository.GetByID(model.LicenseType.Value);
                if (item != null) model.LicenseTypeName = item.Name;
            }
            if (model.Status > 0)
            {
                var item = _EAMLookupItemRepository.GetByID(model.Status.Value);
                if (item != null) model.StatusName = item.Name;
            }
        }

        public override async Task<BaseResult<EAMLicenseDetail>> SaveAsync(BaseParameter<EAMLicenseDetail> BaseParameter)
        {
            var result = new BaseResult<EAMLicenseDetail>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                // FIX BUG #10: LicenseDetail accepted non-existent FK (AssetID/LicenseID/
                // ApplicationID/VenderID/Status) and persisted orphan rows. Validate them.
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
                if (m.LicenseID.HasValue && m.LicenseID.Value > 0)
                {
                    var lic = _EAMLookupItemRepository.GetByID(m.LicenseID.Value);
                    if (lic == null || lic.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: License lookup item with ID {m.LicenseID.Value} does not exist.";
                        return result;
                    }
                }
                if (m.ApplicationID.HasValue && m.ApplicationID.Value > 0)
                {
                    var app = _EAMLookupItemRepository.GetByID(m.ApplicationID.Value);
                    if (app == null || app.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Application lookup item with ID {m.ApplicationID.Value} does not exist.";
                        return result;
                    }
                }
                if (m.VenderID.HasValue && m.VenderID.Value > 0)
                {
                    var ven = _EAMLookupItemRepository.GetByID(m.VenderID.Value);
                    if (ven == null || ven.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Vender lookup item with ID {m.VenderID.Value} does not exist.";
                        return result;
                    }
                }
                if (m.LicenseType.HasValue && m.LicenseType.Value > 0)
                {
                    var lt = _EAMLookupItemRepository.GetByID(m.LicenseType.Value);
                    if (lt == null || lt.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: LicenseType lookup item with ID {m.LicenseType.Value} does not exist.";
                        return result;
                    }
                }
                if (m.Status.HasValue && m.Status.Value > 0)
                {
                    var stt = _EAMLookupItemRepository.GetByID(m.Status.Value);
                    if (stt == null || stt.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Status lookup item with ID {m.Status.Value} does not exist.";
                        return result;
                    }
                }
                if (m.AssetID.HasValue && m.AssetID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: AssetID cannot be negative.";
                    return result;
                }
                if (!string.IsNullOrEmpty(m.LicenseKey) && m.LicenseKey.Length > 1000)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: LicenseKey is too long (max 1000).";
                    return result;
                }
                if (BaseParameter.BaseModel.ID > 0)
                    result = await UpdateAsync(BaseParameter);
                else
                    result = await AddAsync(BaseParameter);
            }
            return result;
        }

        public override async Task<BaseResult<EAMLicenseDetail>> GetBySearchStringToListAsync(BaseParameter<EAMLicenseDetail> BaseParameter)
        {
            var result = new BaseResult<EAMLicenseDetail>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o => o.Active == true &&
                    ((!string.IsNullOrEmpty(o.LicenseKey) && o.LicenseKey.Contains(BaseParameter.SearchString)) ||
                     (!string.IsNullOrEmpty(o.Version) && o.Version.Contains(BaseParameter.SearchString)))
                ).OrderByDescending(o => o.ID).ToListAsync();
                foreach (var item in result.List) PopulateLookupNames(item);
            }
            return result;
        }

        public virtual async Task<BaseResult<EAMLicenseDetail>> GetByAssetIDToListAsync(BaseParameter<EAMLicenseDetail> BaseParameter)
        {
            var result = new BaseResult<EAMLicenseDetail>();
            result.List = new List<EAMLicenseDetail>();
            if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.AssetID > 0)
            {
                result.List = await GetByCondition(o => o.Active == true && o.AssetID == BaseParameter.BaseModel.AssetID).OrderByDescending(o => o.ID).ToListAsync();
                foreach (var item in result.List) PopulateLookupNames(item);
            }
            return result;
        }

        public virtual async Task<BaseResult<EAMLicenseDetail>> GetAllWithDetailsAsync()
        {
            var result = new BaseResult<EAMLicenseDetail>();
            result.List = await GetByCondition(o => o.Active == true).OrderByDescending(o => o.ID).ToListAsync();
            foreach (var item in result.List) PopulateLookupNames(item);
            return result;
        }
    }
}
