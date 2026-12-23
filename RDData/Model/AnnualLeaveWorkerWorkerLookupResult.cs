using System.Collections.Generic;

namespace RDData.Model;

/// <summary>
/// Danh mục phục vụ form nghỉ phép công nhân HRM: công ty và công nhân active theo công ty.
/// </summary>
public class AnnualLeaveWorkerWorkerLookupResult
{
    public int StatusCode { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public List<AnnualLeaveWorkerCompanyOption> Companies { get; set; } = new();
    public List<AnnualLeaveWorkerWorkerOption> Workers { get; set; } = new();
}

public class AnnualLeaveWorkerCompanyOption
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class AnnualLeaveWorkerWorkerOption
{
    public long Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long? DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
}
