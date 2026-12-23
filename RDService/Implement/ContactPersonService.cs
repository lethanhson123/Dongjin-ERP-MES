namespace RDService.Implement
{
    public class ContactPersonService : BaseService<ContactPerson, IContactPersonRepository>
    , IContactPersonService
    {
        private readonly IContactPersonRepository _ContactPersonRepository;
        private readonly IContactDetailRepository _ContactDetailRepository;
        private readonly IContactDepartmentRepository _ContactDepartmentRepository;
        public ContactPersonService(
            IContactPersonRepository ContactPersonRepository,
            IContactDetailRepository ContactDetailRepository,
            IContactDepartmentRepository ContactDepartmentRepository) : base(ContactPersonRepository)
        {
            _ContactPersonRepository = ContactPersonRepository;
            _ContactDetailRepository = ContactDetailRepository;
            _ContactDepartmentRepository = ContactDepartmentRepository;
        }

        public async Task<List<string>> GetEmployeeCodesByDepartmentCodeAsync(string deptCode)
        {
            var query = from cp in _ContactPersonRepository.GetByCondition(o => o.IsActive)
                        join cd in _ContactDetailRepository.GetByCondition(o => true) on cp.Id equals cd.ContactPersonId
                        join cdp in _ContactDepartmentRepository.GetByCondition(o => o.Code == deptCode) on cd.ContactDepartmentId equals cdp.Id
                        select cp.EmployeeCode;

            return await query.Distinct().Where(o => o != null).ToListAsync()!;
        }

        public async Task<Dictionary<string, string>> GetEmployeeNamesByCodesAsync(List<string> codes)
        {
            var result = new Dictionary<string, string>();
            if (codes == null || codes.Count == 0) return result;

            var persons = await _ContactPersonRepository
                .GetByCondition(o => o.IsActive && codes.Contains(o.EmployeeCode!))
                .Select(o => new { o.EmployeeCode, o.FullName })
                .ToListAsync();

            foreach (var p in persons)
            {
                if (!string.IsNullOrEmpty(p.EmployeeCode))
                    result[p.EmployeeCode] = p.FullName ?? "";
            }

            return result;
        }

        public async Task<List<ContactPerson>> GetAllActiveToListAsync()
        {
            return await _ContactPersonRepository
                .GetByCondition(o => o.IsActive && o.EmployeeCode != null && o.EmployeeCode != "")
                .OrderBy(o => o.FullName)
                .ToListAsync();
        }

        public async Task<List<ContactPerson>> GetByEmployeeCodesAsync(IEnumerable<string> employeeCodes)
        {
            var codes = (employeeCodes ?? Enumerable.Empty<string>())
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Select(code => code.Trim().ToUpperInvariant())
                .Distinct()
                .ToArray();
            if (codes.Length == 0) return new List<ContactPerson>();

            return await _ContactPersonRepository
                .GetByCondition(person => person.EmployeeCode != null
                    && codes.Contains(person.EmployeeCode.ToUpper()))
                .OrderByDescending(person => person.IsActive)
                .ThenBy(person => person.FullName)
                .ToListAsync();
        }

        public async Task<List<ContactPerson>> GetInactiveByEmployeeCodesAsync(IEnumerable<string> employeeCodes)
        {
            var codes = (employeeCodes ?? Enumerable.Empty<string>())
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Select(code => code.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (codes.Count == 0) return new List<ContactPerson>();

            var upperCodes = codes.Select(code => code.ToUpperInvariant()).ToArray();
            return await _ContactPersonRepository
                .GetByCondition(person => !person.IsActive
                    && person.EmployeeCode != null
                    && upperCodes.Contains(person.EmployeeCode.ToUpper()))
                .OrderBy(person => person.FullName)
                .ToListAsync();
        }

        public async Task<List<ContactDepartment>> GetDepartmentsToListAsync()
        {
            return await _ContactDepartmentRepository
                .GetByCondition(o => o.IsActive)
                .OrderBy(o => o.NameVn)
                .ToListAsync();
        }

        public async Task<Dictionary<int, string>> GetDepartmentMapAsync()
        {
            // Query ContactDetail + ContactDepartment to build department map (default Vietnamese)
            var query = from cd in _ContactDetailRepository.GetByCondition(o => true)
                        join cdp in _ContactDepartmentRepository.GetByCondition(o => o.IsActive) on cd.ContactDepartmentId equals cdp.Id
                        select new { cd.ContactPersonId, cdp.NameVn };

            var result = await query.ToListAsync();
            return result
                .GroupBy(x => x.ContactPersonId)
                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.NameVn ?? "")));
        }

        public async Task<Dictionary<int, (string NameVn, string NameEn, string NameKr)>> GetDepartmentMapMultiLangAsync()
        {
            var query = from cd in _ContactDetailRepository.GetByCondition(o => true)
                        join cdp in _ContactDepartmentRepository.GetByCondition(o => o.IsActive) on cd.ContactDepartmentId equals cdp.Id
                        select new { cd.ContactPersonId, cdp.NameVn, cdp.NameEn, cdp.NameKr };

            var result = await query.ToListAsync();
            return result
                .GroupBy(x => x.ContactPersonId)
                .ToDictionary(g => g.Key, g => (
                    string.Join(", ", g.Select(x => x.NameVn ?? "")),
                    string.Join(", ", g.Select(x => x.NameEn ?? "")),
                    string.Join(", ", g.Select(x => x.NameKr ?? ""))
                ));
        }

        public async Task SoftDeleteAsync(long id)
        {
            var entity = await _ContactPersonRepository.GetByCondition(o => o.Id == id).FirstOrDefaultAsync();
            if (entity != null)
            {
                entity.IsActive = false;
                await _ContactPersonRepository.UpdateAsync(entity);
            }
        }
    }
}
