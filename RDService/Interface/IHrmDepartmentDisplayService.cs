namespace RDService.Interface;

/// <summary>
/// Tra cứu tên phòng ban HRM theo tập ID và chọn tên theo ngôn ngữ hiện tại.
/// Dùng chung cho dropdown, bảng và Excel của Orders/Employees.
/// </summary>
public interface IHrmDepartmentDisplayService
{
    /// <summary>
    /// Lấy tên ERP (Name/Display/Description) theo từng ID, chỉ lấy bản ghi còn active.
    /// </summary>
    Task<Dictionary<long, HRMTangCaDepartmentOptionDto>> GetHrmNamesByIdsAsync(IEnumerable<long?> ids);

    /// <summary>
    /// Chọn tên theo ngôn ngữ: tên ưu tiên -> tên còn lại -> snapshot -> "—".
    /// </summary>
    string ResolveDisplayName(
        HRMTangCaDepartmentOptionDto? department,
        string? language,
        string? fallbackName);
}
