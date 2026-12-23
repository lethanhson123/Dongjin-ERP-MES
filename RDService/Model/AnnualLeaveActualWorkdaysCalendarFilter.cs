namespace RDService.Model;

public sealed class AnnualLeaveActualWorkdaysCalendarFilter
{
    public long MembershipId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
}
