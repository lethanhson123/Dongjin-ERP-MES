namespace RDRepository.Interface
{
    public interface ILookupItemRepository
    {
        Task<int?> GetLeaveTypeGroupIdAsync(CancellationToken cancellationToken = default);
        Task<List<LookupItem>> GetActiveLeaveTypesAsync(int parentId, CancellationToken cancellationToken = default);
        Task<List<LookupItem>> GetByParentIdForManagementAsync(int parentId, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(int parentId, string code, int excludedId, CancellationToken cancellationToken = default);
        Task<int> GetMaximumSortOrderAsync(int parentId, CancellationToken cancellationToken = default);
        Task<LookupItem?> GetByIdAndParentIdAsync(int id, int parentId, CancellationToken cancellationToken = default);
        Task AddAsync(LookupItem lookupItem, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
