using RDModels.Entities;

namespace RDData.Model;

public class ApprovalOvertime
{
    public int Id { get; set; }

    public int ApprovalRequestId { get; set; }

    public DateTime OvertimeDate { get; set; }

    public long? CompanyId { get; set; }

    public bool IsOffice { get; set; }

    public long? RequestDepartmentId { get; set; }

    public string? RequestDepartmentName { get; set; }

    public string? Content { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreatedEmployeeCode { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? UpdatedEmployeeCode { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ApprovalRequest ApprovalRequest { get; set; } = null!;

    public virtual ICollection<ApprovalOvertimeEmployee> Employees { get; set; } = new List<ApprovalOvertimeEmployee>();
}
