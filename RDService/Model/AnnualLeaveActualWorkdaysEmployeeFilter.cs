namespace RDService.Model;

public sealed class AnnualLeaveActualWorkdaysEmployeeFilter
{
    public string? SearchString { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; } = 20;
}
