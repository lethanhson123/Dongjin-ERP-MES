namespace Service.Implement
{
    public class CategoryHRMSuatAnService : BaseService<CategoryHRMSuatAn, ICategoryHRMSuatAnRepository>
    , ICategoryHRMSuatAnService
    {
    private readonly ICategoryHRMSuatAnRepository _CategoryHRMSuatAnRepository;
    public CategoryHRMSuatAnService(ICategoryHRMSuatAnRepository CategoryHRMSuatAnRepository) : base(CategoryHRMSuatAnRepository)
    {
    _CategoryHRMSuatAnRepository = CategoryHRMSuatAnRepository;
    }
  
    }
    }

