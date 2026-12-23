namespace Service.Implement
{
    public class BOMCuttingListConvertCuttingL1DetailService : BaseService<BOMCuttingListConvertCuttingL1Detail, IBOMCuttingListConvertCuttingL1DetailRepository>
    , IBOMCuttingListConvertCuttingL1DetailService
    {
        private readonly IBOMCuttingListConvertCuttingL1DetailRepository _BOMCuttingListConvertCuttingL1DetailRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertCuttingL1DetailService(IBOMCuttingListConvertCuttingL1DetailRepository BOMCuttingListConvertCuttingL1DetailRepository, IWebHostEnvironment webHostEnvironment) : base(BOMCuttingListConvertCuttingL1DetailRepository)
        {
            _BOMCuttingListConvertCuttingL1DetailRepository = BOMCuttingListConvertCuttingL1DetailRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
    }
}
