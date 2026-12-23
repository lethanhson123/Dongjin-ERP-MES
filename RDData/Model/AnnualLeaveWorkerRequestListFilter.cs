namespace RDData.Model;

public class AnnualLeaveWorkerRequestListFilter
{
    public string Language { get; set; } = "vi";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string DateFilterMode { get; set; } = "created";
    public string? Search { get; set; }
    public string SortBy { get; set; } = "CreatedDate";
    public string SortDirection { get; set; } = "desc";
}
