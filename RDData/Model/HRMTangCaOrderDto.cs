using System;

namespace RDData.Model;

/// <summary>
/// Thông tin tổng hợp một đơn tăng ca hiển thị trong danh sách.
/// </summary>
public class HRMTangCaOrderDto
{
    public int Id { get; set; }

    public int ApprovalRequestId { get; set; }

    public string RequestCode { get; set; } = string.Empty;

    public DateTime OvertimeDate { get; set; }

    public long? CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public bool IsOffice { get; set; }

    public long? RequestDepartmentId { get; set; }

    public string RequestDepartmentName { get; set; } = string.Empty;

    public string LocalizedRequestDepartmentName { get; set; } = string.Empty;

    public string DepartmentNames { get; set; } = string.Empty;

    public List<string> LocalizedDepartmentNames { get; set; } = new();

    public List<HRMTangCaDepartmentOptionDto> Departments { get; set; } = new();

    public int EmployeeCount { get; set; }

    public decimal TotalHours { get; set; }

    public string Status { get; set; } = string.Empty;

    public string CreatorName { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public DateTime? CompletedDate { get; set; }
}
