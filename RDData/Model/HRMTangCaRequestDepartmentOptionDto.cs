namespace RDData.Model;

/// <summary>
/// Option bộ phận yêu cầu từ dữ liệu tăng ca đã duyệt, dùng cho dropdown tab Employees.
/// </summary>
public class HRMTangCaRequestDepartmentOptionDto
{
    public long? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? HrmName { get; set; }

    public string? HrmDisplay { get; set; }

    public string? HrmDescription { get; set; }

    public string LocalizedName { get; set; } = string.Empty;
}
