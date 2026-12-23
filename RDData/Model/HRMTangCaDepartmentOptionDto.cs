namespace RDData.Model;

/// <summary>
/// Option phòng ban từ dữ liệu tăng ca đã duyệt, dùng cho dropdown tab Employees.
/// </summary>
public class HRMTangCaDepartmentOptionDto
{
    public int? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? HrmName { get; set; }

    public string? HrmDisplay { get; set; }

    public string? HrmDescription { get; set; }

    public string LocalizedName { get; set; } = string.Empty;
}
