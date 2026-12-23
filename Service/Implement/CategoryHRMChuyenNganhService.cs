namespace Service.Implement
{
    public class CategoryHRMChuyenNganhService : BaseService<CategoryHRMChuyenNganh, ICategoryHRMChuyenNganhRepository>
    , ICategoryHRMChuyenNganhService
    {
    private readonly ICategoryHRMChuyenNganhRepository _CategoryHRMChuyenNganhRepository;
    public CategoryHRMChuyenNganhService(ICategoryHRMChuyenNganhRepository CategoryHRMChuyenNganhRepository) : base(CategoryHRMChuyenNganhRepository)
    {
    _CategoryHRMChuyenNganhRepository = CategoryHRMChuyenNganhRepository;
    }
  
    }
    }

