namespace Service.Interface
{
    public interface IEAMSparePartService : IBaseService<EAMSparePart>
    {
        Task<BaseResult<EAMSparePart>> GetBySearchStringToListAsync(BaseParameter<EAMSparePart> BaseParameter);
        Task<BaseResult<EAMSparePart>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMSparePart> BaseParameter);
        Task<BaseResult<EAMSparePart>> GetAllWithBomDemandAsync();
        string GetNextCode(string prefix);

        /// <summary>Creates or updates a spare part with optional initial stock movement within a transaction.</summary>
        Task<BaseResult<EAMSparePart>> CreateLinkedSparePartAsync(BaseParameter<EAMSparePart> parameter, bool isNew);
    }
}
