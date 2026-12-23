using Microsoft.EntityFrameworkCore;
using RDData.Model;
using RDRepository.Interface;

namespace RDRepository.Implement;

public class ApprovalOvertimeRepository : IApprovalOvertimeRepository
{
    private readonly RDContext.Context.Context _context;

    public ApprovalOvertimeRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public async Task<(List<HRMTangCaOrderDto> Items, int TotalCount)> GetApprovedOrdersPagedAsync(
        HRMTangCaFilterDto filter)
    {
        var query = BuildApprovedOrdersQuery(filter);
        var totalCount = await query.CountAsync();
        var pageOffset = (filter.Page - 1) * filter.PageSize;

        if (IsEmployeeCountSort(filter.SortBy))
        {
            var orderIds = await query.Select(overtime => overtime.Id).ToListAsync();
            var employeeCounts = await GetEmployeeCountsAsync(orderIds);
            var sortedOrderIds = SortOrderIdsByEmployeeCount(
                orderIds,
                employeeCounts,
                filter.SortDirection);
            var pageOrderIds = sortedOrderIds
                .Skip(pageOffset)
                .Take(filter.PageSize)
                .ToList();

            var pageItems = await BuildApprovedOrderDtoQuery(
                    query.Where(overtime => pageOrderIds.Contains(overtime.Id)),
                    filter)
                .ToListAsync();
            var itemsById = pageItems.ToDictionary(order => order.Id);
            var itemsInSortOrder = pageOrderIds
                .Where(itemsById.ContainsKey)
                .Select(orderId => itemsById[orderId])
                .ToList();
            SetEmployeeCounts(itemsInSortOrder, employeeCounts);

            return (itemsInSortOrder, totalCount);
        }

        var items = await BuildApprovedOrderDtoQuery(query, filter)
            .Skip(pageOffset)
            .Take(filter.PageSize)
            .ToListAsync();
        var pageEmployeeCounts = await GetEmployeeCountsAsync(items.Select(order => order.Id));
        SetEmployeeCounts(items, pageEmployeeCounts);

        return (items, totalCount);
    }

    public async Task<List<HRMTangCaOrderDto>> GetApprovedOrdersForExportAsync(
        HRMTangCaFilterDto filter)
    {
        var query = BuildApprovedOrdersQuery(filter);
        var items = await BuildApprovedOrderDtoQuery(query, filter)
            .ToListAsync();
        var employeeCounts = await GetEmployeeCountsAsync(items.Select(order => order.Id));
        SetEmployeeCounts(items, employeeCounts);

        if (IsEmployeeCountSort(filter.SortBy))
        {
            items = SortOrdersByEmployeeCount(items, filter.SortDirection).ToList();
        }

        return items;
    }

    private IQueryable<ApprovalOvertime> BuildApprovedOrdersQuery(HRMTangCaFilterDto filter)
    {
        var query = _context.ApprovalOvertime
            .AsNoTracking()
            .Where(overtime =>
                overtime.ApprovalRequest.Status == "Approved" &&
                !overtime.ApprovalRequest.IsDeleted);

        if (filter.CompanyId.HasValue && filter.CompanyId.Value > 0)
        {
            query = query.Where(overtime => overtime.CompanyId == filter.CompanyId.Value);
        }

        if (filter.FromDate.HasValue)
        {
            var fromDate = filter.FromDate.Value.Date;
            query = query.Where(overtime => overtime.OvertimeDate >= fromDate);
        }

        if (filter.ToDate.HasValue)
        {
            var toDate = filter.ToDate.Value.Date;
            query = query.Where(overtime => overtime.OvertimeDate <= toDate);
        }

        if (filter.DepartmentId.HasValue && filter.DepartmentId.Value > 0)
        {
            query = query.Where(overtime => overtime.Employees
                .Any(employee => employee.DepartmentId == filter.DepartmentId.Value));
        }

        if (filter.RequestDepartmentId.HasValue && filter.RequestDepartmentId.Value > 0)
        {
            query = query.Where(overtime =>
                overtime.RequestDepartmentId == filter.RequestDepartmentId.Value);
        }

        if (filter.IsOffice.HasValue)
        {
            query = query.Where(overtime => overtime.IsOffice == filter.IsOffice.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.Trim();
            query = query.Where(overtime =>
                overtime.ApprovalRequest.RequestCode.Contains(keyword) ||
                _context.ContactPerson
                    .Where(person => person.Id == overtime.ApprovalRequest.CreatedBy)
                    .Any(person =>
                        (person.FullName != null && person.FullName.Contains(keyword)) ||
                        (person.EmployeeCode != null && person.EmployeeCode.Contains(keyword))) ||
                EF.Functions.Like(overtime.ApprovalRequestId.ToString(), $"%{keyword}%") ||
                EF.Functions.Like(overtime.Id.ToString(), $"%{keyword}%"));
        }

        return query;
    }

    private IQueryable<HRMTangCaOrderDto> BuildApprovedOrderDtoQuery(
        IQueryable<ApprovalOvertime> query,
        HRMTangCaFilterDto filter)
    {
        var dtoQuery = query.Select(overtime => new HRMTangCaOrderDto
            {
                Id = overtime.Id,
                ApprovalRequestId = overtime.ApprovalRequestId,
                RequestCode = overtime.ApprovalRequest.RequestCode,
                OvertimeDate = overtime.OvertimeDate,
                CompanyId = overtime.CompanyId,
                IsOffice = overtime.IsOffice,
                RequestDepartmentId = overtime.RequestDepartmentId,
                RequestDepartmentName = overtime.RequestDepartmentName ?? string.Empty,
                EmployeeCount = 0,
                TotalHours = overtime.Employees.Sum(employee => (decimal?)employee.TotalHours) ?? 0,
                Status = overtime.ApprovalRequest.Status,
                CreatorName = _context.ContactPerson
                    .Where(person => person.Id == overtime.ApprovalRequest.CreatedBy)
                    .Select(person => person.FullName ?? person.EmployeeCode)
                    .FirstOrDefault() ?? string.Empty,
                CreatedDate = overtime.ApprovalRequest.CreatedDate,
                CompletedDate = overtime.ApprovalRequest.CompletedDate
            });

        return ApplyOrderBy(dtoQuery, filter.SortBy, filter.SortDirection);
    }

    private async Task<Dictionary<int, int>> GetEmployeeCountsAsync(IEnumerable<int> orderIds)
    {
        var orderIdList = orderIds.ToArray();
        if (orderIdList.Length == 0)
        {
            return new Dictionary<int, int>();
        }

        return await _context.ApprovalOvertimeEmployee
            .AsNoTracking()
            .Where(employee => orderIdList.Contains(employee.ApprovalOvertimeId))
            .GroupBy(employee => employee.ApprovalOvertimeId)
            .Select(group => new
            {
                ApprovalOvertimeId = group.Key,
                EmployeeCount = group.Select(employee => employee.EmployeeId).Distinct().Count()
            })
            .ToDictionaryAsync(result => result.ApprovalOvertimeId, result => result.EmployeeCount);
    }

    private static void SetEmployeeCounts(
        IEnumerable<HRMTangCaOrderDto> orders,
        IReadOnlyDictionary<int, int> employeeCounts)
    {
        foreach (var order in orders)
        {
            order.EmployeeCount = employeeCounts.GetValueOrDefault(order.Id);
        }
    }

    private static bool IsEmployeeCountSort(string? sortBy) =>
        string.Equals(sortBy, "EmployeeCount", StringComparison.OrdinalIgnoreCase);

    private static List<int> SortOrderIdsByEmployeeCount(
        IEnumerable<int> orderIds,
        IReadOnlyDictionary<int, int> employeeCounts,
        string? sortDirection)
    {
        var isAscending = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);
        return isAscending
            ? orderIds.OrderBy(orderId => employeeCounts.GetValueOrDefault(orderId))
                .ThenBy(orderId => orderId)
                .ToList()
            : orderIds.OrderByDescending(orderId => employeeCounts.GetValueOrDefault(orderId))
                .ThenByDescending(orderId => orderId)
                .ToList();
    }

    private static IOrderedEnumerable<HRMTangCaOrderDto> SortOrdersByEmployeeCount(
        IEnumerable<HRMTangCaOrderDto> orders,
        string? sortDirection)
    {
        var isAscending = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);
        return isAscending
            ? orders.OrderBy(order => order.EmployeeCount).ThenBy(order => order.Id)
            : orders.OrderByDescending(order => order.EmployeeCount).ThenByDescending(order => order.Id);
    }

    private IOrderedQueryable<HRMTangCaOrderDto> ApplyOrderBy(
        IQueryable<HRMTangCaOrderDto> query,
        string? sortBy,
        string? sortDirection)
    {
        var isAscending = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);

        return (sortBy ?? string.Empty).ToLowerInvariant() switch
        {
            "id" or "approvalrequestid" => isAscending
                ? query.OrderBy(order => order.ApprovalRequestId).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.ApprovalRequestId).ThenByDescending(order => order.Id),
            "requestcode" => isAscending
                ? query.OrderBy(order => order.RequestCode).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.RequestCode).ThenByDescending(order => order.Id),
            "company" or "companyid" => isAscending
                ? query.OrderBy(order => order.CompanyId).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.CompanyId).ThenByDescending(order => order.Id),
            "isoffice" or "division" => isAscending
                ? query.OrderBy(order => order.IsOffice).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.IsOffice).ThenByDescending(order => order.Id),
            "requestdepartment" or "requestdepartmentname" => isAscending
                ? query.OrderBy(order => order.RequestDepartmentName).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.RequestDepartmentName).ThenByDescending(order => order.Id),
            "totalhours" => isAscending
                ? query.OrderBy(order => order.TotalHours).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.TotalHours).ThenByDescending(order => order.Id),
            "completeddate" or "approveddate" => isAscending
                ? query.OrderBy(order => order.CompletedDate).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.CompletedDate).ThenByDescending(order => order.Id),
            "creatorname" or "createdby" => isAscending
                ? query.OrderBy(order => order.CreatorName).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.CreatorName).ThenByDescending(order => order.Id),
            "createddate" => isAscending
                ? query.OrderBy(order => order.CreatedDate).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.CreatedDate).ThenByDescending(order => order.Id),
            _ => isAscending
                ? query.OrderBy(order => order.OvertimeDate).ThenBy(order => order.Id)
                : query.OrderByDescending(order => order.OvertimeDate).ThenByDescending(order => order.Id)
        };
    }
}
