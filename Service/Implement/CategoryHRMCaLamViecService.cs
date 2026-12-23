namespace Service.Implement
{
    public class CategoryHRMCaLamViecService : BaseService<CategoryHRMCaLamViec, ICategoryHRMCaLamViecRepository>
    , ICategoryHRMCaLamViecService
    {
        private readonly ICategoryHRMCaLamViecRepository _CategoryHRMCaLamViecRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryHRMCaLamViecService(ICategoryHRMCaLamViecRepository CategoryHRMCaLamViecRepository, IWebHostEnvironment webHostEnvironment) : base(CategoryHRMCaLamViecRepository)
        {
            _CategoryHRMCaLamViecRepository = CategoryHRMCaLamViecRepository;
            _WebHostEnvironment = webHostEnvironment;
        }

        public virtual async Task<BaseResult<CategoryHRMCaLamViec>> GetByActiveAndOfficeToListAsync(
            BaseParameter<CategoryHRMCaLamViec> BaseParameter)
        {
            var result = new BaseResult<CategoryHRMCaLamViec>();
            var isOffice = BaseParameter.BaseModel?.IsOffice ?? BaseParameter.Active001 ?? false;

            var list = await _CategoryHRMCaLamViecRepository
                .GetByCondition(o => o.Active == true
                    && o.IsOffice == isOffice
                    && (!BaseParameter.CompanyID.HasValue || BaseParameter.CompanyID <= 0 || o.CompanyID == BaseParameter.CompanyID))
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(BaseParameter.SearchString))
            {
                var searchString = BaseParameter.SearchString.Trim();
                list = list
                    .Where(o => (!string.IsNullOrEmpty(o.Name) && o.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                        || (!string.IsNullOrEmpty(o.Code) && o.Code.Contains(searchString, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            result.List = list.OrderBy(o => o.SortOrder).ThenBy(o => o.Name).ToList();
            return result;
        }
    }
}

