namespace Service.Implement
{
    public class CategoryWIRESQService : BaseService<CategoryWIRESQ, ICategoryWIRESQRepository>
    , ICategoryWIRESQService
    {
        private readonly ICategoryWIRESQRepository _CategoryWIRESQRepository;
        public CategoryWIRESQService(ICategoryWIRESQRepository CategoryWIRESQRepository) : base(CategoryWIRESQRepository)
        {
            _CategoryWIRESQRepository = CategoryWIRESQRepository;
        }
        public override async Task<BaseResult<CategoryWIRESQ>> SaveAsync(BaseParameter<CategoryWIRESQ> BaseParameter)
        {
            var result = new BaseResult<CategoryWIRESQ>();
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

