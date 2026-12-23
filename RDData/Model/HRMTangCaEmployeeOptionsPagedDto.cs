namespace RDData.Model;

public class HRMTangCaEmployeeOptionsPagedDto
{
    public List<HRMTangCaEmployeeOptionDto> Items { get; set; } = new();

    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }
}
