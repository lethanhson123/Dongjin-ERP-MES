using RDModels.Entities;

namespace RDData.Model
{
    public class AnnualLeaveWorkerRequest
    {
        public int Id { get; set; }
        public int ApprovalRequestId { get; set; }
        public long CompanyId { get; set; }
        public long? CreatedByDepartmentId { get; set; }
        public string? CreatedByDepartmentName { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatedEmployeeCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public string? UpdatedEmployeeCode { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public ApprovalRequest ApprovalRequest { get; set; } = null!;
        public ICollection<AnnualLeaveWorkerDetail> AnnualLeaveWorkerDetails { get; set; }
            = new List<AnnualLeaveWorkerDetail>();
    }
}
