namespace RDService.Model;

public sealed class AnnualLeaveTypeItem
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameVN { get; set; } = string.Empty;
    public string NameEN { get; set; } = string.Empty;
    public string NameKR { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public string? Properties { get; set; }
    public string? Icon { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeduct { get; set; }
}
