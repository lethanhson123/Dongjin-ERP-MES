namespace Service.Implement
{
    public class EAMRepairPartService : BaseService<EAMRepairPart, IEAMRepairPartRepository>, IEAMRepairPartService
    {
        private readonly IEAMRepairPartRepository _EAMRepairPartRepository;
        private readonly IEAMSparePartRepository _EAMSparePartRepository;
        private readonly IEAMAssetRepairRepository _EAMAssetRepairRepository;
        public EAMRepairPartService(IEAMRepairPartRepository EAMRepairPartRepository, IEAMSparePartRepository EAMSparePartRepository, IEAMAssetRepairRepository EAMAssetRepairRepository) : base(EAMRepairPartRepository)
        {
            _EAMRepairPartRepository = EAMRepairPartRepository;
            _EAMSparePartRepository = EAMSparePartRepository;
            _EAMAssetRepairRepository = EAMAssetRepairRepository;
        }
        public override void InitializationSave(EAMRepairPart model)
        {
            BaseInitialization(model);
            if (model.SparePartID > 0 && string.IsNullOrEmpty(model.SparePartName))
            {
                var SparePart = _EAMSparePartRepository.GetByID(model.SparePartID.Value);
                if (SparePart != null && SparePart.ID > 0)
                {
                    model.SparePartName = SparePart.Name;
                }
            }
        }
        public override async Task<BaseResult<EAMRepairPart>> SaveAsync(BaseParameter<EAMRepairPart> BaseParameter)
        {
            var result = new BaseResult<EAMRepairPart>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                // FIX BUG #11: RepairPart accepted non-existent RepairID/SparePartID and
                // persisted orphan rows. Validate referenced entities before saving.
                var m = BaseParameter.BaseModel;
                if (m.RepairID.HasValue && m.RepairID.Value > 0)
                {
                    var repair = _EAMAssetRepairRepository.GetByID(m.RepairID.Value);
                    if (repair == null || repair.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Repair with ID {m.RepairID.Value} does not exist.";
                        return result;
                    }
                }
                if (m.RepairID.HasValue && m.RepairID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: RepairID cannot be negative.";
                    return result;
                }
                if (m.SparePartID.HasValue && m.SparePartID.Value > 0)
                {
                    var sp = _EAMSparePartRepository.GetByID(m.SparePartID.Value);
                    if (sp == null || sp.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: SparePart with ID {m.SparePartID.Value} does not exist.";
                        return result;
                    }
                }
                if (m.SparePartID.HasValue && m.SparePartID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: SparePartID cannot be negative.";
                    return result;
                }
                if (m.Quantity.HasValue && m.Quantity.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Quantity cannot be negative.";
                    return result;
                }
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
        public override async Task<BaseResult<EAMRepairPart>> GetBySearchStringToListAsync(BaseParameter<EAMRepairPart> BaseParameter)
        {
            var result = new BaseResult<EAMRepairPart>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o =>
                    (!string.IsNullOrEmpty(o.SparePartName) && o.SparePartName.Contains(BaseParameter.SearchString))
                ).ToListAsync();
            }
            return result;
        }
    }
}
