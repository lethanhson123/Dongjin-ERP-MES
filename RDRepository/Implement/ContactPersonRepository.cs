namespace RDRepository.Implement
{
    public class ContactPersonRepository : BaseRepository<ContactPerson>
    , IContactPersonRepository
    {
        private readonly RDContext.Context.Context _context;
        public ContactPersonRepository(RDContext.Context.Context context) : base(context)
        {
            _context = context;
        }

        public Task<Dictionary<int, int>> GetActiveUserCountsByDepartmentAsync(CancellationToken cancellationToken = default)
        {
            return (from person in _context.ContactPerson.AsNoTracking()
                    join detail in _context.ContactDetail.AsNoTracking() on person.Id equals detail.ContactPersonId
                    where person.IsActive
                    group person by detail.ContactDepartmentId into departmentUsers
                    select new { DepartmentId = departmentUsers.Key, UserCount = departmentUsers.Count() })
                .ToDictionaryAsync(item => item.DepartmentId, item => item.UserCount, cancellationToken);
        }

        public Task<List<int>> GetSecretaryIdsAsync(List<int> approverIds, CancellationToken cancellationToken)
        {
            return (from assignment in _context.ContactSecretaries
                    join person in _context.ContactPerson on assignment.SecretaryId equals (int)person.Id
                    where approverIds.Contains(assignment.BossId) && person.Email != null && person.Email != ""
                    select assignment.SecretaryId).Distinct().ToListAsync(cancellationToken);
        }

        public Task<List<ContactPerson>> GetByIdsAsync(List<int> contactPersonIds, CancellationToken cancellationToken = default)
        {
            return _context.ContactPerson.AsNoTracking()
                .Where(person => contactPersonIds.Contains((int)person.Id)).ToListAsync(cancellationToken);
        }

        public async Task<ILookup<int, ContactPerson>> GetSecretariesByBossIdsAsync(List<int> bossIds)
        {
            var assignments = await (from assignment in _context.ContactSecretaries
                                     join person in _context.ContactPerson.AsNoTracking()
                                         on assignment.SecretaryId equals (int)person.Id
                                     where bossIds.Contains(assignment.BossId) && person.Email != null && person.Email != ""
                                     orderby assignment.SecretaryId
                                     select new { assignment.BossId, Person = person }).ToListAsync();
            return assignments.ToLookup(assignment => assignment.BossId, assignment => assignment.Person);
        }

        public Task<List<ContactPerson>> GetActiveSelectionPeopleAsync(CancellationToken cancellationToken = default)
        {
            return _context.ContactPerson
                .AsNoTracking()
                .Where(person => person.IsActive && person.EmployeeCode != null && person.EmployeeCode != "")
                .OrderBy(person => person.FullName)
                .ToListAsync(cancellationToken);
        }
    }
}
