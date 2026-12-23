namespace RDService.Model;

public sealed class AnnualLeaveActualWorkdayLeaveDto
{
    public string? LeaveTypeCode { get; set; }
    public string? LeaveTypeNameVN { get; set; }
    public string? LeaveTypeNameEN { get; set; }
    public string? LeaveTypeNameKR { get; set; }
    public bool IsDeduct { get; set; }
    public decimal LeaveDays { get; set; }
    public TimeSpan? FromTime { get; set; }
    public TimeSpan? ToTime { get; set; }
}
