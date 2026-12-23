namespace Service.Implement
{
    public class CategoryHRMDanTocService : BaseService<CategoryHRMDanToc, ICategoryHRMDanTocRepository>
    , ICategoryHRMDanTocService
    {
    private readonly ICategoryHRMDanTocRepository _CategoryHRMDanTocRepository;
    public CategoryHRMDanTocService(ICategoryHRMDanTocRepository CategoryHRMDanTocRepository) : base(CategoryHRMDanTocRepository)
    {
    _CategoryHRMDanTocRepository = CategoryHRMDanTocRepository;
    }
  
    }
    }

