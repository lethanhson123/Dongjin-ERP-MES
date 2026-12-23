namespace Service.Implement
{
    public class CategoryHRMChucDanhService : BaseService<CategoryHRMChucDanh, ICategoryHRMChucDanhRepository>
    , ICategoryHRMChucDanhService
    {
    private readonly ICategoryHRMChucDanhRepository _CategoryHRMChucDanhRepository;
    public CategoryHRMChucDanhService(ICategoryHRMChucDanhRepository CategoryHRMChucDanhRepository) : base(CategoryHRMChucDanhRepository)
    {
    _CategoryHRMChucDanhRepository = CategoryHRMChucDanhRepository;
    }
  
    }
    }

