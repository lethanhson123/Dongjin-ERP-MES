namespace Service.Implement
{
    public class CategoryProcedureService : BaseService<CategoryProcedure, ICategoryProcedureRepository>
    , ICategoryProcedureService
    {
    private readonly ICategoryProcedureRepository _CategoryProcedureRepository;
    public CategoryProcedureService(ICategoryProcedureRepository CategoryProcedureRepository) : base(CategoryProcedureRepository)
    {
    _CategoryProcedureRepository = CategoryProcedureRepository;
    }
  
    }
    }

