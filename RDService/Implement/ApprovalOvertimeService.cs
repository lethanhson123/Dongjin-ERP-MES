using RDData.Model;
using RDRepository.Interface;
using RDService.Interface;
using System.Globalization;

namespace RDService.Implement;

public class ApprovalOvertimeService : IApprovalOvertimeService
{
    private readonly IApprovalOvertimeRepository _approvalOvertimeRepository;
    private readonly IApprovalOvertimeEmployeeRepository _approvalOvertimeEmployeeRepository;
    private readonly IHrmDepartmentDisplayService _hrmDepartmentDisplayService;

    public ApprovalOvertimeService(
        IApprovalOvertimeRepository approvalOvertimeRepository,
        IApprovalOvertimeEmployeeRepository approvalOvertimeEmployeeRepository,
        IHrmDepartmentDisplayService hrmDepartmentDisplayService)
    {
        _approvalOvertimeRepository = approvalOvertimeRepository;
        _approvalOvertimeEmployeeRepository = approvalOvertimeEmployeeRepository;
        _hrmDepartmentDisplayService = hrmDepartmentDisplayService;
    }

    public async Task<HRMTangCaOrderPagedDto> GetApprovedOrdersPagedAsync(HRMTangCaFilterDto filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        NormalizeFilter(filter);

        if (IsInvalidDateRange(filter))
        {
            return new HRMTangCaOrderPagedDto();
        }

        if (filter.Page < 1)
        {
            filter.Page = 1;
        }

        if (filter.PageSize < 1)
        {
            filter.PageSize = 10;
        }

        var (items, totalCount) = await _approvalOvertimeRepository.GetApprovedOrdersPagedAsync(filter);
        await PopulateDepartmentNamesAsync(items);
        await PopulateDepartmentsForDisplayAsync(items);
        await PopulateLocalizedDepartmentNamesAsync(items, filter.Language);

        return new HRMTangCaOrderPagedDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<HRMTangCaExcelExportDto?> ExportApprovedOrdersAsync(
        HRMTangCaFilterDto filter,
        string? companyCode)
    {
        ArgumentNullException.ThrowIfNull(filter);
        NormalizeFilter(filter);

        if (IsInvalidDateRange(filter))
        {
            return null;
        }

        var orders = await _approvalOvertimeRepository.GetApprovedOrdersForExportAsync(filter);
        await PopulateDepartmentNamesAsync(orders);
        await PopulateDepartmentsForDisplayAsync(orders);
        await PopulateLocalizedDepartmentNamesAsync(orders, filter.Language);
        if (orders.Count == 0)
        {
            return null;
        }

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Approved Overtime Orders");
        var headers = new[]
        {
            "No.", "Request Code", "Overtime Date", "Request Department", "Employee Departments", "Division",
            "Employee Count", "Creator", "Total Hours", "Status", "Created Date", "Approved Date"
        };

        for (var columnIndex = 0; columnIndex < headers.Length; columnIndex++)
        {
            worksheet.Cells[1, columnIndex + 1].Value = headers[columnIndex];
        }

        for (var rowIndex = 0; rowIndex < orders.Count; rowIndex++)
        {
            var order = orders[rowIndex];
            var excelRow = rowIndex + 2;
            worksheet.Cells[excelRow, 1].Value = rowIndex + 1;
            worksheet.Cells[excelRow, 2].Value = order.RequestCode;
            worksheet.Cells[excelRow, 3].Value = order.OvertimeDate.ToString("yyyy-MM-dd");
            worksheet.Cells[excelRow, 4].Value = order.LocalizedRequestDepartmentName;
            worksheet.Cells[excelRow, 5].Value = string.Join(", ", order.LocalizedDepartmentNames);
            worksheet.Cells[excelRow, 6].Value = GetDivisionLabel(order.IsOffice);
            worksheet.Cells[excelRow, 7].Value = order.EmployeeCount;
            worksheet.Cells[excelRow, 8].Value = order.CreatorName;
            worksheet.Cells[excelRow, 9].Value = (double)order.TotalHours;
            worksheet.Cells[excelRow, 9].Style.Numberformat.Format = "0.00";
            worksheet.Cells[excelRow, 10].Value = order.Status;
            worksheet.Cells[excelRow, 11].Value = order.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            worksheet.Cells[excelRow, 12].Value = order.CompletedDate.HasValue
                ? order.CompletedDate.Value.ToString("yyyy-MM-dd HH:mm")
                : string.Empty;
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
        return CreateExcelExport(package, "OvertimeOrders", companyCode, filter.CompanyId, filter.FromDate, filter.ToDate);
    }

    private async Task PopulateDepartmentNamesAsync(List<HRMTangCaOrderDto> orders)
    {
        var overtimeIds = orders.Select(order => order.Id).ToList();
        if (overtimeIds.Count == 0)
        {
            return;
        }

        var departmentNamesByOvertimeId = await _approvalOvertimeEmployeeRepository
            .GetDepartmentNamesByOvertimeIdsAsync(overtimeIds);

        foreach (var order in orders)
        {
            order.DepartmentNames = departmentNamesByOvertimeId
                .GetValueOrDefault(order.Id, string.Empty);
        }
    }

    private async Task PopulateDepartmentsForDisplayAsync(List<HRMTangCaOrderDto> orders)
    {
        var overtimeIds = orders.Select(order => order.Id).ToList();
        if (overtimeIds.Count == 0)
        {
            return;
        }

        var departmentsByOvertimeId = await _approvalOvertimeEmployeeRepository
            .GetDepartmentsByOvertimeIdsAsync(overtimeIds);

        foreach (var order in orders)
        {
            order.Departments = departmentsByOvertimeId
                .GetValueOrDefault(order.Id, new List<HRMTangCaDepartmentOptionDto>());
        }
    }

    private async Task PopulateLocalizedDepartmentNamesAsync(
        List<HRMTangCaOrderDto> orders,
        string? language)
    {
        if (orders.Count == 0)
        {
            return;
        }

        var ids = orders
            .Select(order => order.RequestDepartmentId)
            .Concat(orders.SelectMany(order => order.Departments
                .Select(department => department.Id.HasValue ? (long?)department.Id.Value : null)));
        var namesById = await _hrmDepartmentDisplayService.GetHrmNamesByIdsAsync(ids);

        foreach (var order in orders)
        {
            namesById.TryGetValue(order.RequestDepartmentId ?? 0, out var requestDepartmentNames);
            order.LocalizedRequestDepartmentName = _hrmDepartmentDisplayService.ResolveDisplayName(
                requestDepartmentNames, language, order.RequestDepartmentName);

            var localizedNames = new List<string>();
            foreach (var department in order.Departments)
            {
                namesById.TryGetValue(department.Id ?? 0, out var departmentNames);
                department.LocalizedName = _hrmDepartmentDisplayService.ResolveDisplayName(
                    departmentNames, language, department.Name);
                localizedNames.Add(department.LocalizedName);
            }

            if (localizedNames.Count == 0)
            {
                localizedNames.AddRange((order.DepartmentNames ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(name => _hrmDepartmentDisplayService.ResolveDisplayName(null, language, name)));
            }

            order.LocalizedDepartmentNames = localizedNames;
        }
    }

    private static bool IsInvalidDateRange(HRMTangCaFilterDto filter)
    {
        return filter.FromDate.HasValue && filter.ToDate.HasValue
            && filter.FromDate.Value.Date > filter.ToDate.Value.Date;
    }

    private static void NormalizeFilter(HRMTangCaFilterDto filter)
    {
        if (filter.CompanyId.HasValue && filter.CompanyId.Value <= 0)
        {
            filter.CompanyId = null;
        }

        if (filter.DepartmentId.HasValue && filter.DepartmentId.Value <= 0)
        {
            filter.DepartmentId = null;
        }
    }

    private static string GetDivisionLabel(bool isOffice)
    {
        return isOffice ? "Office" : "Production";
    }

    private static HRMTangCaExcelExportDto CreateExcelExport(
        ExcelPackage package,
        string exportType,
        string? companyCode,
        long? companyId,
        DateTime? fromDate,
        DateTime? toDate)
    {
        using var stream = new MemoryStream();
        package.SaveAs(stream);

        var safeCompanyCode = !string.IsNullOrWhiteSpace(companyCode)
            ? SanitizeFileNamePart(companyCode.Trim())
            : companyId.HasValue && companyId.Value > 0
                ? $"Company{companyId.Value}"
                : "AllCompanies";
        var fromDateName = fromDate?.ToString("yyyyMMdd", CultureInfo.InvariantCulture) ?? "All";
        var toDateName = toDate?.ToString("yyyyMMdd", CultureInfo.InvariantCulture) ?? "All";
        var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

        return new HRMTangCaExcelExportDto
        {
            Content = stream.ToArray(),
            FileName = $"{exportType}_{safeCompanyCode}_{fromDateName}-{toDateName}_{timestamp}.xlsx",
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };
    }

    private static string SanitizeFileNamePart(string value)
    {
        var invalidCharacters = Path.GetInvalidFileNameChars()
            .Concat(new[] { '<', '>', ':', '"', '/', '\\', '|', '?', '*' })
            .ToHashSet();
        return new string(value.Where(character => !invalidCharacters.Contains(character)).ToArray())
            .Trim()
            .TrimEnd('.');
    }
}
