namespace RDService.Model
{
    public class AnnualLeaveBalanceSyncResultDto
    {
        public int TotalEmployeesSynced { get; set; }
        public int MonthlyAccrualsAdded { get; set; }
        public int SeniorityAccrualsAdded { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
