namespace Service.Implement
{
    public class HRMNhaAnFileService : BaseService<HRMNhaAnFile, IHRMNhaAnFileRepository>
    , IHRMNhaAnFileService
    {
        private readonly IHRMNhaAnFileRepository _HRMNhaAnFileRepository;
        public HRMNhaAnFileService(IHRMNhaAnFileRepository HRMNhaAnFileRepository) : base(HRMNhaAnFileRepository)
        {
            _HRMNhaAnFileRepository = HRMNhaAnFileRepository;
        }
        public async Task<BaseResult<HRMNhaAnFile>> GetByUpdateDateToListAsync(BaseParameter<HRMNhaAnFile> parameter)
        {
            var result = new BaseResult<HRMNhaAnFile>();
            result.List = await GetByCondition(o => o.UpdateDate != null && o.UpdateDate.Value.Date == GlobalHelper.InitializationDateTime.Date).ToListAsync();
            return result;
        }
    }
}

