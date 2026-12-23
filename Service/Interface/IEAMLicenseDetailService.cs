namespace Service.Interface
{
    public interface IEAMLicenseDetailService : IBaseService<EAMLicenseDetail>
    {
        Task<BaseResult<EAMLicenseDetail>> GetByAssetIDToListAsync(BaseParameter<EAMLicenseDetail> BaseParameter);
        Task<BaseResult<EAMLicenseDetail>> GetAllWithDetailsAsync();
    }
}
