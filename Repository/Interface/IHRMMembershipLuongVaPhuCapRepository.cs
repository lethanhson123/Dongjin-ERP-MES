namespace Repository.Interface
{
    public interface IHRMMembershipLuongVaPhuCapRepository : IBaseRepository<HRMMembershipLuongVaPhuCap>
    {
        Task<Membership?> GetMembershipByCodeAndCompanyAsync(string membershipCode, long? companyID);
        Task<Membership?> GetMembershipByIDAsync(long membershipID);
        Task<(List<Membership> Items, int TotalCount)> GetActiveMembershipsByCompanyAsync(long? companyID, bool? isOffice, string? searchString, int pageIndex, int pageSize);
        Task<List<HRMMembershipLuongVaPhuCap>> GetByMemberShipCodeAndDate(long? companyID, string membershipCode, DateTime date);
        Task<List<HRMMembershipLuongVaPhuCap>> GetDefaultByMemberShipCodeAsync(long? companyID, string membershipCode);
        Task<List<HRMMembershipLuongVaPhuCap>> GetByCompanyAndMonthAsync(long? companyID, DateTime date);
        Task<List<HRMMembershipLuongVaPhuCap>> GetByCompanyDefaultAsync(long? companyID);
        Task<List<Membership>> GetMembershipsByCompanyAndCodesAsync(long? companyID, IReadOnlyCollection<string> codes);
        Task<List<CategoryHRMLuongvaPhucap>> GetCategoriesByCompanyAsync(long? companyID);
        Task<List<Company>> GetCompaniesByNamesAsync(IReadOnlyCollection<string> names);
        Task<bool> UserCanAccessCompanyAsync(long? membershipID, long? companyID);
    }
}
