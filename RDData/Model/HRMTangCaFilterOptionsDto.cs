namespace RDData.Model;

/// <summary>
/// Danh sách option cho các dropdown của tab Employees, lấy từ dữ liệu tăng ca đã duyệt.
/// </summary>
public class HRMTangCaFilterOptionsDto
{
    public List<HRMTangCaDepartmentOptionDto> Departments { get; set; } = new();

    public List<HRMTangCaRequestDepartmentOptionDto> RequestDepartments { get; set; } = new();
}
