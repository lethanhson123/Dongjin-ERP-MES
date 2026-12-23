namespace RDData.Model
{
    public partial class AnnualLeaveDetails : BaseModel
    {      
public int? AnnualLeaveRequestId { get; set; }
public DateTime? FromDate { get; set; }
public TimeSpan? FromTime { get; set; }
public DateTime? ToDate { get; set; }
public TimeSpan? ToTime { get; set; }
public string? LeaveType { get; set; }
public decimal? LeaveDays { get; set; }
public string? LeaveReason { get; set; }
public int? Sequence { get; set; }
public DateTime? CreatedDate { get; set; }

        public AnnualLeaveDetails()
        {
        }
    }
}

