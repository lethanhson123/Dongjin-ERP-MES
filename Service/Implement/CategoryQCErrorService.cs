namespace Service.Implement
{
    public class CategoryQCErrorService : BaseService<CategoryQCError, ICategoryQCErrorRepository>
    , ICategoryQCErrorService
    {
        private readonly ICategoryQCErrorRepository _CategoryQCErrorRepository;
        public CategoryQCErrorService(ICategoryQCErrorRepository CategoryQCErrorRepository) : base(CategoryQCErrorRepository)
        {
            _CategoryQCErrorRepository = CategoryQCErrorRepository;
        }

    }
}

