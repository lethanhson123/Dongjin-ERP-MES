using RDData.Model;
using RDRepository.Interface;
using RDService.Interface;
using System.Globalization;

namespace RDService.Implement;

public class ApprovalOvertimeEmployeeService : IApprovalOvertimeEmployeeService
{
    private const int MaximumEmployeeFilterCount = 500;
    private readonly IApprovalOvertimeEmployeeRepository _approvalOvertimeEmployeeRepository;
    private readonly IHrmDepartmentDisplayService _hrmDepartmentDisplayService;

    public ApprovalOvertimeEmployeeService(
        IApprovalOvertimeEmployeeRepository approvalOvertimeEmployeeRepository,
        IHrmDepartmentDisplayService hrmDepartmentDisplayService)
    {
        _approvalOvertimeEmployeeRepository = approvalOvertimeEmployeeRepository;
        _hrmDepartmentDisplayService = hrmDepartmentDisplayService;
    }

    public async Task<HRMTangCaFilterOptionsDto> GetFilterOptionsAsync(long? companyId, string? language)
    {
        var normalizedCompanyId = companyId.HasValue && companyId.Value > 0 ? companyId : null;
        var result = await _approvalOvertimeEmployeeRepository.GetFilterOptionsAsync(normalizedCompanyId);

        var ids = result.Departments
            .Select(option => option.Id.HasValue ? (long?)option.Id.Value : null)
            .Concat(result.RequestDepartments.Select(option => option.Id));
        var namesById = await _hrmDepartmentDisplayService.GetHrmNamesByIdsAsync(ids);

        foreach (var option in result.Departments)
        {
            ApplyLocalizedNames(option, namesById, language);
        }

        foreach (var option in result.RequestDepartments)
        {
            ApplyLocalizedNames(option, namesById, language);
        }

        return result;
    }

    public Task<HRMTangCaEmployeeOptionsPagedDto> GetEmployeeOptionsAsync(
        HRMTangCaEmployeeOptionsFilterDto filter)
    {
        NormalizeOptionsFilter(filter);
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = filter.PageSize <= 0 ? 20 : Math.Min(filter.PageSize, 100);
        return _approvalOvertimeEmployeeRepository.GetEmployeeOptionsAsync(filter);
    }

    public async Task<List<HRMTangCaDepartmentOptionDto>> GetEmployeeDepartmentOptionsAsync(
        HRMTangCaEmployeeFilterDto filter)
    {
        NormalizeOptionsFilter(filter);
        var options = await _approvalOvertimeEmployeeRepository.GetEmployeeDepartmentOptionsAsync(filter);
        var namesById = await _hrmDepartmentDisplayService.GetHrmNamesByIdsAsync(
            options.Select(option => option.Id.HasValue ? (long?)option.Id.Value : null));
        foreach (var option in options)
        {
            ApplyLocalizedNames(option, namesById, filter.Language);
        }
        return options;
    }

    public async Task<List<HRMTangCaRequestDepartmentOptionDto>> GetEmployeeRequestDepartmentOptionsAsync(
        HRMTangCaEmployeeFilterDto filter)
    {
        NormalizeOptionsFilter(filter);
        var options = await _approvalOvertimeEmployeeRepository.GetEmployeeRequestDepartmentOptionsAsync(filter);
        var namesById = await _hrmDepartmentDisplayService.GetHrmNamesByIdsAsync(options.Select(option => option.Id));
        foreach (var option in options)
        {
            ApplyLocalizedNames(option, namesById, filter.Language);
        }
        return options;
    }

    private static void NormalizeOptionsFilter(HRMTangCaEmployeeFilterDto filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        NormalizeFilter(filter);
        if (!filter.CompanyId.HasValue)
        {
            throw new ArgumentException("Công ty không hợp lệ.");
        }
        if (IsInvalidDateRange(filter))
        {
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        }
    }

    public async Task<HRMTangCaEmployeePagedDto> GetApprovedEmployeesPagedAsync(
        HRMTangCaEmployeeFilterDto filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        NormalizeFilter(filter);

        if (IsInvalidDateRange(filter))
        {
            return new HRMTangCaEmployeePagedDto();
        }

        if (filter.Page < 1)
        {
            filter.Page = 1;
        }

        if (filter.PageSize < 1)
        {
            filter.PageSize = 10;
        }

        var (items, totalCount) = await _approvalOvertimeEmployeeRepository
            .GetApprovedEmployeesPagedAsync(filter);
        await PopulateLocalizedDepartmentNamesAsync(items, filter.Language);

        return new HRMTangCaEmployeePagedDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<HRMTangCaExcelExportDto?> ExportApprovedEmployeesAsync(
        HRMTangCaEmployeeFilterDto filter,
        string? companyCode)
    {
        ArgumentNullException.ThrowIfNull(filter);
        NormalizeFilter(filter);

        if (IsInvalidDateRange(filter))
        {
            return null;
        }

        var employees = await _approvalOvertimeEmployeeRepository.GetApprovedEmployeesForExportAsync(filter);
        await PopulateLocalizedDepartmentNamesAsync(employees, filter.Language);
        if (employees.Count == 0)
        {
            return null;
        }

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Employee Overtime");
        var headers = new[]
        {
            "No.", "Employee Code", "Full Name", "Department", "Division", "Request Code",
            "Request Department", "Overtime Date", "Start Time", "End Time", "Total Hours", "Approval Date", "Note"
        };

        for (var columnIndex = 0; columnIndex < headers.Length; columnIndex++)
        {
            worksheet.Cells[1, columnIndex + 1].Value = headers[columnIndex];
        }

        for (var rowIndex = 0; rowIndex < employees.Count; rowIndex++)
        {
            var employee = employees[rowIndex];
            var excelRow = rowIndex + 2;
            worksheet.Cells[excelRow, 1].Value = rowIndex + 1;
            worksheet.Cells[excelRow, 2].Value = employee.EmployeeCode;
            worksheet.Cells[excelRow, 3].Value = employee.EmployeeName;
            worksheet.Cells[excelRow, 4].Value = employee.LocalizedDepartmentName;
            worksheet.Cells[excelRow, 5].Value = GetDivisionLabel(employee.IsOffice);
            worksheet.Cells[excelRow, 6].Value = employee.RequestCode;
            worksheet.Cells[excelRow, 7].Value = employee.LocalizedRequestDepartmentName;
            worksheet.Cells[excelRow, 8].Value = employee.OvertimeDate;
            worksheet.Cells[excelRow, 9].Value = employee.StartTime.TotalDays;
            worksheet.Cells[excelRow, 10].Value = employee.EndTime.TotalDays;
            worksheet.Cells[excelRow, 11].Value = (double)employee.TotalHours;
            worksheet.Cells[excelRow, 12].Value = employee.CompletedDate;
            worksheet.Cells[excelRow, 13].Value = employee.SignatureOrNote;
        }

        worksheet.Cells[2, 8, employees.Count + 1, 8].Style.Numberformat.Format = "dd/MM/yyyy";
        worksheet.Cells[2, 9, employees.Count + 1, 10].Style.Numberformat.Format = "hh:mm";
        worksheet.Cells[2, 11, employees.Count + 1, 11].Style.Numberformat.Format = "0.00";
        worksheet.Cells[2, 12, employees.Count + 1, 12].Style.Numberformat.Format = "dd/MM/yyyy";
        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
        return CreateExcelExport(package, "OvertimeEmployees", companyCode, filter.CompanyId, filter.FromDate, filter.ToDate);
    }

    public async Task<HRMTangCaReportDto> GetApprovedReportAsync(HRMTangCaReportFilterDto filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        if (filter.CompanyId.HasValue && filter.CompanyId.Value <= 0)
        {
            filter.CompanyId = null;
        }

        if (filter.FromDate.HasValue && filter.ToDate.HasValue
            && filter.FromDate.Value.Date > filter.ToDate.Value.Date)
        {
            return new HRMTangCaReportDto();
        }

        return await _approvalOvertimeEmployeeRepository.GetApprovedReportAsync(filter);
    }

    private async Task PopulateLocalizedDepartmentNamesAsync(
        List<HRMTangCaEmployeeDto> employees,
        string? language)
    {
        if (employees.Count == 0)
        {
            return;
        }

        var ids = employees
            .Select(employee => employee.DepartmentId.HasValue ? (long?)employee.DepartmentId.Value : null)
            .Concat(employees.Select(employee => employee.RequestDepartmentId));
        var namesById = await _hrmDepartmentDisplayService.GetHrmNamesByIdsAsync(ids);

        foreach (var employee in employees)
        {
            namesById.TryGetValue(employee.DepartmentId ?? 0, out var departmentNames);
            employee.LocalizedDepartmentName = _hrmDepartmentDisplayService.ResolveDisplayName(
                departmentNames, language, employee.DepartmentName);

            namesById.TryGetValue(employee.RequestDepartmentId ?? 0, out var requestDepartmentNames);
            employee.LocalizedRequestDepartmentName = _hrmDepartmentDisplayService.ResolveDisplayName(
                requestDepartmentNames, language, employee.RequestDepartmentName);
        }
    }

    private void ApplyLocalizedNames(
        HRMTangCaDepartmentOptionDto option,
        Dictionary<long, HRMTangCaDepartmentOptionDto> namesById,
        string? language)
    {
        namesById.TryGetValue(option.Id ?? 0, out var names);
        if (names != null)
        {
            option.HrmName = names.HrmName;
            option.HrmDisplay = names.HrmDisplay;
            option.HrmDescription = names.HrmDescription;
        }

        option.LocalizedName = _hrmDepartmentDisplayService.ResolveDisplayName(names, language, option.Name);
    }

    private void ApplyLocalizedNames(
        HRMTangCaRequestDepartmentOptionDto option,
        Dictionary<long, HRMTangCaDepartmentOptionDto> namesById,
        string? language)
    {
        namesById.TryGetValue(option.Id ?? 0, out var names);
        if (names != null)
        {
            option.HrmName = names.HrmName;
            option.HrmDisplay = names.HrmDisplay;
            option.HrmDescription = names.HrmDescription;
        }

        option.LocalizedName = _hrmDepartmentDisplayService.ResolveDisplayName(names, language, option.Name);
    }

    private static bool IsInvalidDateRange(HRMTangCaEmployeeFilterDto filter)
    {
        return filter.FromDate.HasValue && filter.ToDate.HasValue
            && filter.FromDate.Value.Date > filter.ToDate.Value.Date;
    }

    private static void NormalizeFilter(HRMTangCaEmployeeFilterDto filter)
    {
        if (filter.EmployeeCodes?.Count > MaximumEmployeeFilterCount)
        {
            throw new ArgumentException($"Chỉ được lọc tối đa {MaximumEmployeeFilterCount} mã nhân viên.");
        }
        filter.EmployeeCodes = filter.EmployeeCodes?.Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        filter.DepartmentIds = filter.DepartmentIds?.Where(id => id > 0).Distinct().ToList();
        filter.RequestDepartmentIds = filter.RequestDepartmentIds?.Where(id => id > 0).Distinct().ToList();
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
