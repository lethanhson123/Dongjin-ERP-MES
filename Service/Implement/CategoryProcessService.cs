namespace Service.Implement
{
    public class CategoryProcessService : BaseService<CategoryProcess, ICategoryProcessRepository>
    , ICategoryProcessService
    {
        private readonly ICategoryProcessRepository _CategoryProcessRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ICategoryProcedureRepository _CategoryProcedureRepository;

        public CategoryProcessService(ICategoryProcessRepository CategoryProcessRepository
            , IWebHostEnvironment webHostEnvironment
            , ICategoryProcedureRepository CategoryProcedureRepository
            ) : base(CategoryProcessRepository)
        {
            _CategoryProcessRepository = CategoryProcessRepository;
            _WebHostEnvironment = webHostEnvironment;
            _CategoryProcedureRepository = CategoryProcedureRepository;
        }
        public override void InitializationSave(CategoryProcess model)
        {
            BaseInitialization(model);
            if (model.ParentID > 0)
            {
                var CategoryProcedure = _CategoryProcedureRepository.GetByID(model.ParentID.Value);
                model.ParentName = CategoryProcedure.Name;
            }
        }
    }
}

