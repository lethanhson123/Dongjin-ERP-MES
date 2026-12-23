namespace Service.Interface
{
    public interface Itorder_lead_bomService : IBaseService<BOM>
    {
        Task<BaseResult<torder_lead_bom>> GetBySearchStringToListAsync(BaseParameter<torder_lead_bom> BaseParameter);
    }
}

