namespace Service.Implement
{
    public class CategoryHRMTaiLieuService : BaseService<CategoryHRMTaiLieu, ICategoryHRMTaiLieuRepository>
    , ICategoryHRMTaiLieuService
    {
    private readonly ICategoryHRMTaiLieuRepository _CategoryHRMTaiLieuRepository;
    public CategoryHRMTaiLieuService(ICategoryHRMTaiLieuRepository CategoryHRMTaiLieuRepository) : base(CategoryHRMTaiLieuRepository)
    {
    _CategoryHRMTaiLieuRepository = CategoryHRMTaiLieuRepository;
    }
  
    }
    }

