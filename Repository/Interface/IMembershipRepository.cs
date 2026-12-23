namespace Repository.Interface
{
    public interface IMembershipRepository : IBaseRepository<Membership>
    {
        Task<(List<Membership> Employees, int Count)> GetActiveEmployeesPagedAsync(
            string? searchString,
            int pageIndex,
            int pageSize);

        // Lookup công nhân active theo công ty, phục vụ form nghỉ phép công nhân HRM.
        Task<List<Membership>> GetActiveWorkersAsync(
            long companyId, string? search, int take, CancellationToken cancellationToken = default);
        Task<List<Membership>> GetActiveWorkersByCodesAsync(
            long companyId, List<string> employeeCodes, CancellationToken cancellationToken = default);
        Task<(List<Membership> Employees, int Count)> GetOrganizationMembersPagedAsync(
            long companyId, string? searchString, int pageIndex, int pageSize,
            string sortField, bool sortDescending, List<long>? departmentIDs, int? assignmentStatus);
        Task<List<Membership>> GetOrganizationChartMembersAsync(long companyId);
        Task<List<CategoryHRMPhongBan>> GetActiveOrganizationDepartmentsAsync(long companyId);
        Task<List<Membership>> GetOrganizationManagerCandidatesAsync(long companyId);
        Task<List<long>> GetOrganizationDirectManagerIDsAsync(long companyId);
        Task<(bool IsValid, string Message, int Count)> UpdateOrganizationAssignmentAsync(
            long membershipId, long? categoryHRMCapDoToChucID, long? directManagerMembershipID);
    }
    }

