namespace RDData.Model;

public class ApprovalAttachment
{
    public int Id { get; set; }
    public int ApprovalRequestId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? OriginalFileName { get; set; }
    public string? FileExtension { get; set; }
    public long FileSize { get; set; }
    public string? FilePath { get; set; }
    public string? FileUrl { get; set; }
    public int UploadedBy { get; set; }
    public DateTime UploadedDate { get; set; }
    public bool IsDeleted { get; set; }
}
