namespace Service.Implement
{
    public class EAMAssetBomService : BaseService<EAMAssetBom, IEAMAssetBomRepository>, IEAMAssetBomService
    {
        private readonly IEAMAssetBomRepository _EAMAssetBomRepository;
        private readonly IEAMAssetRepository _EAMAssetRepository;
        private readonly IEAMSparePartRepository _EAMSparePartRepository;
        public EAMAssetBomService(IEAMAssetBomRepository EAMAssetBomRepository, IEAMAssetRepository EAMAssetRepository, IEAMSparePartRepository EAMSparePartRepository) : base(EAMAssetBomRepository)
        {
            _EAMAssetBomRepository = EAMAssetBomRepository;
            _EAMAssetRepository = EAMAssetRepository;
            _EAMSparePartRepository = EAMSparePartRepository;
        }
        public override void InitializationSave(EAMAssetBom model)
        {
            BaseInitialization(model);
            if (model.AssetID > 0 && string.IsNullOrEmpty(model.AssetName))
            {
                var Asset = _EAMAssetRepository.GetByID(model.AssetID.Value);
                if (Asset != null && Asset.ID > 0)
                {
                    model.AssetName = Asset.Name;
                }
            }
            if (model.SparePartID > 0 && string.IsNullOrEmpty(model.SparePartName))
            {
                var SparePart = _EAMSparePartRepository.GetByID(model.SparePartID.Value);
                if (SparePart != null && SparePart.ID > 0)
                {
                    model.SparePartName = SparePart.Name;
                }
            }
        }
        public override async Task<BaseResult<EAMAssetBom>> SaveAsync(BaseParameter<EAMAssetBom> BaseParameter)
        {
            var result = new BaseResult<EAMAssetBom>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                bool IsSave = true;
                if (IsSave == true)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        result = await UpdateAsync(BaseParameter);
                    }
                    else
                    {
                        result = await AddAsync(BaseParameter);
                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<EAMAssetBom>> GetBySearchStringToListAsync(BaseParameter<EAMAssetBom> BaseParameter)
        {
            var result = new BaseResult<EAMAssetBom>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o => o.Active == true &&
                    ((!string.IsNullOrEmpty(o.AssetName) && o.AssetName.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.SparePartName) && o.SparePartName.Contains(BaseParameter.SearchString)))
                ).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMAssetBom>> GetByAssetIDToListAsync(BaseParameter<EAMAssetBom> BaseParameter)
        {
            var result = new BaseResult<EAMAssetBom>();
            result.List = new List<EAMAssetBom>();
            if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.AssetID > 0)
            {
                result.List = await GetByCondition(o => o.Active == true && o.AssetID == BaseParameter.BaseModel.AssetID).ToListAsync();
                // Populate SparePartName for display
                foreach (var bom in result.List)
                {
                    if (bom.SparePartID > 0 && string.IsNullOrEmpty(bom.SparePartName))
                    {
                        var sp = _EAMSparePartRepository.GetByID(bom.SparePartID.Value);
                        if (sp != null) bom.SparePartName = sp.Name;
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMAssetBom>> GetAllWithDetailsAsync()
        {
            var result = new BaseResult<EAMAssetBom>();
            result.List = await GetByCondition(o => o.Active == true).ToListAsync();
            foreach (var bom in result.List)
            {
                if (bom.AssetID > 0 && string.IsNullOrEmpty(bom.AssetName))
                {
                    var asset = _EAMAssetRepository.GetByID(bom.AssetID.Value);
                    if (asset != null) bom.AssetName = asset.Name;
                }
                if (bom.SparePartID > 0 && string.IsNullOrEmpty(bom.SparePartName))
                {
                    var sp = _EAMSparePartRepository.GetByID(bom.SparePartID.Value);
                    if (sp != null) bom.SparePartName = sp.Name;
                }
            }
            return result;
        }
    }
}
