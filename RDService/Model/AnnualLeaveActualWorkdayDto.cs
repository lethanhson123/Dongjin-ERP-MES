namespace RDService.Model;

public sealed class AnnualLeaveActualWorkdayDto
{
    public DateTime WorkDate { get; set; }
    public bool IsWorked { get; set; }
    public List<AnnualLeaveActualWorkdayLeaveDto> Leaves { get; set; } = new();
}
