namespace Service.Implement
{
    public class EAMLookupCategoryService : BaseService<EAMLookupCategory, IEAMLookupCategoryRepository>, IEAMLookupCategoryService
    {
        private readonly IEAMLookupCategoryRepository _EAMLookupCategoryRepository;
        public EAMLookupCategoryService(IEAMLookupCategoryRepository EAMLookupCategoryRepository) : base(EAMLookupCategoryRepository)
        {
            _EAMLookupCategoryRepository = EAMLookupCategoryRepository;
        }
        public override void InitializationSave(EAMLookupCategory model)
        {
            BaseInitialization(model);
        }
        public override async Task<BaseResult<EAMLookupCategory>> SaveAsync(BaseParameter<EAMLookupCategory> BaseParameter)
        {
            var result = new BaseResult<EAMLookupCategory>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                // FIX BUG #13: ParentID is a self-referencing FK; reject unknown/self parents
                // so categories are not left pointing at non-existent rows.
                var lc = BaseParameter.BaseModel;
                if (lc.ParentID.HasValue && lc.ParentID.Value > 0)
                {
                    var parent = _EAMLookupCategoryRepository.GetByID(lc.ParentID.Value);
                    if (parent == null || parent.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Parent category with ID {lc.ParentID.Value} does not exist.";
                        return result;
                    }
                    if (lc.ID > 0 && lc.ParentID.Value == lc.ID)
                    {
                        result.StatusCode = 400;
                        result.Message = "Validation failed: a category cannot be its own parent.";
                        return result;
                    }
                }
                else if (lc.ParentID.HasValue && lc.ParentID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: ParentID cannot be negative.";
                    return result;
                }
                bool IsSave = true;
                if (string.IsNullOrEmpty(BaseParameter.BaseModel.Code) && string.IsNullOrEmpty(BaseParameter.BaseModel.Name))
                {
                    IsSave = false;
                }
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
        public override async Task<BaseResult<EAMLookupCategory>> GetBySearchStringToListAsync(BaseParameter<EAMLookupCategory> BaseParameter)
        {
            var result = new BaseResult<EAMLookupCategory>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o =>
                    (!string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.Name) && o.Name.Contains(BaseParameter.SearchString))
                ).ToListAsync();
            }
            return result;
        }
    }
}
