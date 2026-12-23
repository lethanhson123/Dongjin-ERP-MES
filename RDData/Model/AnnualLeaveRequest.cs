using System.ComponentModel.DataAnnotations.Schema;

namespace RDData.Model
{
    public partial class AnnualLeaveRequest : BaseModel
    {
        public string? RequestCode { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        [NotMapped]
        public string? DepartmentName { get; set; }
        public int? DepartmentId { get; set; }
        public string? SupervisorName { get; set; }
        public int? CreatedBy { get; set; }
        public string? Status { get; set; }
        public int? Year { get; set; }
        public DateTime? FromDate { get; set; }
        public TimeSpan? FromTime { get; set; }
        public DateTime? ToDate { get; set; }
        public TimeSpan? ToTime { get; set; }
        public string? LeaveType { get; set; }
        public string? LeaveReason { get; set; }
        public decimal? LeaveDays { get; set; }
        public string? Notes { get; set; }
        public decimal? TotalLeaveDays { get; set; }
        public decimal? UsedLeaveDays { get; set; }
        public decimal? RemainingLeaveDays { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? SubmitDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public int? IsDeleted { get; set; }
        public long? CompanyID { get; set; }
        [NotMapped]
        public bool IsWorker { get; set; }

        public AnnualLeaveRequest()
        {
        }
    }
}

