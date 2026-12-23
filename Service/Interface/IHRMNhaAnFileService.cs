namespace Service.Interface
{
    public interface IHRMNhaAnFileService : IBaseService<HRMNhaAnFile>
    {
        Task<BaseResult<HRMNhaAnFile>> GetByUpdateDateToListAsync(BaseParameter<HRMNhaAnFile> parameter);
    }
}

