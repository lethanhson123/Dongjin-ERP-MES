namespace RDData.Model;

public class LookupItem
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public int? ItemTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string NameVN { get; set; } = null!;

    public string NameEN { get; set; } = null!;

    public string NameKR { get; set; } = null!;

    public string? Description { get; set; }

    public int SortOrder { get; set; } = 1;

    public string? Properties { get; set; }

    public string? Icon { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedByEmployeeCode { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public string? UpdatedByEmployeeCode { get; set; }
}
