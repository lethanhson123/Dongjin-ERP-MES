namespace RDRepository.Implement;

public class ApprovalRequestRepository : IApprovalRequestRepository
{
    private readonly RDContext.Context.Context _context;

    public ApprovalRequestRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public Task<int> RecallApprovalAsync(RDModels.Entities.ApprovalRequest snapshot, DateTime recalledAt,
        CancellationToken cancellationToken)
    {
        return _context.ApprovalRequests.Where(request => request.Id == snapshot.Id
                && request.CreatedBy == snapshot.CreatedBy && !request.IsDeleted && request.TemplateId == 9
                && request.RelatedModule == "AnnualLeaveWorker"
                && (request.Status == "Pending" || request.Status == "InProgress" || request.Status == "RelatedPending")
                && request.Status == snapshot.Status && request.UpdatedDate == snapshot.UpdatedDate
                && request.SubmitDate == snapshot.SubmitDate)
            .ExecuteUpdateAsync(update => update.SetProperty(request => request.Status, "Draft")
                .SetProperty(request => request.SubmitDate, (DateTime?)null)
                .SetProperty(request => request.CompletedDate, (DateTime?)null)
                .SetProperty(request => request.UpdatedDate, (DateTime?)recalledAt), cancellationToken);
    }

    public Task<int> SubmitDraftAsync(int approvalRequestId, int creatorId, DateTime submittedAt, CancellationToken cancellationToken)
    {
        return _context.ApprovalRequests.Where(request => request.Id == approvalRequestId
                && request.CreatedBy == creatorId && !request.IsDeleted && request.TemplateId == 9
                && request.RelatedModule == "AnnualLeaveWorker" && request.Status == "Draft")
            .ExecuteUpdateAsync(update => update.SetProperty(request => request.Status, "Pending")
                .SetProperty(request => request.SubmitDate, (DateTime?)submittedAt)
                .SetProperty(request => request.UpdatedDate, (DateTime?)submittedAt), cancellationToken);
    }

    public Task<RDModels.Entities.ApprovalRequest?> GetEditableDraftAsync(int approvalRequestId, int creatorId,
        CancellationToken cancellationToken = default)
    {
        return _context.ApprovalRequests.SingleOrDefaultAsync(request => request.Id == approvalRequestId
            && request.CreatedBy == creatorId && !request.IsDeleted && request.TemplateId == 9
            && request.RelatedModule == "AnnualLeaveWorker" && request.Status == "Draft", cancellationToken);
    }

    public Task<int> UpdateDraftAttachmentTimestampAsync(int approvalRequestId, int creatorId, DateTime updatedAt,
        CancellationToken cancellationToken)
    {
        return _context.ApprovalRequests.Where(request => request.Id == approvalRequestId
                && request.CreatedBy == creatorId && !request.IsDeleted && request.TemplateId == 9
                && request.RelatedModule == "AnnualLeaveWorker" && request.Status == "Draft")
            .ExecuteUpdateAsync(update => update.SetProperty(request => request.UpdatedDate, (DateTime?)updatedAt), cancellationToken);
    }

    public Task<RDModels.Entities.ApprovalRequest?> GetOwnedAnnualLeaveWorkerAsync(int approvalRequestId, int creatorId,
        CancellationToken cancellationToken)
    {
        return _context.ApprovalRequests.AsNoTracking().SingleOrDefaultAsync(request => request.Id == approvalRequestId
            && request.CreatedBy == creatorId && !request.IsDeleted && request.TemplateId == 9
            && request.RelatedModule == "AnnualLeaveWorker", cancellationToken);
    }

    public Task<List<string>> GetProjectCodesAsync(string prefix, CancellationToken cancellationToken)
    {
        return _context.ApprovalRequests.Where(request => request.ProjectCode != null && request.ProjectCode.StartsWith(prefix))
            .Select(request => request.ProjectCode!).ToListAsync(cancellationToken);
    }

    public Task<int> CountCreatedOnDateAsync(DateTime date, CancellationToken cancellationToken)
    {
        var dayStart = date.Date;
        var dayEnd = dayStart.AddDays(1);
        return _context.ApprovalRequests.CountAsync(request => request.CreatedDate >= dayStart
            && request.CreatedDate < dayEnd, cancellationToken);
    }

    public Task<List<RDModels.Entities.ApprovalRequest>> GetApprovedByEmployeeCodeAsync(string employeeCode)
    {
        if (string.IsNullOrWhiteSpace(employeeCode))
            return Task.FromResult(new List<RDModels.Entities.ApprovalRequest>());

        return (from request in _context.ApprovalRequests.AsNoTracking()
                join contact in _context.ContactPerson.AsNoTracking()
                    on request.CreatedBy equals contact.Id
                where request.Status == "Approved"
                    && !request.IsDeleted
                    && contact.EmployeeCode == employeeCode
                orderby request.CompletedDate descending, request.SubmitDate descending
                select new RDModels.Entities.ApprovalRequest
                {
                    Id = request.Id,
                    RequestCode = request.RequestCode,
                    Title = request.Title,
                    Status = request.Status,
                    SubmitDate = request.SubmitDate,
                    CompletedDate = request.CompletedDate,
                    CreatedDate = request.CreatedDate
                })
            .ToListAsync();
    }

    public void Add(RDModels.Entities.ApprovalRequest request)
    {
        _context.ApprovalRequests.Add(request);
    }
}
