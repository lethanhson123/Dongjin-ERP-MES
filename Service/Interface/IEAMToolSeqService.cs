namespace Service.Interface
{
    public interface IEAMToolSeqService : IBaseService<EAMToolSeq>
    {
        Task<BaseResult<EAMToolSeq>> GetFilteredToListAsync(BaseParameter<EAMToolSeq> parameter);
        Task<BaseResult<EAMToolSeq>> DeleteSoftAsync(long id, long? companyId);
        Task<BaseResult<EAMToolSeq>> DeleteFromMesAsync(long id, long? companyId);
        Task<EAMToolSeq?> ResolveOrCreateAsync(string applicator, string seq, long? companyId, string? userName = null);
        Task<(int Inserted, int Updated)> UpsertFromMesAsync(List<EAMToolSeq> sequences);
        Task UpdateOperationalFromMesAsync(string applicator, string seq, int? sourceToolMasterIdx, string? status, long? wkCnt, long? totWkCnt, DateTime lastSyncDate);
    }
}
