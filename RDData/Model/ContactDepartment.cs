using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RDData.Model;

[Table("ContactDepartment")]
public class ContactDepartment : BaseModel
{
    public int? ParentId { get; set; }
    public string? Code { get; set; }
    public string? NameKr { get; set; }
    public string? NameEn { get; set; }
    public string? NameVn { get; set; }
    public string? DepartmentType { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
