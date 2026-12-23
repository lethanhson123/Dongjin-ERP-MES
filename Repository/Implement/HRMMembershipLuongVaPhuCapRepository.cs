namespace Repository.Implement
{
    public class HRMMembershipLuongVaPhuCapRepository : BaseRepository<HRMMembershipLuongVaPhuCap>, IHRMMembershipLuongVaPhuCapRepository
    {
        private readonly Context.Context.Context _context;

        public HRMMembershipLuongVaPhuCapRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Membership?> GetMembershipByCodeAndCompanyAsync(string membershipCode, long? companyID)
        {
            return await _context.Set<Membership>().AsNoTracking()
                .FirstOrDefaultAsync(item => item.UserName == membershipCode && item.CompanyID == companyID && item.Active == true);
        }

        public async Task<Membership?> GetMembershipByIDAsync(long membershipID)
        {
            return await _context.Set<Membership>().AsNoTracking()
                .FirstOrDefaultAsync(item => item.ID == membershipID && item.Active == true);
        }

        public async Task<(List<Membership> Items, int TotalCount)> GetActiveMembershipsByCompanyAsync(
            long? companyID, bool? isOffice, string? searchString, int pageIndex, int pageSize)
        {
            var query = _context.Set<Membership>().AsNoTracking()
                .Where(item => item.CompanyID == companyID && item.Active == true && item.IsForeign != true &&
                    (!isOffice.HasValue || (isOffice.Value ? item.IsOffice == true : item.IsOffice != true)) &&
                    !string.IsNullOrWhiteSpace(item.UserName));
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim();
                query = query.Where(item => item.UserName!.Contains(term) ||
                    (item.Name != null && item.Name.Contains(term)) ||
                    (item.Display != null && item.Display.Contains(term)) ||
                    (item.CategoryHRMPhongBanName != null && item.CategoryHRMPhongBanName.Contains(term)));
            }
            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(item => item.Name).ThenBy(item => item.ID)
                .Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }

        public async Task<List<HRMMembershipLuongVaPhuCap>> GetByMemberShipCodeAndDate(long? companyID, string membershipCode, DateTime date)
        {
            return await DbSet().AsNoTracking().Where(item => item.CompanyID == companyID &&
                item.MembershipCode == membershipCode && item.Date.HasValue &&
                item.Date.Value >= new DateTime(date.Year, date.Month, 1) &&
                item.Date.Value < new DateTime(date.Year, date.Month, 1).AddMonths(1)).ToListAsync();
        }

        public async Task<List<HRMMembershipLuongVaPhuCap>> GetDefaultByMemberShipCodeAsync(
            long? companyID, string membershipCode)
        {
            return await DbSet().AsNoTracking()
                .Where(item => item.CompanyID == companyID && item.MembershipCode == membershipCode &&
                    !item.Date.HasValue)
                .OrderByDescending(item => item.ID)
                .ToListAsync();
        }

        public async Task<List<HRMMembershipLuongVaPhuCap>> GetByCompanyAndMonthAsync(long? companyID, DateTime date)
        {
            return await DbSet().Where(item => item.CompanyID == companyID && item.Date.HasValue &&
                item.Date.Value.Year == date.Year && item.Date.Value.Month == date.Month).ToListAsync();
        }

        public async Task<List<HRMMembershipLuongVaPhuCap>> GetByCompanyDefaultAsync(long? companyID)
        {
            return await DbSet().Where(item => item.CompanyID == companyID && !item.Date.HasValue).ToListAsync();
        }

        public async Task<List<Membership>> GetMembershipsByCompanyAndCodesAsync(long? companyID, IReadOnlyCollection<string> codes)
        {
            return await _context.Set<Membership>().AsNoTracking().Where(m => m.CompanyID == companyID && m.Active == true && codes.Contains(m.UserName!)).ToListAsync();
        }

        public async Task<List<CategoryHRMLuongvaPhucap>> GetCategoriesByCompanyAsync(long? companyID) =>
            await _context.Set<CategoryHRMLuongvaPhucap>().AsNoTracking()
                .Where(c => c.CompanyID == companyID && c.Active == true).ToListAsync();

        public async Task<List<Company>> GetCompaniesByNamesAsync(IReadOnlyCollection<string> names)
        {
            return await _context.Set<Company>().AsNoTracking().Where(c => c.Active == true && names.Contains(c.Name!)).ToListAsync();
        }

        public async Task<bool> UserCanAccessCompanyAsync(long? membershipID, long? companyID) =>
            await _context.Set<MembershipCompany>().AsNoTracking().AnyAsync(link => link.ParentID == membershipID && link.CompanyID == companyID && link.Active == true);

    }
}
