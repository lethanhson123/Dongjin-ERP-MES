namespace Service.Implement
{
    public class CategoryHRMCapDoToChucService : BaseService<CategoryHRMCapDoToChuc, ICategoryHRMCapDoToChucRepository>, ICategoryHRMCapDoToChucService
    {
        public CategoryHRMCapDoToChucService(ICategoryHRMCapDoToChucRepository repository) : base(repository)
        {
        }
    }
}
