namespace Service.Implement
{
    public class BOMCuttingListConvertDirectionService : BaseService<BOMCuttingListConvertDirection, IBOMCuttingListConvertDirectionRepository>
    , IBOMCuttingListConvertDirectionService
    {
        private readonly IBOMCuttingListConvertDirectionRepository _BOMCuttingListConvertDirectionRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertDirectionService(IBOMCuttingListConvertDirectionRepository BOMCuttingListConvertDirectionRepository, IWebHostEnvironment webHostEnvironment) : base(BOMCuttingListConvertDirectionRepository)
        {
            _BOMCuttingListConvertDirectionRepository = BOMCuttingListConvertDirectionRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
    }
}
