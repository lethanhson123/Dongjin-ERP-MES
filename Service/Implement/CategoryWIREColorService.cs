namespace Service.Implement
{
    public class CategoryWIREColorService : BaseService<CategoryWIREColor, ICategoryWIREColorRepository>
    , ICategoryWIREColorService
    {
        private readonly ICategoryWIREColorRepository _CategoryWIREColorRepository;
        public CategoryWIREColorService(ICategoryWIREColorRepository CategoryWIREColorRepository) : base(CategoryWIREColorRepository)
        {
            _CategoryWIREColorRepository = CategoryWIREColorRepository;
        }
        public override async Task<BaseResult<CategoryWIREColor>> SaveAsync(BaseParameter<CategoryWIREColor> BaseParameter)
        {
            var result = new BaseResult<CategoryWIREColor>();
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

