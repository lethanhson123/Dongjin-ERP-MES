namespace Service.Implement
{
    public class CategoryHRMKyNangService : BaseService<CategoryHRMKyNang, ICategoryHRMKyNangRepository>
    , ICategoryHRMKyNangService
    {
    private readonly ICategoryHRMKyNangRepository _CategoryHRMKyNangRepository;
    public CategoryHRMKyNangService(ICategoryHRMKyNangRepository CategoryHRMKyNangRepository) : base(CategoryHRMKyNangRepository)
    {
    _CategoryHRMKyNangRepository = CategoryHRMKyNangRepository;
    }
  
    }
    }

