namespace Service.Implement
{
    public class CategoryHRMHonNhanService : BaseService<CategoryHRMHonNhan, ICategoryHRMHonNhanRepository>
    , ICategoryHRMHonNhanService
    {
    private readonly ICategoryHRMHonNhanRepository _CategoryHRMHonNhanRepository;
    public CategoryHRMHonNhanService(ICategoryHRMHonNhanRepository CategoryHRMHonNhanRepository) : base(CategoryHRMHonNhanRepository)
    {
    _CategoryHRMHonNhanRepository = CategoryHRMHonNhanRepository;
    }
  
    }
    }

