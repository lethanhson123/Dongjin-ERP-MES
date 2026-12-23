namespace Service.Interface
{
    public interface IEAMRepairPartService : IBaseService<EAMRepairPart>
    {
        Task<BaseResult<EAMRepairPart>> GetBySearchStringToListAsync(BaseParameter<EAMRepairPart> BaseParameter);
    }
}
