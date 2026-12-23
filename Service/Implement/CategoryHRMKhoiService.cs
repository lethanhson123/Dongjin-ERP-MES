namespace Service.Implement
{
    public class CategoryHRMKhoiService : BaseService<CategoryHRMKhoi, ICategoryHRMKhoiRepository>
    , ICategoryHRMKhoiService
    {
    private readonly ICategoryHRMKhoiRepository _CategoryHRMKhoiRepository;
    public CategoryHRMKhoiService(ICategoryHRMKhoiRepository CategoryHRMKhoiRepository) : base(CategoryHRMKhoiRepository)
    {
    _CategoryHRMKhoiRepository = CategoryHRMKhoiRepository;
    }
  
    }
    }

