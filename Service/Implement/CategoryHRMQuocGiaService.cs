namespace Service.Implement
{
    public class CategoryHRMQuocGiaService : BaseService<CategoryHRMQuocGia, ICategoryHRMQuocGiaRepository>
    , ICategoryHRMQuocGiaService
    {
    private readonly ICategoryHRMQuocGiaRepository _CategoryHRMQuocGiaRepository;
    public CategoryHRMQuocGiaService(ICategoryHRMQuocGiaRepository CategoryHRMQuocGiaRepository) : base(CategoryHRMQuocGiaRepository)
    {
    _CategoryHRMQuocGiaRepository = CategoryHRMQuocGiaRepository;
    }
  
    }
    }

