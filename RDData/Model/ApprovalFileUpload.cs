namespace RDData.Model;

public class ApprovalFileUpload
{
    public int Id { get; set; }

    public string? Module { get; set; }

    public int? RequestId { get; set; }

    public long? CompanyId { get; set; }

    public int TemplateId { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string? FileUrl { get; set; }

    public long FileSize { get; set; }

    public int UploadedBy { get; set; }

    public string? UploadedByCode { get; set; }

    public DateTime UploadedDate { get; set; }

    public string? Note { get; set; }
}
