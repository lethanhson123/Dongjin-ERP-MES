using RDData.Model;

namespace RDRepository.Interface;

public interface IApprovalOvertimeEmployeeRepository
{
    Task<List<(RDModels.Entities.ApprovalRequest ApprovalRequest, RDData.Model.ApprovalOvertimeEmployee Employee)>> GetApprovedOvertimeForEmployeeAsync(string employeeCode);
    Task<Dictionary<string, decimal>> GetApprovedEmployeesForAttendanceSummaryAsync(
        DateTime overtimeDate,
        HashSet<string> employeeCodes);

    Task<List<(string EmployeeCode, DateTime Date, TimeSpan Start, TimeSpan End)>> GetApprovedIntervalsForAttendanceAsync(
        long companyId, List<string> employeeCodes, DateTime fromDate, DateTime endExclusive);

    Task<Dictionary<int, string>> GetDepartmentNamesByOvertimeIdsAsync(List<int> overtimeIds);

    Task<Dictionary<int, List<HRMTangCaDepartmentOptionDto>>> GetDepartmentsByOvertimeIdsAsync(List<int> overtimeIds);

    Task<HRMTangCaFilterOptionsDto> GetFilterOptionsAsync(long? companyId);

    Task<HRMTangCaEmployeeOptionsPagedDto> GetEmployeeOptionsAsync(HRMTangCaEmployeeOptionsFilterDto filter);

    Task<List<HRMTangCaDepartmentOptionDto>> GetEmployeeDepartmentOptionsAsync(HRMTangCaEmployeeFilterDto filter);

    Task<List<HRMTangCaRequestDepartmentOptionDto>> GetEmployeeRequestDepartmentOptionsAsync(HRMTangCaEmployeeFilterDto filter);

    Task<(List<HRMTangCaEmployeeDto> Items, int TotalCount)> GetApprovedEmployeesPagedAsync(
        HRMTangCaEmployeeFilterDto filter);

    Task<List<HRMTangCaEmployeeDto>> GetApprovedEmployeesForExportAsync(
        HRMTangCaEmployeeFilterDto filter);

    Task<HRMTangCaReportDto> GetApprovedReportAsync(HRMTangCaReportFilterDto filter);

}
