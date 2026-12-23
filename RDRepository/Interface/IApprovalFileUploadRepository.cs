namespace RDRepository.Interface;

public interface IApprovalFileUploadRepository
{
    Task<bool> ExistsAsync(ApprovalFileUpload upload, CancellationToken cancellationToken = default);
    void Add(ApprovalFileUpload upload);
}
