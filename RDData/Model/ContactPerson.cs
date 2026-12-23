using System.ComponentModel.DataAnnotations.Schema;

namespace RDData.Model;

[Table("ContactPerson")]
public class ContactPerson : BaseModel
{
    public string? EmployeeCode { get; set; }
    public string? FullName { get; set; }
    public string? PositionVn { get; set; }
    public string? PositionEn { get; set; }
    public string? PositionKr { get; set; }
    public string? Email { get; set; }
    public string? ResponsibilitiesVN { get; set; }
    public string? Phone { get; set; }
    public string? Picture { get; set; }
    public string? SignaturePicture { get; set; }
    public bool IsActive { get; set; }
    public int? UserRoleID { get; set; }
    public string? PreferredLanguage { get; set; }

    // Computed: Department name from ContactDepartment (not mapped to DB)
    [NotMapped]
    public string? DepartmentName { get; set; }
}
