namespace Service.Implement
{
    public class CategorySUBService : BaseService<CategorySUB, ICategorySUBRepository>
    , ICategorySUBService
    {
        private readonly ICategorySUBRepository _CategorySUBRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;    

        public CategorySUBService(ICategorySUBRepository CategorySUBRepository
            , IWebHostEnvironment webHostEnvironment            
            ) : base(CategorySUBRepository)
        {
            _CategorySUBRepository = CategorySUBRepository;
            _WebHostEnvironment = webHostEnvironment;            
        }       
    }
}

