namespace RDService.Implement;

/// <summary>
/// Tra cứu tên phòng ban HRM theo tập ID và chọn tên theo ngôn ngữ hiện tại.
/// </summary>
public class HrmDepartmentDisplayService : IHrmDepartmentDisplayService
{
    private readonly ICategoryHRMPhongBanRepository _departmentRepository;

    public HrmDepartmentDisplayService(ICategoryHRMPhongBanRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Dictionary<long, HRMTangCaDepartmentOptionDto>> GetHrmNamesByIdsAsync(
        IEnumerable<long?> ids)
    {
        var distinctIds = ids
            .Where(id => id.HasValue && id.Value > 0)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();
        if (distinctIds.Count == 0)
        {
            return new Dictionary<long, HRMTangCaDepartmentOptionDto>();
        }

        var departments = await _departmentRepository.GetByListIDToListAsync(distinctIds);
        return departments
            .Where(department => department.Active == true)
            .GroupBy(department => department.ID)
            .ToDictionary(
                group => group.Key,
                group =>
                {
                    var department = group.First();
                    return new HRMTangCaDepartmentOptionDto
                    {
                        HrmName = department.Name,
                        HrmDisplay = department.Display,
                        HrmDescription = department.Description
                    };
                });
    }

    public string ResolveDisplayName(
        HRMTangCaDepartmentOptionDto? department,
        string? language,
        string? fallbackName)
    {
        var preferredNames = (language ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "vi" or "vn" => new[]
            {
                department?.HrmDescription,
                department?.HrmName,
                department?.HrmDisplay
            },
            "kr" or "ko" => new[]
            {
                department?.HrmDisplay,
                department?.HrmName,
                department?.HrmDescription
            },
            _ => new[]
            {
                department?.HrmName,
                department?.HrmDisplay,
                department?.HrmDescription
            }
        };

        var localizedName = preferredNames.FirstOrDefault(name => !string.IsNullOrWhiteSpace(name));
        if (!string.IsNullOrWhiteSpace(localizedName))
        {
            return localizedName!.Trim();
        }

        return string.IsNullOrWhiteSpace(fallbackName) ? "—" : fallbackName.Trim();
    }
}
