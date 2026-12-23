using Microsoft.EntityFrameworkCore;
using RDData.Model;
using RDRepository.Interface;

namespace RDRepository.Implement;

public class ApprovalOvertimeEmployeeRepository : IApprovalOvertimeEmployeeRepository
{
    private const int OvertimeIdBatchSize = 500;
    private readonly RDContext.Context.Context _context;

    public ApprovalOvertimeEmployeeRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public async Task<List<(RDModels.Entities.ApprovalRequest ApprovalRequest, ApprovalOvertimeEmployee Employee)>> GetApprovedOvertimeForEmployeeAsync(string employeeCode)
    {
        if (string.IsNullOrWhiteSpace(employeeCode))
            return new List<(RDModels.Entities.ApprovalRequest, ApprovalOvertimeEmployee)>();

        var rows = await _context.ApprovalOvertimeEmployee
            .AsNoTracking()
            .Where(employee => employee.EmployeeCode == employeeCode
                && employee.ApprovalOvertime.ApprovalRequest.Status == "Approved"
                && !employee.ApprovalOvertime.ApprovalRequest.IsDeleted)
            .Select(employee => new
            {
                Request = employee.ApprovalOvertime.ApprovalRequest,
                Employee = employee
            })
            .ToListAsync();

        return rows.Select(row => (row.Request, row.Employee)).ToList();
    }

    public async Task<Dictionary<string, decimal>> GetApprovedEmployeesForAttendanceSummaryAsync(
        DateTime overtimeDate,
        HashSet<string> employeeCodes)
    {
        if (employeeCodes.Count == 0)
        {
            return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        }

        var date = overtimeDate.Date;
        var records = await _context.ApprovalOvertimeEmployee
            .AsNoTracking()
            .Where(employee => employee.OvertimeDate >= date
                && employee.OvertimeDate < date.AddDays(1)
                && employee.EmployeeCode != null
                && employeeCodes.Contains(employee.EmployeeCode.Trim())
                && employee.ApprovalOvertime.ApprovalRequest.Status == "Approved"
                && !employee.ApprovalOvertime.ApprovalRequest.IsDeleted)
            .Select(employee => new { employee.EmployeeCode, employee.TotalHours })
            .ToListAsync();

        return records
            .GroupBy(employee => employee.EmployeeCode!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(employee => employee.TotalHours),
                StringComparer.OrdinalIgnoreCase);
    }

    public async Task<Dictionary<int, string>> GetDepartmentNamesByOvertimeIdsAsync(List<int> overtimeIds)
    {
        var departmentNamesByOvertimeId = new Dictionary<int, string>();
        var distinctOvertimeIds = overtimeIds.Distinct().ToList();

        foreach (var overtimeIdBatch in distinctOvertimeIds.Chunk(OvertimeIdBatchSize))
        {
            var departmentNames = await _context.ApprovalOvertimeEmployee
                .AsNoTracking()
                .Where(employee => overtimeIdBatch.Contains(employee.ApprovalOvertimeId)
                    && employee.DepartmentName != null
                    && employee.DepartmentName != string.Empty)
                .Select(employee => new
                {
                    employee.ApprovalOvertimeId,
                    employee.DepartmentName
                })
                .ToListAsync();

            var batchDepartmentNamesByOvertimeId = departmentNames
                .GroupBy(employee => employee.ApprovalOvertimeId)
                .ToDictionary(
                    group => group.Key,
                    group => string.Join(", ", group
                        .Select(employee => employee.DepartmentName!.Trim())
                        .Distinct()));

            foreach (var batchDepartmentNames in batchDepartmentNamesByOvertimeId)
            {
                departmentNamesByOvertimeId[batchDepartmentNames.Key] = batchDepartmentNames.Value;
            }
        }

        return departmentNamesByOvertimeId;
    }

    public async Task<Dictionary<int, List<HRMTangCaDepartmentOptionDto>>> GetDepartmentsByOvertimeIdsAsync(
        List<int> overtimeIds)
    {
        var departmentsByOvertimeId = new Dictionary<int, List<HRMTangCaDepartmentOptionDto>>();
        var distinctOvertimeIds = overtimeIds.Distinct().ToList();

        foreach (var overtimeIdBatch in distinctOvertimeIds.Chunk(OvertimeIdBatchSize))
        {
            var employees = await _context.ApprovalOvertimeEmployee
                .AsNoTracking()
                .Where(employee => overtimeIdBatch.Contains(employee.ApprovalOvertimeId)
                    && ((employee.DepartmentId.HasValue && employee.DepartmentId.Value > 0)
                        || (employee.DepartmentName != null && employee.DepartmentName != string.Empty)))
                .Select(employee => new
                {
                    employee.ApprovalOvertimeId,
                    employee.DepartmentId,
                    employee.DepartmentName
                })
                .ToListAsync();

            foreach (var overtimeGroup in employees.GroupBy(employee => employee.ApprovalOvertimeId))
            {
                departmentsByOvertimeId[overtimeGroup.Key] = overtimeGroup
                    .GroupBy(employee => employee.DepartmentId.HasValue && employee.DepartmentId.Value > 0
                        ? $"id:{employee.DepartmentId.Value}"
                        : $"name:{employee.DepartmentName?.Trim()}", StringComparer.OrdinalIgnoreCase)
                    .Select(group =>
                    {
                        var department = group.FirstOrDefault(employee =>
                            !string.IsNullOrWhiteSpace(employee.DepartmentName)) ?? group.First();
                        return new HRMTangCaDepartmentOptionDto
                        {
                            Id = department.DepartmentId.HasValue && department.DepartmentId.Value > 0
                                ? department.DepartmentId
                                : null,
                            Name = department.DepartmentName?.Trim() ?? string.Empty
                        };
                    })
                    .ToList();
            }
        }

        return departmentsByOvertimeId;
    }

    public async Task<HRMTangCaFilterOptionsDto> GetFilterOptionsAsync(long? companyId)
    {
        var query = _context.ApprovalOvertimeEmployee
            .AsNoTracking()
            .Where(employee =>
                employee.ApprovalOvertime.ApprovalRequest.Status == "Approved" &&
                !employee.ApprovalOvertime.ApprovalRequest.IsDeleted);

        if (companyId.HasValue && companyId.Value > 0)
        {
            query = query.Where(employee => employee.ApprovalOvertime.CompanyId == companyId.Value);
        }

        var departmentOptions = await query
            .Where(employee => employee.DepartmentId.HasValue && employee.DepartmentId.Value > 0)
            .Select(employee => new HRMTangCaDepartmentOptionDto
            {
                Id = employee.DepartmentId,
                Name = employee.DepartmentName ?? string.Empty
            })
            .Distinct()
            .ToListAsync();

        var requestDepartmentOptions = await query
            .Where(employee => employee.ApprovalOvertime.RequestDepartmentId.HasValue
                && employee.ApprovalOvertime.RequestDepartmentId.Value > 0)
            .Select(employee => new HRMTangCaRequestDepartmentOptionDto
            {
                Id = employee.ApprovalOvertime.RequestDepartmentId,
                Name = employee.ApprovalOvertime.RequestDepartmentName ?? string.Empty
            })
            .Distinct()
            .ToListAsync();

        // Một Id có thể có nhiều tên theo thời gian; giữ một option cho mỗi Id rồi sort theo tên.
        return new HRMTangCaFilterOptionsDto
        {
            Departments = departmentOptions
                .GroupBy(option => option.Id)
                .Select(group => group.First())
                .OrderBy(option => option.Name)
                .ToList(),
            RequestDepartments = requestDepartmentOptions
                .GroupBy(option => option.Id)
                .Select(group => group.First())
                .OrderBy(option => option.Name)
                .ToList()
        };
    }

    public async Task<HRMTangCaEmployeeOptionsPagedDto> GetEmployeeOptionsAsync(
        HRMTangCaEmployeeOptionsFilterDto filter)
    {
        var employeeQuery = BuildApprovedEmployeeQuery(filter, includeSelectedEmployees: false)
            .Where(employee => employee.EmployeeCode != null && employee.EmployeeCode != string.Empty);
        var canonicalEmployees = employeeQuery.GroupBy(employee => employee.EmployeeCode!)
            .Select(group => new { EmployeeCode = group.Key, Id = group.Min(employee => employee.Id) });
        var optionsQuery =
            from employee in employeeQuery
            join canonicalEmployee in canonicalEmployees
                on new { EmployeeCode = employee.EmployeeCode!, employee.Id }
                equals new { canonicalEmployee.EmployeeCode, canonicalEmployee.Id }
            select new HRMTangCaEmployeeOptionDto
            {
                EmployeeCode = employee.EmployeeCode!,
                EmployeeName = employee.EmployeeName
            };
        var searchText = filter.EmployeeSearchString?.Trim();
        if (!string.IsNullOrEmpty(searchText))
        {
            optionsQuery = optionsQuery.Where(option =>
                option.EmployeeCode.Contains(searchText)
                || (option.EmployeeName != null && option.EmployeeName.Contains(searchText)));
        }

        var totalCount = await optionsQuery.CountAsync();
        var pageOffset = (int)Math.Min((long)(filter.Page - 1) * filter.PageSize, int.MaxValue);
        var items = await optionsQuery.OrderBy(option => option.EmployeeCode)
            .Skip(pageOffset).Take(filter.PageSize).ToListAsync();
        return new HRMTangCaEmployeeOptionsPagedDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<List<HRMTangCaDepartmentOptionDto>> GetEmployeeDepartmentOptionsAsync(
        HRMTangCaEmployeeFilterDto filter)
    {
        var departments = await BuildApprovedEmployeeQuery(
                filter, includeSelectedEmployees: false, includeSelectedDepartments: false)
            .Where(employee => employee.DepartmentId.HasValue && employee.DepartmentId.Value > 0)
            .Select(employee => new { employee.Id, employee.DepartmentId, employee.DepartmentName })
            .ToListAsync();
        return departments.GroupBy(employee => employee.DepartmentId)
            .Select(group => new HRMTangCaDepartmentOptionDto
            {
                Id = group.Key,
                Name = group.OrderBy(employee => employee.Id).First().DepartmentName ?? string.Empty
            })
            .OrderBy(option => option.Name).ToList();
    }

    public async Task<List<HRMTangCaRequestDepartmentOptionDto>> GetEmployeeRequestDepartmentOptionsAsync(
        HRMTangCaEmployeeFilterDto filter)
    {
        var options = await BuildApprovedEmployeeQuery(filter, includeSelectedRequestDepartments: false)
            .Where(employee => employee.ApprovalOvertime.RequestDepartmentId.HasValue
                && employee.ApprovalOvertime.RequestDepartmentId.Value > 0)
            .Select(employee => new
            {
                employee.ApprovalOvertime.RequestDepartmentId,
                employee.ApprovalOvertime.RequestDepartmentName
            })
            .Distinct().ToListAsync();
        return options.GroupBy(option => option.RequestDepartmentId)
            .Select(group => new HRMTangCaRequestDepartmentOptionDto
            {
                Id = group.Key,
                Name = group.Select(option => option.RequestDepartmentName ?? string.Empty)
                    .OrderBy(name => name).First()
            })
            .OrderBy(option => option.Name).ToList();
    }

    public async Task<List<(string EmployeeCode, DateTime Date, TimeSpan Start, TimeSpan End)>> GetApprovedIntervalsForAttendanceAsync(
        long companyId, List<string> employeeCodes, DateTime fromDate, DateTime endExclusive)
    {
        if (employeeCodes.Count == 0)
            return new();

        var rows = await BuildApprovedEmployeeQuery(new HRMTangCaEmployeeFilterDto
            {
                CompanyId = companyId,
                FromDate = fromDate,
                EmployeeCodes = employeeCodes
            })
            .Where(employee => employee.OvertimeDate < endExclusive)
            .Select(employee => new { employee.EmployeeCode, employee.OvertimeDate, employee.StartTime, employee.EndTime })
            .ToListAsync();
        return rows.Select(row => (row.EmployeeCode!, row.OvertimeDate.Date, row.StartTime, row.EndTime)).ToList();
    }

    public async Task<(List<HRMTangCaEmployeeDto> Items, int TotalCount)> GetApprovedEmployeesPagedAsync(
        HRMTangCaEmployeeFilterDto filter)
    {
        var employeeQuery = BuildApprovedEmployeeDetailQuery(filter);
        var totalCount = await employeeQuery.CountAsync();
        var orderedEmployeeQuery = ApplyEmployeeOrderBy(
            employeeQuery,
            filter.SortBy,
            filter.SortDirection);
        var pageOffset = (filter.Page - 1) * filter.PageSize;

        var items = await orderedEmployeeQuery
            .Skip(pageOffset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<List<HRMTangCaEmployeeDto>> GetApprovedEmployeesForExportAsync(
        HRMTangCaEmployeeFilterDto filter)
    {
        var orderedEmployeeQuery = ApplyEmployeeOrderBy(
            BuildApprovedEmployeeDetailQuery(filter),
            filter.SortBy,
            filter.SortDirection);

        return await orderedEmployeeQuery.ToListAsync();
    }

    public async Task<HRMTangCaReportDto> GetApprovedReportAsync(HRMTangCaReportFilterDto filter)
    {
        var overtimeEmployeeQuery = BuildApprovedReportQuery(filter);
        var totalHours = await overtimeEmployeeQuery
            .SumAsync(employee => (decimal?)employee.TotalHours) ?? 0;
        var employeeCount = await overtimeEmployeeQuery
            .Select(employee => employee.EmployeeId)
            .Distinct()
            .CountAsync();

        var departmentHours = await overtimeEmployeeQuery
            .GroupBy(employee => new
            {
                employee.DepartmentId,
                employee.DepartmentName
            })
            .Select(departmentGroup => new HRMTangCaDepartmentChartDto
            {
                DepartmentId = departmentGroup.Key.DepartmentId,
                DepartmentName = departmentGroup.Key.DepartmentName ?? string.Empty,
                TotalHours = departmentGroup.Sum(employee => employee.TotalHours)
            })
            .OrderByDescending(department => department.TotalHours)
            .ToListAsync();

        var requestDepartmentHours = await overtimeEmployeeQuery
            .GroupBy(employee => new
            {
                employee.ApprovalOvertime.RequestDepartmentId,
                employee.ApprovalOvertime.RequestDepartmentName
            })
            .Select(requestDepartmentGroup => new HRMTangCaRequestDepartmentChartDto
            {
                RequestDepartmentId = requestDepartmentGroup.Key.RequestDepartmentId,
                RequestDepartmentName = requestDepartmentGroup.Key.RequestDepartmentName ?? string.Empty,
                TotalHours = requestDepartmentGroup.Sum(employee => employee.TotalHours)
            })
            .OrderByDescending(requestDepartment => requestDepartment.TotalHours)
            .ToListAsync();

        var divisionHours = await overtimeEmployeeQuery
            .GroupBy(employee => employee.ApprovalOvertime.IsOffice)
            .Select(divisionGroup => new HRMTangCaDivisionChartDto
            {
                IsOffice = divisionGroup.Key,
                TotalHours = divisionGroup.Sum(employee => employee.TotalHours)
            })
            .ToListAsync();

        foreach (var division in divisionHours)
        {
            division.Percentage = totalHours > 0
                ? Math.Round(division.TotalHours / totalHours * 100, 2)
                : 0;
        }

        var dailyTrends = await overtimeEmployeeQuery
            .GroupBy(employee => employee.OvertimeDate.Date)
            .Select(dateGroup => new HRMTangCaTrendChartDto
            {
                Date = dateGroup.Key,
                TotalHours = dateGroup.Sum(employee => employee.TotalHours)
            })
            .OrderBy(item => item.Date)
            .ToListAsync();

        var topDepartment = departmentHours.FirstOrDefault();

        return new HRMTangCaReportDto
        {
            TotalHours = totalHours,
            EmployeeCount = employeeCount,
            AverageHoursPerEmployee = employeeCount > 0
                ? Math.Round(totalHours / employeeCount, 2)
                : 0,
            TopDepartment = topDepartment?.DepartmentName ?? string.Empty,
            TopDepartmentHours = topDepartment?.TotalHours ?? 0,
            DepartmentHours = departmentHours,
            RequestDepartmentHours = requestDepartmentHours,
            DivisionHours = divisionHours,
            DailyTrends = dailyTrends
        };
    }

    private IQueryable<HRMTangCaEmployeeDto> BuildApprovedEmployeeDetailQuery(
        HRMTangCaEmployeeFilterDto filter)
    {
        return BuildApprovedEmployeeQuery(filter)
            .Select(employee => new HRMTangCaEmployeeDto
            {
                Id = employee.Id,
                ApprovalOvertimeId = employee.ApprovalOvertimeId,
                ApprovalRequestId = employee.ApprovalOvertime.ApprovalRequestId,
                RequestCode = employee.ApprovalOvertime.ApprovalRequest.RequestCode,
                EmployeeId = employee.EmployeeId,
                EmployeeCode = employee.EmployeeCode ?? string.Empty,
                EmployeeName = employee.EmployeeName ?? string.Empty,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.DepartmentName ?? string.Empty,
                IsOffice = employee.ApprovalOvertime.IsOffice,
                RequestDepartmentId = employee.ApprovalOvertime.RequestDepartmentId,
                RequestDepartmentName = employee.ApprovalOvertime.RequestDepartmentName ?? string.Empty,
                OvertimeDate = employee.OvertimeDate,
                StartTime = employee.StartTime,
                EndTime = employee.EndTime,
                TotalMinutes = employee.TotalMinutes,
                TotalHours = employee.TotalHours,
                CompletedDate = employee.ApprovalOvertime.ApprovalRequest.CompletedDate,
                SignatureOrNote = employee.SignatureOrNote
            });
    }

    private IQueryable<ApprovalOvertimeEmployee> BuildApprovedEmployeeQuery(
        HRMTangCaEmployeeFilterDto filter,
        bool includeSelectedEmployees = true,
        bool includeSelectedDepartments = true,
        bool includeSelectedRequestDepartments = true)
    {
        var query = _context.ApprovalOvertimeEmployee
            .AsNoTracking()
            .Where(employee =>
                employee.ApprovalOvertime.ApprovalRequest.Status == "Approved" &&
                !employee.ApprovalOvertime.ApprovalRequest.IsDeleted);

        if (filter.CompanyId.HasValue && filter.CompanyId.Value > 0)
        {
            query = query.Where(employee =>
                employee.ApprovalOvertime.CompanyId == filter.CompanyId.Value);
        }

        if (filter.FromDate.HasValue)
        {
            var fromDate = filter.FromDate.Value.Date;
            query = query.Where(employee => employee.OvertimeDate >= fromDate);
        }

        if (filter.ToDate.HasValue)
        {
            var toDate = filter.ToDate.Value.Date;
            query = query.Where(employee => employee.OvertimeDate <= toDate);
        }

        if (includeSelectedDepartments)
        {
            var departmentIds = filter.DepartmentIds
                ?? (filter.DepartmentId.HasValue && filter.DepartmentId.Value > 0
                    ? new List<int> { filter.DepartmentId.Value }
                    : new List<int>());
            if (departmentIds.Count > 0)
            {
                query = query.Where(employee =>
                    employee.DepartmentId.HasValue && departmentIds.Contains(employee.DepartmentId.Value));
            }
        }

        var employeeCodes = filter.EmployeeCodes;
        if (includeSelectedEmployees && employeeCodes?.Count > 0)
        {
            query = query.Where(employee =>
                employee.EmployeeCode != null && employeeCodes.Contains(employee.EmployeeCode));
        }

        if (includeSelectedRequestDepartments)
        {
            var requestDepartmentIds = filter.RequestDepartmentIds
                ?? (filter.RequestDepartmentId.HasValue && filter.RequestDepartmentId.Value > 0
                    ? new List<long> { filter.RequestDepartmentId.Value }
                    : new List<long>());
            if (requestDepartmentIds.Count > 0)
            {
                query = query.Where(employee =>
                    employee.ApprovalOvertime.RequestDepartmentId.HasValue
                    && requestDepartmentIds.Contains(employee.ApprovalOvertime.RequestDepartmentId.Value));
            }
        }

        if (filter.IsOffice.HasValue)
        {
            query = query.Where(employee =>
                employee.ApprovalOvertime.IsOffice == filter.IsOffice.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.Trim();
            query = query.Where(employee =>
                (employee.EmployeeCode != null && employee.EmployeeCode.Contains(keyword)) ||
                (employee.EmployeeName != null && employee.EmployeeName.Contains(keyword)));
        }

        return query;
    }

    private IQueryable<ApprovalOvertimeEmployee> BuildApprovedReportQuery(
        HRMTangCaReportFilterDto filter)
    {
        var query = _context.ApprovalOvertimeEmployee
            .AsNoTracking()
            .Where(employee =>
                employee.ApprovalOvertime.ApprovalRequest.Status == "Approved" &&
                !employee.ApprovalOvertime.ApprovalRequest.IsDeleted);

        if (filter.CompanyId.HasValue && filter.CompanyId.Value > 0)
        {
            query = query.Where(employee =>
                employee.ApprovalOvertime.CompanyId == filter.CompanyId.Value);
        }

        if (filter.FromDate.HasValue)
        {
            var fromDate = filter.FromDate.Value.Date;
            query = query.Where(employee => employee.OvertimeDate >= fromDate);
        }

        if (filter.ToDate.HasValue)
        {
            var toDateExclusive = filter.ToDate.Value.Date.AddDays(1);
            query = query.Where(employee => employee.OvertimeDate < toDateExclusive);
        }

        return query;
    }

    private static IOrderedQueryable<HRMTangCaEmployeeDto> ApplyEmployeeOrderBy(
        IQueryable<HRMTangCaEmployeeDto> query,
        string? sortBy,
        string? sortDirection)
    {
        var isAscending = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);

        return (sortBy ?? string.Empty).ToLowerInvariant() switch
        {
            "id" => isAscending
                ? query.OrderBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.Id),
            "employeename" => isAscending
                ? query.OrderBy(employee => employee.EmployeeName).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.EmployeeName).ThenByDescending(employee => employee.Id),
            "department" or "departmentname" => isAscending
                ? query.OrderBy(employee => employee.DepartmentName).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.DepartmentName).ThenByDescending(employee => employee.Id),
            "division" or "isoffice" => isAscending
                ? query.OrderBy(employee => employee.IsOffice).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.IsOffice).ThenByDescending(employee => employee.Id),
            "requestcode" => isAscending
                ? query.OrderBy(employee => employee.RequestCode).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.RequestCode).ThenByDescending(employee => employee.Id),
            "requestdepartmentname" => isAscending
                ? query.OrderBy(employee => employee.RequestDepartmentName).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.RequestDepartmentName).ThenByDescending(employee => employee.Id),
            "overtimedate" => isAscending
                ? query.OrderBy(employee => employee.OvertimeDate).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.OvertimeDate).ThenByDescending(employee => employee.Id),
            "starttime" => isAscending
                ? query.OrderBy(employee => employee.StartTime).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.StartTime).ThenByDescending(employee => employee.Id),
            "endtime" => isAscending
                ? query.OrderBy(employee => employee.EndTime).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.EndTime).ThenByDescending(employee => employee.Id),
            "totalhours" => isAscending
                ? query.OrderBy(employee => employee.TotalHours).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.TotalHours).ThenByDescending(employee => employee.Id),
            "completeddate" => isAscending
                ? query.OrderBy(employee => employee.CompletedDate).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.CompletedDate).ThenByDescending(employee => employee.Id),
            _ => isAscending
                ? query.OrderBy(employee => employee.EmployeeCode).ThenBy(employee => employee.OvertimeDate).ThenBy(employee => employee.Id)
                : query.OrderByDescending(employee => employee.EmployeeCode).ThenByDescending(employee => employee.OvertimeDate).ThenByDescending(employee => employee.Id)
        };
    }
}
