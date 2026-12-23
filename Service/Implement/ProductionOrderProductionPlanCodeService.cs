namespace Service.Implement
{
    public class ProductionOrderProductionPlanCodeService : BaseService<ProductionOrderProductionPlanCode, IProductionOrderProductionPlanCodeRepository>
    , IProductionOrderProductionPlanCodeService
    {
        private readonly IProductionOrderProductionPlanCodeRepository _ProductionOrderProductionPlanCodeRepository;
        public ProductionOrderProductionPlanCodeService(IProductionOrderProductionPlanCodeRepository ProductionOrderProductionPlanCodeRepository) : base(ProductionOrderProductionPlanCodeRepository)
        {
            _ProductionOrderProductionPlanCodeRepository = ProductionOrderProductionPlanCodeRepository;
        }
        public override async Task<BaseResult<ProductionOrderProductionPlanCode>> SaveAsync(BaseParameter<ProductionOrderProductionPlanCode> BaseParameter)
        {
            var result = new BaseResult<ProductionOrderProductionPlanCode>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.ProductionOrderProductionPlanID == BaseParameter.BaseModel.ProductionOrderProductionPlanID).FirstOrDefaultAsync();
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