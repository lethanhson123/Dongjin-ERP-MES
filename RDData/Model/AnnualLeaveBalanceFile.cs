namespace RDData.Model
{
    public class AnnualLeaveBalanceFile
    {
        public int Id { get; set; }
        public long CompanyId { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? UploadedByEmployeeCode { get; set; }
        public long UploadedByMembershipId { get; set; }
        public DateTime UploadedDate { get; set; }
    }
}
