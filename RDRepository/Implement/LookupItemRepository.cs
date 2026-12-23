namespace RDRepository.Implement
{
    public class LookupItemRepository : ILookupItemRepository
    {
        private readonly RDContext.Context.Context _context;

        public LookupItemRepository(RDContext.Context.Context context)
        {
            _context = context;
        }

        public Task<int?> GetLeaveTypeGroupIdAsync(CancellationToken cancellationToken = default)
        {
            return _context.LookupItem
                .AsNoTracking()
                .Where(item => item.ParentId == null && item.Code == "LEAVE_TYPE")
                .Select(item => (int?)item.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<LookupItem>> GetActiveLeaveTypesAsync(int parentId, CancellationToken cancellationToken = default)
        {
            return _context.LookupItem
                .AsNoTracking()
                .Where(item => item.ParentId == parentId && item.IsActive)
                .OrderBy(item => item.SortOrder)
                .ThenBy(item => item.Code)
                .ToListAsync(cancellationToken);
        }

        public Task<List<LookupItem>> GetByParentIdForManagementAsync(
            int parentId,
            CancellationToken cancellationToken = default)
        {
            return _context.LookupItem
                .AsNoTracking()
                .Where(item => item.ParentId == parentId)
                .OrderByDescending(item => item.SortOrder)
                .ThenByDescending(item => item.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<bool> CodeExistsAsync(
            int parentId,
            string code,
            int excludedId,
            CancellationToken cancellationToken = default)
        {
            return _context.LookupItem.AnyAsync(item =>
                item.ParentId == parentId && item.Code == code && item.Id != excludedId,
                cancellationToken);
        }

        public async Task<int> GetMaximumSortOrderAsync(int parentId, CancellationToken cancellationToken = default)
        {
            return await _context.LookupItem
                .Where(item => item.ParentId == parentId)
                .Select(item => (int?)item.SortOrder)
                .MaxAsync(cancellationToken)
                ?? 0;
        }

        public Task<LookupItem?> GetByIdAndParentIdAsync(
            int id,
            int parentId,
            CancellationToken cancellationToken = default)
        {
            return _context.LookupItem.FirstOrDefaultAsync(item =>
                item.Id == id && item.ParentId == parentId,
                cancellationToken);
        }

        public async Task AddAsync(LookupItem lookupItem, CancellationToken cancellationToken = default)
        {
            await _context.LookupItem.AddAsync(lookupItem, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
