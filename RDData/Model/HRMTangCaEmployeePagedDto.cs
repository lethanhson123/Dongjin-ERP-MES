namespace RDData.Model;

/// <summary>
/// Danh sách các ca tăng ca đã phân trang.
/// </summary>
public class HRMTangCaEmployeePagedDto
{
    public List<HRMTangCaEmployeeDto> Items { get; set; } = new();

    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }
}
