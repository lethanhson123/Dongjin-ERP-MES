namespace Service.Implement
{
    public class BOMCuttingListConvertCarModelService : BaseService<BOMCuttingListConvertCarModel, IBOMCuttingListConvertCarModelRepository>
    , IBOMCuttingListConvertCarModelService
    {
        private readonly IBOMCuttingListConvertCarModelRepository _BOMCuttingListConvertCarModelRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertCarModelService(IBOMCuttingListConvertCarModelRepository BOMCuttingListConvertCarModelRepository, IWebHostEnvironment webHostEnvironment) : base(BOMCuttingListConvertCarModelRepository)
        {
            _BOMCuttingListConvertCarModelRepository = BOMCuttingListConvertCarModelRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
    }
}

