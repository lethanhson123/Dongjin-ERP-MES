namespace RDData.Model;

/// <summary>
/// Điều kiện lọc, sắp xếp và phân trang dữ liệu tăng ca theo nhân viên.
/// </summary>
public class HRMTangCaEmployeeFilterDto
{
    public long? CompanyId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public int? DepartmentId { get; set; }

    public List<int>? DepartmentIds { get; set; }

    public List<string>? EmployeeCodes { get; set; }

    public long? RequestDepartmentId { get; set; }

    public List<long>? RequestDepartmentIds { get; set; }

    public bool? IsOffice { get; set; }

    public string? Keyword { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string? SortBy { get; set; } = "EmployeeCode";

    public string? SortDirection { get; set; } = "asc";

    public string? Language { get; set; } = "en";
}
