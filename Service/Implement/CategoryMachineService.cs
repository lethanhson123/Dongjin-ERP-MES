namespace Service.Implement
{
    public class CategoryMachineService : BaseService<CategoryMachine, ICategoryMachineRepository>
    , ICategoryMachineService
    {
        private readonly ICategoryMachineRepository _CategoryMachineRepository;
        private readonly ICategoryProcedureRepository _CategoryProcedureRepository;
        public CategoryMachineService(ICategoryMachineRepository CategoryMachineRepository
            , ICategoryProcedureRepository CategoryProcedureRepository
            ) : base(CategoryMachineRepository)
        {
            _CategoryMachineRepository = CategoryMachineRepository;
            _CategoryProcedureRepository = CategoryProcedureRepository;
        }
        public override void InitializationSave(CategoryMachine model)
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

