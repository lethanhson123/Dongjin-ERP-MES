namespace RDData.Model;

/// <summary>
/// Thông tin một ca tăng ca của nhân viên trong kỳ lọc.
/// </summary>
public class HRMTangCaEmployeeDto
{
    public int Id { get; set; }

    public int ApprovalOvertimeId { get; set; }

    public int ApprovalRequestId { get; set; }

    public string RequestCode { get; set; } = string.Empty;

    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }

    public string DepartmentName { get; set; } = string.Empty;

    public string LocalizedDepartmentName { get; set; } = string.Empty;

    public bool IsOffice { get; set; }

    public long? RequestDepartmentId { get; set; }

    public string RequestDepartmentName { get; set; } = string.Empty;

    public string LocalizedRequestDepartmentName { get; set; } = string.Empty;

    public DateTime OvertimeDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public int TotalMinutes { get; set; }

    public decimal TotalHours { get; set; }

    public DateTime? CompletedDate { get; set; }

    public string? SignatureOrNote { get; set; }
}
