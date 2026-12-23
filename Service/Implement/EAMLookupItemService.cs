namespace Service.Implement
{
    public class EAMLookupItemService : BaseService<EAMLookupItem, IEAMLookupItemRepository>, IEAMLookupItemService
    {
        private readonly IEAMLookupItemRepository _EAMLookupItemRepository;
        public EAMLookupItemService(IEAMLookupItemRepository EAMLookupItemRepository) : base(EAMLookupItemRepository)
        {
            _EAMLookupItemRepository = EAMLookupItemRepository;
        }
        public override void InitializationSave(EAMLookupItem model)
        {
            BaseInitialization(model);
        }
        public override async Task<BaseResult<EAMLookupItem>> SaveAsync(BaseParameter<EAMLookupItem> BaseParameter)
        {
            var result = new BaseResult<EAMLookupItem>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                // FIX: previously, empty Code+Name silently returned StatusCode 200
                // ("success") without saving anything, misleading the user. Return a real error.
                if (string.IsNullOrWhiteSpace(BaseParameter.BaseModel.Code) && string.IsNullOrWhiteSpace(BaseParameter.BaseModel.Name))
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Code or Name is required.";
                    return result;
                }
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    result = await AddAsync(BaseParameter);
                }
            }
            return result;
        }
        public override async Task<BaseResult<EAMLookupItem>> GetBySearchStringToListAsync(BaseParameter<EAMLookupItem> BaseParameter)
        {
            var result = new BaseResult<EAMLookupItem>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o =>
                    (!string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.Name) && o.Name.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.Category) && o.Category.Contains(BaseParameter.SearchString))
                ).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMLookupItem>> GetByCategoryToListAsync(BaseParameter<EAMLookupItem> BaseParameter)
        {
            var result = new BaseResult<EAMLookupItem>();
            result.List = new List<EAMLookupItem>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o => o.Category == BaseParameter.SearchString && o.Active == true)
                    .OrderBy(o => o.SortOrder).ThenBy(o => o.Name).ToListAsync();
            }
            return result;
        }
    }
}
