namespace RDData.Model;

public class ApprovalOvertimeEmployee
{
    public int Id { get; set; }

    public int ApprovalOvertimeId { get; set; }

    public int EmployeeId { get; set; }

    public string? EmployeeCode { get; set; }

    public string? EmployeeName { get; set; }

    public int? DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public DateTime OvertimeDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public int TotalMinutes { get; set; }

    public decimal TotalHours { get; set; }

    public string? SignatureOrNote { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual ApprovalOvertime ApprovalOvertime { get; set; } = null!;
}
