namespace RDRepository.Implement;

public class ApprovalFileUploadRepository : IApprovalFileUploadRepository
{
    private readonly RDContext.Context.Context _context;

    public ApprovalFileUploadRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public Task<bool> ExistsAsync(ApprovalFileUpload upload, CancellationToken cancellationToken = default)
    {
        return _context.ApprovalFileUpload.AsNoTracking().AnyAsync(item => item.StoredFileName == upload.StoredFileName
            && item.RequestId == upload.RequestId && item.UploadedBy == upload.UploadedBy, cancellationToken);
    }

    public void Add(ApprovalFileUpload upload)
    {
        upload.Id = 0;
        _context.ApprovalFileUpload.Add(upload);
    }
}
