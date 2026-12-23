namespace Service.Implement
{
    public class CategoryHRMTinhTrangLamViecService : BaseService<CategoryHRMTinhTrangLamViec, ICategoryHRMTinhTrangLamViecRepository>
    , ICategoryHRMTinhTrangLamViecService
    {
    private readonly ICategoryHRMTinhTrangLamViecRepository _CategoryHRMTinhTrangLamViecRepository;
    public CategoryHRMTinhTrangLamViecService(ICategoryHRMTinhTrangLamViecRepository CategoryHRMTinhTrangLamViecRepository) : base(CategoryHRMTinhTrangLamViecRepository)
    {
    _CategoryHRMTinhTrangLamViecRepository = CategoryHRMTinhTrangLamViecRepository;
    }
  
    }
    }

