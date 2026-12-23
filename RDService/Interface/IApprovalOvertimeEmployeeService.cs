using RDData.Model;

namespace RDService.Interface;

public interface IApprovalOvertimeEmployeeService
{
    Task<HRMTangCaFilterOptionsDto> GetFilterOptionsAsync(long? companyId, string? language);

    Task<HRMTangCaEmployeeOptionsPagedDto> GetEmployeeOptionsAsync(HRMTangCaEmployeeOptionsFilterDto filter);

    Task<List<HRMTangCaDepartmentOptionDto>> GetEmployeeDepartmentOptionsAsync(HRMTangCaEmployeeFilterDto filter);

    Task<List<HRMTangCaRequestDepartmentOptionDto>> GetEmployeeRequestDepartmentOptionsAsync(HRMTangCaEmployeeFilterDto filter);

    Task<HRMTangCaEmployeePagedDto> GetApprovedEmployeesPagedAsync(HRMTangCaEmployeeFilterDto filter);

    Task<HRMTangCaExcelExportDto?> ExportApprovedEmployeesAsync(
        HRMTangCaEmployeeFilterDto filter,
        string? companyCode);

    Task<HRMTangCaReportDto> GetApprovedReportAsync(HRMTangCaReportFilterDto filter);

}
