namespace Service.Implement
{
    public class EAMAssetImageService : BaseService<EAMAssetImage, IEAMAssetImageRepository>, IEAMAssetImageService
    {
        private readonly IEAMAssetImageRepository _EAMAssetImageRepository;
        public EAMAssetImageService(IEAMAssetImageRepository EAMAssetImageRepository) : base(EAMAssetImageRepository)
        {
            _EAMAssetImageRepository = EAMAssetImageRepository;
        }
    }
}