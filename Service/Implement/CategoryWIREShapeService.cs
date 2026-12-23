namespace Service.Implement
{
    public class CategoryWIREShapeService : BaseService<CategoryWIREShape, ICategoryWIREShapeRepository>
    , ICategoryWIREShapeService
    {
        private readonly ICategoryWIREShapeRepository _CategoryWIREShapeRepository;
        public CategoryWIREShapeService(ICategoryWIREShapeRepository CategoryWIREShapeRepository) : base(CategoryWIREShapeRepository)
        {
            _CategoryWIREShapeRepository = CategoryWIREShapeRepository;
        }
        public override async Task<BaseResult<CategoryWIREShape>> SaveAsync(BaseParameter<CategoryWIREShape> BaseParameter)
        {
            var result = new BaseResult<CategoryWIREShape>();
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

