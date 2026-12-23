namespace Service.Implement
{
    public class CategoryHRMPhongBanService : BaseService<CategoryHRMPhongBan, ICategoryHRMPhongBanRepository>
    , ICategoryHRMPhongBanService
    {
    private readonly ICategoryHRMPhongBanRepository _CategoryHRMPhongBanRepository;
    public CategoryHRMPhongBanService(ICategoryHRMPhongBanRepository CategoryHRMPhongBanRepository) : base(CategoryHRMPhongBanRepository)
    {
    _CategoryHRMPhongBanRepository = CategoryHRMPhongBanRepository;
    }
  
    }
    }

