namespace RDRepository.Interface
{
    public interface IContactPersonRepository : IBaseRepository<ContactPerson>
    {
        Task<Dictionary<int, int>> GetActiveUserCountsByDepartmentAsync(CancellationToken cancellationToken = default);
        Task<List<ContactPerson>> GetActiveSelectionPeopleAsync(CancellationToken cancellationToken = default);
        Task<List<ContactPerson>> GetByIdsAsync(List<int> contactPersonIds, CancellationToken cancellationToken = default);
        Task<ILookup<int, ContactPerson>> GetSecretariesByBossIdsAsync(List<int> bossIds);
        Task<List<int>> GetSecretaryIdsAsync(List<int> approverIds, CancellationToken cancellationToken);
    }
}
