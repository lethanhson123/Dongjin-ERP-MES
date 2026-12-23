namespace Service.Implement
{
    public class BOMCuttingListConvertL1Service : BaseService<BOMCuttingListConvertL1, IBOMCuttingListConvertL1Repository>
    , IBOMCuttingListConvertL1Service
    {
        private readonly IBOMCuttingListConvertL1Repository _BOMCuttingListConvertL1Repository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertL1Service(IBOMCuttingListConvertL1Repository BOMCuttingListConvertL1Repository, IWebHostEnvironment webHostEnvironment) : base(BOMCuttingListConvertL1Repository)
        {
            _BOMCuttingListConvertL1Repository = BOMCuttingListConvertL1Repository;
            _WebHostEnvironment = webHostEnvironment;
        }
    }
}
