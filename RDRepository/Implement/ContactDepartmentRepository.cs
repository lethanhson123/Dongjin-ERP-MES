namespace RDRepository.Implement
{
    public class ContactDepartmentRepository : BaseRepository<ContactDepartment>
    , IContactDepartmentRepository
    {
        private readonly RDContext.Context.Context _context;
        public ContactDepartmentRepository(RDContext.Context.Context context) : base(context)
        {
            _context = context;
        }

        public Task<List<ContactDepartment>> GetActiveTreeNodesAsync(CancellationToken cancellationToken = default)
        {
            return _context.ContactDepartment
                .AsNoTracking()
                .Where(department => department.IsActive)
                .OrderBy(department => department.SortOrder)
                .ThenBy(department => department.NameVn)
                .ToListAsync(cancellationToken);
        }
    }
}
