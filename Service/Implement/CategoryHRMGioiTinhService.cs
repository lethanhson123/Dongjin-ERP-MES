namespace Service.Implement
{
    public class CategoryHRMGioiTinhService : BaseService<CategoryHRMGioiTinh, ICategoryHRMGioiTinhRepository>
    , ICategoryHRMGioiTinhService
    {
    private readonly ICategoryHRMGioiTinhRepository _CategoryHRMGioiTinhRepository;
    public CategoryHRMGioiTinhService(ICategoryHRMGioiTinhRepository CategoryHRMGioiTinhRepository) : base(CategoryHRMGioiTinhRepository)
    {
    _CategoryHRMGioiTinhRepository = CategoryHRMGioiTinhRepository;
    }
  
    }
    }

