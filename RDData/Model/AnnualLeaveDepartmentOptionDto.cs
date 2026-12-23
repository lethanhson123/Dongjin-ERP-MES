namespace RDData.Model;

/// <summary>
/// Option phòng ban cho dropdown của các màn hình quản lý phép năm.
/// Lấy trực tiếp từ dữ liệu nhân viên đã lọc để dropdown khớp với bảng hiển thị.
/// </summary>
public class AnnualLeaveDepartmentOptionDto
{
    public long? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string LocalizedName { get; set; } = string.Empty;
}
