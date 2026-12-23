namespace Service.Implement
{
    public class BOMConvertToMaterialDetailService : BaseService<BOMConvertToMaterialDetail, IBOMConvertToMaterialDetailRepository>
    , IBOMConvertToMaterialDetailService
    {
        private readonly IBOMConvertToMaterialDetailRepository _BOMConvertToMaterialDetailRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMConvertToMaterialDetailService(IBOMConvertToMaterialDetailRepository BOMConvertToMaterialDetailRepository
           
            , IWebHostEnvironment WebHostEnvironment

            ) : base(BOMConvertToMaterialDetailRepository)
        {
            _BOMConvertToMaterialDetailRepository = BOMConvertToMaterialDetailRepository;           
            _WebHostEnvironment = WebHostEnvironment;

        }      

    }
}

