namespace RDData.Model;

/// <summary>
/// Điều kiện lọc, sắp xếp và phân trang danh sách đơn tăng ca.
/// </summary>
public class HRMTangCaFilterDto
{
    public long? CompanyId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public int? DepartmentId { get; set; }

    public long? RequestDepartmentId { get; set; }

    public bool? IsOffice { get; set; }

    public string? Keyword { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string? SortBy { get; set; } = "OvertimeDate";

    public string? SortDirection { get; set; } = "desc";

    public string? Language { get; set; } = "en";
}
