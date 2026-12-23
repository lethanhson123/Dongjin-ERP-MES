namespace RDService.Model
{
    public class AnnualLeaveBalanceImportResultDto
    {
        public int SuccessCount { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
