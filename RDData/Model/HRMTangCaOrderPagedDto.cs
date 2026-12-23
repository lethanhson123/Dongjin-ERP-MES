namespace RDData.Model;

/// <summary>
/// Danh sách đơn tăng ca đã phân trang và tổng số bản ghi phù hợp bộ lọc.
/// </summary>
public class HRMTangCaOrderPagedDto
{
    public List<HRMTangCaOrderDto> Items { get; set; } = new();

    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }
}
