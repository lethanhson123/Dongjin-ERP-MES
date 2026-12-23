using System.ComponentModel.DataAnnotations.Schema;

namespace RDData.Model;

[Table("ContactDetail")]
public class ContactDetail : BaseModel
{
    public int ContactPersonId { get; set; }
    public int ContactDepartmentId { get; set; }
}
