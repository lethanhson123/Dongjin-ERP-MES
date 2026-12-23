namespace Service.Implement
{
    public class CategoryHRMLuongvaPhucapService : BaseService<CategoryHRMLuongvaPhucap, ICategoryHRMLuongvaPhucapRepository>, ICategoryHRMLuongvaPhucapService
    {
        public CategoryHRMLuongvaPhucapService(ICategoryHRMLuongvaPhucapRepository repository) : base(repository)
        {
        }
    }
}
