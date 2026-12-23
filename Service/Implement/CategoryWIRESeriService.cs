namespace Service.Implement
{
    public class CategoryWIRESeriService : BaseService<CategoryWIRESeri, ICategoryWIRESeriRepository>
    , ICategoryWIRESeriService
    {
        private readonly ICategoryWIRESeriRepository _CategoryWIRESeriRepository;
        public CategoryWIRESeriService(ICategoryWIRESeriRepository CategoryWIRESeriRepository) : base(CategoryWIRESeriRepository)
        {
            _CategoryWIRESeriRepository = CategoryWIRESeriRepository;
        }
        public override async Task<BaseResult<CategoryWIRESeri>> SaveAsync(BaseParameter<CategoryWIRESeri> BaseParameter)
        {
            var result = new BaseResult<CategoryWIRESeri>();
            if (BaseParameter.BaseModel != null)
            {
                var ModelCheck = await GetByCondition(o => o.Code == BaseParameter.BaseModel.Code).FirstOrDefaultAsync();
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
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
    }
}

