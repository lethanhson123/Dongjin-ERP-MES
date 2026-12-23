namespace Service.Implement
{
    public class CategoryHRMTinhThanhService : BaseService<CategoryHRMTinhThanh, ICategoryHRMTinhThanhRepository>
    , ICategoryHRMTinhThanhService
    {
        private readonly ICategoryHRMTinhThanhRepository _CategoryHRMTinhThanhRepository;
        public CategoryHRMTinhThanhService(ICategoryHRMTinhThanhRepository CategoryHRMTinhThanhRepository) : base(CategoryHRMTinhThanhRepository)
        {
            _CategoryHRMTinhThanhRepository = CategoryHRMTinhThanhRepository;
        }
        public override void InitializationSave(CategoryHRMTinhThanh model)
        {
            BaseInitialization(model);
            model.ParentID = model.ParentID ?? 13;
        }
        public override async Task<BaseResult<CategoryHRMTinhThanh>> SaveAsync(BaseParameter<CategoryHRMTinhThanh> BaseParameter)
        {
            var result = new BaseResult<CategoryHRMTinhThanh>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.Code == BaseParameter.BaseModel.Code && o.Name == BaseParameter.BaseModel.Name).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }
    }
}

