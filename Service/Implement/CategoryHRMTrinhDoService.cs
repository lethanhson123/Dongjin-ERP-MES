namespace Service.Implement
{
    public class CategoryHRMTrinhDoService : BaseService<CategoryHRMTrinhDo, ICategoryHRMTrinhDoRepository>
    , ICategoryHRMTrinhDoService
    {
    private readonly ICategoryHRMTrinhDoRepository _CategoryHRMTrinhDoRepository;
    public CategoryHRMTrinhDoService(ICategoryHRMTrinhDoRepository CategoryHRMTrinhDoRepository) : base(CategoryHRMTrinhDoRepository)
    {
    _CategoryHRMTrinhDoRepository = CategoryHRMTrinhDoRepository;
    }
  
    }
    }

