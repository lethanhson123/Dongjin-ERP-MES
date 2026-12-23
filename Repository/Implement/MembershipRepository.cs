namespace Repository.Implement
{
    public class MembershipRepository : BaseRepository<Membership>
    , IMembershipRepository
    {
    private readonly Context.Context.Context _context;
    public MembershipRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }

        public async Task<(List<Membership> Employees, int Count)> GetActiveEmployeesPagedAsync(
            string? searchString,
            int pageIndex,
            int pageSize)
        {
            var safePageSize = pageSize switch
            {
                50 => 50,
                100 => 100,
                _ => 20
            };
            var pageOffset = (int)Math.Min(
                (long)Math.Max(0, pageIndex) * safePageSize,
                int.MaxValue);
            var employeeQuery = _context.Membership
                .AsNoTracking()
                .Where(employee => employee.Active == true
                    && employee.UserName != null
                    && employee.UserName != string.Empty);

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var normalizedSearchString = searchString.Trim();
                employeeQuery = employeeQuery.Where(employee =>
                    employee.UserName!.Contains(normalizedSearchString)
                    || (employee.Name != null && employee.Name.Contains(normalizedSearchString)));
            }

            var count = await employeeQuery.CountAsync();
            var employees = await employeeQuery
                .OrderBy(employee => employee.UserName)
                .ThenBy(employee => employee.ID)
                .Skip(pageOffset)
                .Take(safePageSize)
                .Select(employee => new Membership
                {
                    ID = employee.ID,
                    UserName = employee.UserName,
                    Name = employee.Name,
                    CategoryHRMPhongBanName = employee.CategoryHRMPhongBanName
                })
                .ToListAsync();

            return (employees, count);
        }

        public async Task<(List<Membership> Employees, int Count)> GetOrganizationMembersPagedAsync(
            long companyId, string? searchString, int pageIndex, int pageSize,
            string sortField, bool sortDescending, List<long>? departmentIDs, int? assignmentStatus)
        {
            var safePageSize = pageSize switch
            {
                10 => 10,
                20 => 20,
                50 => 50,
                100 => 100,
                1000 => 1000,
                _ => 20
            };
            var pageOffset = (int)Math.Min((long)Math.Max(0, pageIndex) * safePageSize, int.MaxValue);
            var query = _context.Membership.AsNoTracking()
                .Where(employee => employee.Active == true && employee.CompanyID == companyId
                    && employee.UserName != null && employee.UserName != string.Empty);

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var keyword = searchString.Trim();
                query = query.Where(employee =>
                    employee.UserName!.Contains(keyword)
                    || (employee.Name != null && employee.Name.Contains(keyword))
                    || (employee.CategoryHRMPhongBanName != null && employee.CategoryHRMPhongBanName.Contains(keyword)));
            }

            if (departmentIDs != null && departmentIDs.Count > 0)
            {
                query = query.Where(employee => employee.CategoryHRMPhongBanID.HasValue
                    && departmentIDs.Contains(employee.CategoryHRMPhongBanID.Value));
            }

            if (assignmentStatus == 1)
            {
                query = query.Where(employee => employee.CategoryHRMCapDoToChucID.HasValue);
            }
            else if (assignmentStatus == 2)
            {
                query = query.Where(employee => !employee.CategoryHRMCapDoToChucID.HasValue);
            }

            var count = await query.CountAsync();
            IOrderedQueryable<Membership> orderedQuery = sortField switch
            {
                "Name" => sortDescending
                    ? query.OrderByDescending(employee => employee.Name)
                    : query.OrderBy(employee => employee.Name),
                "Department" => sortDescending
                    ? query.OrderByDescending(employee => employee.CategoryHRMPhongBanName)
                    : query.OrderBy(employee => employee.CategoryHRMPhongBanName),
                "Level" => sortDescending
                    ? query.OrderByDescending(employee => employee.CategoryHRMCapDoToChucID)
                    : query.OrderBy(employee => employee.CategoryHRMCapDoToChucID),
                _ => sortDescending
                    ? query.OrderByDescending(employee => employee.UserName)
                    : query.OrderBy(employee => employee.UserName)
            };
            var employees = orderedQuery.ThenBy(employee => employee.ID)
                .Skip(pageOffset).Take(safePageSize)
                .Select(employee => new Membership
                {
                    ID = employee.ID,
                    CompanyID = employee.CompanyID,
                    UserName = employee.UserName,
                    Name = employee.Name,
                    CategoryHRMPhongBanID = employee.CategoryHRMPhongBanID,
                    CategoryHRMPhongBanName = employee.CategoryHRMPhongBanName,
                    CategoryHRMCapDoToChucID = employee.CategoryHRMCapDoToChucID,
                    DirectManagerMembershipID = employee.DirectManagerMembershipID
                }).ToListAsync();

            return (await employees, count);
        }

        public async Task<List<Membership>> GetOrganizationChartMembersAsync(long companyId)
        {
            return await _context.Membership.AsNoTracking()
                .Where(employee => employee.Active == true && employee.CompanyID == companyId
                    && employee.UserName != null && employee.UserName != string.Empty
                    && employee.CategoryHRMCapDoToChucID.HasValue)
                .OrderBy(employee => employee.CategoryHRMCapDoToChucID)
                .ThenBy(employee => employee.UserName)
                .ThenBy(employee => employee.ID)
                .Select(employee => new Membership
                {
                    ID = employee.ID,
                    CompanyID = employee.CompanyID,
                    UserName = employee.UserName,
                    Name = employee.Name,
                    NameKorean = employee.NameKorean,
                    CategoryHRMPhongBanID = employee.CategoryHRMPhongBanID,
                    CategoryHRMPhongBanName = employee.CategoryHRMPhongBanName,
                    DepartmentKorean = employee.DepartmentKorean,
                    CategoryHRMChucDanhName = employee.CategoryHRMChucDanhName,
                    CategoryPositionName = employee.CategoryPositionName,
                    PositionKorean = employee.PositionKorean,
                    Rank = employee.Rank,
                    RankKorean = employee.RankKorean,
                    CategoryHRMCapDoToChucID = employee.CategoryHRMCapDoToChucID,
                    DirectManagerMembershipID = employee.DirectManagerMembershipID
                })
                .ToListAsync();
        }

        public async Task<List<CategoryHRMPhongBan>> GetActiveOrganizationDepartmentsAsync(long companyId)
        {
            var departmentIDs = await _context.Membership.AsNoTracking()
                .Where(employee => employee.Active == true && employee.CompanyID == companyId
                    && employee.CategoryHRMPhongBanID.HasValue && employee.CategoryHRMPhongBanID > 0)
                .Select(employee => employee.CategoryHRMPhongBanID!.Value)
                .Distinct()
                .ToListAsync();

            if (departmentIDs.Count == 0)
            {
                return new List<CategoryHRMPhongBan>();
            }

            return await _context.Set<CategoryHRMPhongBan>().AsNoTracking()
                .Where(department => department.Active == true && departmentIDs.Contains(department.ID))
                .OrderBy(department => department.Name)
                .ThenBy(department => department.ID)
                .ToListAsync();
        }

        public async Task<List<Membership>> GetOrganizationManagerCandidatesAsync(long companyId)
        {
            return await _context.Membership.AsNoTracking()
                .Where(employee => employee.Active == true && employee.CompanyID == companyId
                    && employee.CategoryHRMCapDoToChucID != null
                    && _context.Set<CategoryHRMCapDoToChuc>().Any(level =>
                        level.ID == employee.CategoryHRMCapDoToChucID && level.Active == true && level.IsManagement == true))
                .OrderBy(employee => employee.UserName)
                .ThenBy(employee => employee.ID)
                .Select(employee => new Membership
                {
                    ID = employee.ID,
                    UserName = employee.UserName,
                    Name = employee.Name,
                    CategoryHRMPhongBanName = employee.CategoryHRMPhongBanName
                })
                .ToListAsync();
        }

        public async Task<List<long>> GetOrganizationDirectManagerIDsAsync(long companyId)
        {
            return await _context.Membership.AsNoTracking()
                .Where(employee => employee.Active == true && employee.CompanyID == companyId
                    && employee.DirectManagerMembershipID.HasValue)
                .Select(employee => employee.DirectManagerMembershipID!.Value)
                .Distinct()
                .ToListAsync();
        }

        public async Task<(bool IsValid, string Message, int Count)> UpdateOrganizationAssignmentAsync(
            long membershipId, long? categoryHRMCapDoToChucID, long? directManagerMembershipID)
        {
            var membership = await _context.Membership.FirstOrDefaultAsync(employee => employee.ID == membershipId);
            if (membership == null) return (false, "Không tìm thấy nhân viên.", 0);
            if (directManagerMembershipID == membershipId)
                return (false, "Không thể chọn chính nhân viên làm quản lý.", 0);

            if (directManagerMembershipID.HasValue && directManagerMembershipID != membership.DirectManagerMembershipID)
            {
                var managerExists = await _context.Membership.AnyAsync(employee =>
                    employee.ID == directManagerMembershipID.Value && employee.Active == true
                    && employee.CategoryHRMCapDoToChucID != null
                    && _context.Set<CategoryHRMCapDoToChuc>().Any(level =>
                        level.ID == employee.CategoryHRMCapDoToChucID && level.Active == true && level.IsManagement == true));
                if (!managerExists)
                    return (false, "Quản lý phải là nhân viên đang hoạt động, cùng công ty và có cấp độ quản lý.", 0);

                var managerMemberships = await _context.Membership.AsNoTracking()
                    .Select(employee => new Membership
                    {
                        ID = employee.ID,
                        CompanyID = employee.CompanyID,
                        DirectManagerMembershipID = employee.DirectManagerMembershipID
                    })
                    .ToListAsync();
                var visited = new HashSet<long> { membershipId };
                var currentManagerID = directManagerMembershipID;
                while (currentManagerID.HasValue)
                {
                    if (!visited.Add(currentManagerID.Value))
                        return (false, "Không thể lưu vì quan hệ này tạo vòng lặp quản lý.", 0);
                    var managerMembership = managerMemberships
                        .FirstOrDefault(employee => employee.ID == currentManagerID.Value);
                    if (managerMembership == null)
                        return (false, "Không thể lưu vì không tìm thấy quản lý trong liên kết hiện có.", 0);
                    if (managerMembership.CompanyID != membership.CompanyID)
                        return (false, "Không thể lưu vì người quản lý không thuộc cùng công ty.", 0);
                    currentManagerID = managerMembership.DirectManagerMembershipID;
                }
            }

            if (categoryHRMCapDoToChucID.HasValue)
            {
                var categoryExists = await _context.Set<CategoryHRMCapDoToChuc>().AnyAsync(level =>
                    level.ID == categoryHRMCapDoToChucID.Value
                    && level.CompanyID == membership.CompanyID
                    && level.Active == true);
                if (!categoryExists)
                    return (false, "Cấp độ sơ đồ không tồn tại hoặc không thuộc công ty của nhân viên.", 0);
            }

            membership.CategoryHRMCapDoToChucID = categoryHRMCapDoToChucID;
            membership.DirectManagerMembershipID = directManagerMembershipID;
            membership.UpdateDate = DateTime.Now;
            membership.RowVersion = (membership.RowVersion ?? 0) + 1;
            return (true, string.Empty, await _context.SaveChangesAsync());
        }

        public async Task<List<Membership>> GetActiveWorkersByCodesAsync(
            long companyId, List<string> employeeCodes, CancellationToken cancellationToken = default)
        {
            return await _context.Membership.AsNoTracking()
                .Where(employee => employee.Active == true && employee.CompanyID == companyId
                    && (employee.IsOffice == false || employee.IsOffice == null)
                    && employee.UserName != null && employeeCodes.Contains(employee.UserName))
                .Select(employee => new Membership
                {
                    ID = employee.ID, UserName = employee.UserName, Name = employee.Name,
                    CategoryHRMPhongBanID = employee.CategoryHRMPhongBanID,
                    CategoryHRMPhongBanName = employee.CategoryHRMPhongBanName
                }).ToListAsync(cancellationToken);
        }

        public async Task<List<Membership>> GetActiveWorkersAsync(
            long companyId, string? search, int take, CancellationToken cancellationToken = default)
        {
            var query = _context.Membership
                .AsNoTracking()
                .Where(employee => employee.Active == true
                    && employee.UserName != null
                    && employee.UserName != string.Empty
                    && employee.CompanyID == companyId
                    && (employee.IsOffice == false || employee.IsOffice == null));

            var keyword = search?.Trim();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(employee =>
                    (employee.UserName ?? string.Empty).Contains(keyword)
                    || (employee.Name ?? string.Empty).Contains(keyword));
            }

            return await query
                .OrderByDescending(employee => employee.SortOrder)
                .ThenBy(employee => employee.UserName)
                .Take(take)
                .Select(employee => new Membership
                {
                    ID = employee.ID,
                    UserName = employee.UserName,
                    Name = employee.Name,
                    CategoryHRMPhongBanID = employee.CategoryHRMPhongBanID,
                    CategoryHRMPhongBanName = employee.CategoryHRMPhongBanName
                })
                .ToListAsync(cancellationToken);
        }
    }
    }

