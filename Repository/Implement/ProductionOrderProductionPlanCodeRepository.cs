namespace Repository.Implement
{
    public class ProductionOrderProductionPlanCodeRepository : BaseRepository<ProductionOrderProductionPlanCode>
    , IProductionOrderProductionPlanCodeRepository
    {
    private readonly Context.Context.Context _context;
    public ProductionOrderProductionPlanCodeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

